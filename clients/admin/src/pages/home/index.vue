<script setup lang="ts">
import type { MenuTreeItem } from '../../stores/permission'
import type { SiteBaseConfig } from '@/api/generated/system'
import type { MenuNode } from '@/components/control/TreeMenu.vue'
import { useWindowSize } from '@vueuse/core'
import { computed, onMounted, reactive, watch } from 'vue'
import { createApi } from '@/api/client-factory'
import { ConfigApi, IdentityUserApi } from '@/api/generated/system'
import LangSwitch from '@/components/common/LangSwitch.vue'
import TreeMenu from '../../components/control/TreeMenu.vue'
import router from '../../router'
import { usePermissionStore } from '../../stores/permission'
import { THEME_PRESETS, useThemeStore } from '../../stores/theme'
import { useUserStore } from '../../stores/user'

/** 生成客户端把响应体标注为 void，运行时 http 拦截器返回完整 AxiosResponse；此处按实际形状收窄 */
interface ApiResponse<T> { data: T }

/** 当前管理员信息（接口返回字段，允许缺失） */
interface AdminInfo {
  lastLoginTime?: string
  lastLoginIp?: string
  createdTime?: string
  avatar?: string
  userName?: string
}

interface HomeDatas {
  isCollapse: boolean
  menuLoading: boolean
  screenWidth: number
  enableAnimation: boolean
  listData: MenuNode[]
  config: SiteBaseConfig
  adminInfo: AdminInfo
}

/**
 * 菜单 store 的条目与 TreeMenu 组件的 MenuNode 结构一致，仅可选性标注不同，
 * 这里统一收窄（仅编译期断言，运行期值不变）。
 */
function toMenuNodes(list: MenuTreeItem[]): MenuNode[] {
  return list as unknown as MenuNode[]
}

const userStore = useUserStore()
const permissionStore = usePermissionStore()
const themeStore = useThemeStore()
const themePresets = THEME_PRESETS
const { width } = useWindowSize()

const configApi = createApi(ConfigApi)
const identityUserApi = createApi(IdentityUserApi)

const datas = reactive<HomeDatas>({
  isCollapse: false,
  menuLoading: false,
  screenWidth: width.value,
  enableAnimation: true,
  listData: [],
  config: {
    webName: '',
    webUrl: '',
    webCompany: '',
    webVersion: '',
  },
  adminInfo: {
    lastLoginTime: '',
    lastLoginIp: '',
    createdTime: '',
  },
})
// 计算属性
const routeKey = computed(() => {
  return router.currentRoute.value.path
})

// 监听窗口大小自动折叠菜单
watch(width, (val) => {
  datas.screenWidth = val
  if (val < 800) {
    datas.isCollapse = true
  }
  else {
    datas.isCollapse = false
  }
}, { immediate: true })

// 监听菜单数据变化 (解决 Token 刷新后菜单空白的问题)
watch(() => permissionStore.menuList, (val) => {
  if (val && val.length > 0) {
    datas.listData = toMenuNodes(val)
  }
})

// 切换主题色（写入根元素属性并持久化）
function handleThemeChange(key: string) {
  themeStore.setTheme(key)
}

// 加载目录
async function loadMenu() {
  datas.menuLoading = true
  try {
    if (permissionStore.menuList && permissionStore.menuList.length > 0) {
      datas.listData = toMenuNodes(permissionStore.menuList)
    }
    else {
      await permissionStore.loadRoutes()
      datas.listData = toMenuNodes(permissionStore.menuList)
    }
  }
  catch (e) {
    console.error(e)
    datas.listData = []
  }
  finally {
    datas.menuLoading = false
  }
}
// 初始化数据
async function initData() {
  // 加载菜单列表
  await loadMenu()
  // 加载系统信息
  try {
    const res = await configApi.apiAdminSystemConfigSiteBaseGet()
    datas.config = (res as unknown as ApiResponse<SiteBaseConfig>).data
  }
  catch (e) {
    // 无权限或接口异常时不阻断布局渲染（提示由 http.js 统一处理）
  }
  // 加载当前管理员信息
  try {
    const res = await identityUserApi.apiAdminIdentityAccountInfoGet()
    datas.adminInfo = (res as unknown as ApiResponse<AdminInfo>).data
  }
  catch (e) {
    // 同上
  }
}

// 退出登录
function handleLogout() {
  userStore.logout()
}

// 监听 Token 变化，如果 Token 更新了（例如自动刷新后），重新加载菜单和用户信息
watch(() => userStore.token, (newToken, oldToken) => {
  // 只有当新 Token 存在且与旧 Token 不同时才刷新
  // 注意：Token 刷新场景下，accessToken 会变
  if (newToken?.accessToken && newToken.accessToken !== oldToken?.accessToken) {
    // console.log('Token updated, reloading menu...')
    loadMenu()
  }
}, { deep: true })

// 初始化数据
initData()

// 当页面加载完成事件
onMounted(() => {
  // Removed manual resize listener in favor of useWindowSize
})
</script>

<template>
  <div class="indexbody">
    <el-container class="main-container">
      <el-aside class="main-left" :width="datas.isCollapse ? '46px' : '226px'">
        <div v-loading="datas.menuLoading" class="menu-container">
          <el-scrollbar>
            <transition name="el-fade-in-linear">
              <TreeMenu :mini="datas.isCollapse" :data="datas.listData" class="sidebar-nav" />
            </transition>
          </el-scrollbar>
        </div>
      </el-aside>

      <el-container>
        <el-header height="46px" class="main-top">
          <div class="head-nav">
            <div class="head-nav-left">
              <a href="#" @click.prevent="datas.isCollapse = !datas.isCollapse">
                <i v-if="!datas.isCollapse"><Fold /></i>
                <i v-else><Expand /></i>
              </a>
            </div>
            <div class="head-nav-center">
              <div v-if="!datas.isCollapse || datas.screenWidth > 800" class="logo">
                <!-- <img src="../../assets/images/logo.png" alt="Logo" /> -->
                <span>{{ datas.config.webName || 'Neat Admin' }}</span>
              </div>
            </div>
            <ul class="head-nav-right">
              <li>
                <LangSwitch style="padding: 0 10px;" />
              </li>
              <li>
                <el-dropdown trigger="click" @command="handleThemeChange">
                  <span class="el-dropdown-link theme-trigger" :title="$t('theme.label')">
                    <span class="theme-dot" :style="{ backgroundColor: themeStore.activeColor }" />
                  </span>
                  <template #dropdown>
                    <el-dropdown-menu class="theme-menu">
                      <el-dropdown-item
                        v-for="item in themePresets"
                        :key="item.key"
                        :command="item.key"
                        :class="{ 'is-active': item.key === themeStore.current }"
                      >
                        <span class="theme-dot" :style="{ backgroundColor: item.color }" />
                        <span>{{ $t(item.i18nKey) }}</span>
                        <el-icon v-if="item.key === themeStore.current" class="theme-check">
                          <Check />
                        </el-icon>
                      </el-dropdown-item>
                    </el-dropdown-menu>
                  </template>
                </el-dropdown>
              </li>
              <li>
                <div class="avatar">
                  <img v-if="datas.adminInfo.avatar" :src="$api.loadFile(datas.adminInfo.avatar)">
                  <i v-else><UserFilled /></i>
                </div>
                <h3>{{ datas.adminInfo.userName }}</h3>
              </li>
              <li>
                <el-dropdown>
                  <span class="el-dropdown-link">
                    <i><MoreFilled /></i>
                  </span>
                  <template #dropdown>
                    <el-dropdown-menu class="menu-dropdown">
                      <el-dropdown-item>
                        <el-link :underline="false" icon="Cloudy" :href="datas.config.webUrl" target="_blank">
                          {{ $t('menu.preview') }}
                        </el-link>
                      </el-dropdown-item>
                      <el-dropdown-item>
                        <el-link :underline="false" icon="House" @click="$common.linkUrl('/')">
                          {{ $t('menu.center') }}
                        </el-link>
                      </el-dropdown-item>
                      <el-dropdown-item>
                        <el-link :underline="false" icon="User" @click="$common.linkUrl('/account/profile')">
                          {{ $t('menu.profile') }}
                        </el-link>
                      </el-dropdown-item>
                      <el-dropdown-item>
                        <el-link :underline="false" icon="Monitor" @click="$common.linkUrl('/account/sessions')">
                          {{ $t('menu.sessions') }}
                        </el-link>
                      </el-dropdown-item>
                      <el-dropdown-item>
                        <el-link :underline="false" icon="Lock" @click="$common.linkUrl('/identity/password')">
                          {{ $t('menu.password') }}
                        </el-link>
                      </el-dropdown-item>
                      <el-dropdown-item>
                        <el-link :underline="false" icon="SwitchButton" @click="handleLogout">
                          {{ $t('menu.logout') }}
                        </el-link>
                      </el-dropdown-item>
                    </el-dropdown-menu>
                  </template>
                </el-dropdown>
              </li>
            </ul>
          </div>
        </el-header>
        <el-main class="main-right">
          <router-view v-cloak :key="routeKey" :config="datas.config" :user="datas.adminInfo" @load-menu="loadMenu" />
        </el-main>
      </el-container>
    </el-container>
  </div>
</template>

<style lang="scss">
	.indexbody {
		width: 100%;
		height: 100%;
		overflow: hidden;
	}
	/* ========== 主题色取色入口 (Theme Color Picker) ========== */
	/* 色块保持“描边 + 圆形”的最小表达：浅色（石墨灰/翡翠绿）在白底上也靠描边保住轮廓 */
	.theme-dot {
		display: inline-block;
		width: 14px;
		height: 14px;
		flex: 0 0 auto;
		box-sizing: border-box;
		border: 1px solid var(--el-border-color);
		border-radius: 50%;
		vertical-align: middle;
	}
	/* 收缩内边距并给选中项加圆角，视觉上更聚拢（Element 默认上下留白偏大） */
	.theme-menu {
		min-width: 132px;
		padding: 6px;
		.el-dropdown-menu__item {
			display: flex;
			align-items: center;
			gap: 8px;
			height: 32px;
			line-height: 32px;
			padding: 0 10px;
			border-radius: 4px;
			&.is-active {
				color: var(--el-color-primary);
				font-weight: 600;
			}
			.theme-check {
				margin-left: auto;
				font-size: 14px;
			}
		}
	}
	.main-container {
		height: 100%;
	}
	.main-left {
		display: block;
		position: relative;
		overflow: visible !important;
		background-color: var(--menu-sidebar-bg); /* 侧边栏与白色内容区分开 */
		transition: width 0.3s; /* 平滑折叠动画 */
		.menu-container {
			position: absolute;
			top: 0;
			right: 0;
			bottom: 0;
			left: 0;
			width: 100%;
			overflow: hidden;
			box-sizing: border-box;
			padding: 6px 0; /* 首尾菜单项不贴边 */
			border-right: 1px solid var(--el-border-color-light);
			.el-scrollbar {
				height: 100%;
			}
			.el-scrollbar__wrap {
				overflow-x: hidden;
			}
		}
	}
	.head-nav {
		display: flex;
		justify-content: space-between;
		align-items: center;
		min-width: 285px;
		height: 100%; /* Fill header height */
		background: var(--el-bg-color);
		.head-nav-left {
			flex-shrink: 0;
			a {
				display: flex;
				justify-content: center;
				align-items: center;
				width: 50px; /* Match new header height */
				height: 50px;
				color: #7b8187;
				text-align: center;
				i {
					font-size: 20px;
					svg{
						height: 20px;
					}
				}
			}
			a:hover {
				color: var(--el-color-primary);
			}
		}
		.head-nav-center {
			flex-grow: 1;
			display: flex;
			align-items: center;
			justify-content: flex-start; /* Left align */
			padding-left: 20px;
			.logo {
				display: flex;
				align-items: center;
				height: 32px;
				img {
					height: 100%;
					margin-right: 10px;
				}
				span {
					font-size: 18px;
					font-weight: bold;
					color: var(--el-text-color-primary);
					white-space: nowrap;
				}
			}
		}
		.head-nav-right {
			flex-shrink: 0;
			.theme-trigger {
				.theme-dot {
					width: 18px;
					height: 18px;
					transition: box-shadow .2s;
				}

				/* 一个纯色圆点本身没有“可点击”的暗示，用悬停外环补上 */
				&:hover .theme-dot {
					box-shadow: 0 0 0 3px var(--el-color-primary-light-8);
				}
			}
			li {
				float: left;
				h3 {
					display: inline;
					line-height: 50px; /* Match new header height */
					color: var(--el-text-color-regular);
					font-size: 14px;
					font-weight: 600;
				}
				.avatar {
					position: relative;
					display: block;
					float: left;
					margin: 10px 5px auto 0; /* Center vertically */
					width: 30px;
					height: 30px;
					line-height: 30px;
					box-sizing: border-box;
					border: 1px solid var(--el-border-color);
					border-radius: 50%;
					background: var(--el-bg-color);
					text-align: center;
					overflow: hidden;
					i {
						color: var(--el-text-color-placeholder);
						font-size: 20px;
						svg{
							width: 20px;
						}
					}
					img {
						width: 100%;
						height: 100%;
					}
				}
				.el-dropdown-link {
					display: flex;
					justify-content: center;
					align-items: center;
					width: 50px; /* Match new header height */
					height: 50px;
					color: var(--el-text-color-primary);
					text-align: center;
					cursor: pointer;
					&:hover {
						color: var(--el-color-primary);
					}
					i {
						font-size: 20px;
						svg{
							height: 20px;
						}
					}
				}
			}
		}
	}
	.main-top,.main-top.el-header {
		margin: 0;
		padding: 0;
		background: var(--el-bg-color);
		box-shadow: 0px 1px 2px 0px rgba(0, 0, 0, 0.05);
		z-index: 2;
	}
	.main-right {
		display: block;
		position: relative;
		padding: 0 !important;
		overflow: hidden !important;
		-webkit-overflow-scrolling: touch !important;
		overflow-y: auto !important;
	}
</style>
