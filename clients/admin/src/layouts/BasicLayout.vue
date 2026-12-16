<script setup lang="ts">
import type { ThemeSize } from '@/stores/theme'
import { getCurrentInstance, ref } from 'vue'
import LangSwitch from '@/components/common/LangSwitch.vue'
import TreeMenu from '@/components/control/TreeMenu.vue'
import GlobalSearch from '@/components/layout/GlobalSearch.vue'
import LayoutTabs from '@/components/layout/LayoutTabs.vue'
import LockScreen from '@/components/layout/LockScreen.vue'
import AnnouncementMarquee from '@/components/notification/AnnouncementMarquee.vue'
import NotificationBell from '@/components/notification/NotificationBell.vue'
import { useLayoutData } from '@/composables/useLayoutData'
import { useLockStore } from '@/stores/lock'
import { MAX_KEEP_ALIVE_VIEWS } from '@/stores/tabs'

// 基础布局：app shell（侧栏 + 顶栏 + 内容区 router-view）。
// 数据与业务逻辑收敛在 useLayoutData，布局只负责呈现与事件转发。
const {
  datas,
  breadcrumbs,
  cacheNames,
  layoutTabs,
  activeTabKey,
  themeStore,
  themePresets,
  handleThemeChange,
  handleLogout,
  toggleCollapse,
  loadMenu,
  shouldKeepAlive,
  resolveRouteView,
  getViewKey,
  getPlainViewKey,
  navigateToTab,
  closeTab,
  closeOtherTabs,
  closeAllTabs,
  refreshTab,
} = useLayoutData()

/**
 * 全局组件尺寸可选项（对齐 ElConfigProvider 的 4 个 ComponentSize 联合值）。
 * `''` 表示「跟随各组件自带默认」，其余三档强制全局尺寸。
 */
const sizeOptions: Array<{ value: ThemeSize, labelKey: string }> = [
  { value: '', labelKey: 'theme.size.auto' },
  { value: 'large', labelKey: 'theme.size.large' },
  { value: 'default', labelKey: 'theme.size.default' },
  { value: 'small', labelKey: 'theme.size.small' },
]

/** 切换全局组件尺寸（ElConfigProvider 联动全站组件，瞬时生效并持久化） */
function handleSizeChange(size: ThemeSize) {
  themeStore.setSize(size)
}

/** 组件实例代理（setup 顶层获取；事件回调中不能再调 getCurrentInstance） */
const instanceProxy = getCurrentInstance()!.proxy as {
  $nav: { linkUrl: (path: string) => void }
}

/**
 * 右上角更多菜单：整行可点（command 路由/退出/锁屏）。
 * $nav 为运行时全局属性，直接调用 linkUrl 跳转（与旧版 el-link 行为一致）。
 * 锁屏不弹二次确认框：点击「锁定屏幕」直接进入全屏锁屏态。
 */
function handleMenuCommand(command: string | number | object) {
  if (command === 'logout') {
    handleLogout()
    return
  }
  if (command === 'lock') {
    useLockStore().lock()
    return
  }
  instanceProxy.$nav.linkUrl(String(command))
}

/** 全局搜索浮层引用（顶栏搜索按钮唤起，与 Ctrl+K 共用 entry） */
const globalSearchRef = ref<InstanceType<typeof GlobalSearch> | null>(null)

/** 顶栏搜索按钮点击：唤起全局搜索浮层 */
function openGlobalSearch() {
  globalSearchRef.value?.open()
}
</script>

<template>
  <div class="indexbody">
    <el-container class="main-container">
      <el-aside class="main-left" :width="datas.isCollapse ? '46px' : '226px'">
        <div v-loading="datas.menuLoading" class="menu-container">
          <div class="sidebar-brand" :class="{ 'is-collapse': datas.isCollapse }">
            <img v-if="datas.config.webLogo" :src="$api.loadFile(datas.config.webLogo)" alt="Logo" class="sidebar-brand-logo">
            <img v-else src="@/assets/images/logo.png" alt="Logo" class="sidebar-brand-logo">
            <span v-if="!datas.isCollapse" class="sidebar-brand-title">{{ datas.config.webName || '简序 · Neat' }}</span>
          </div>
          <el-scrollbar class="sidebar-scrollbar">
            <transition name="el-fade-in-linear">
              <TreeMenu :mini="datas.isCollapse" :size="themeStore.size" :data="datas.listData" class="sidebar-nav" />
            </transition>
          </el-scrollbar>
        </div>
      </el-aside>

      <el-container>
        <el-header height="46px" class="main-top">
          <div class="head-nav">
            <div class="head-nav-left">
              <a href="#" @click.prevent="toggleCollapse">
                <i v-if="!datas.isCollapse"><Fold /></i>
                <i v-else><Expand /></i>
              </a>
            </div>
            <div class="head-nav-center">
              <el-breadcrumb v-if="breadcrumbs.length > 0" class="layout-breadcrumb" separator="/">
                <el-breadcrumb-item v-for="(item, index) in breadcrumbs" :key="`${item.title}-${index}`" :to="item.to">
                  {{ item.title }}
                </el-breadcrumb-item>
              </el-breadcrumb>
            </div>
            <ul class="head-nav-right">
              <li>
                <LangSwitch style="padding: 0 10px;" />
              </li>
              <li>
                <span class="el-dropdown-link search-trigger" :title="$t('common.globalSearch.placeholder')" @click="openGlobalSearch">
                  <el-icon class="search-icon"><Search /></el-icon>
                </span>
              </li>
              <li>
                <el-dropdown trigger="click" @command="handleSizeChange">
                  <span class="el-dropdown-link size-trigger" :title="$t('theme.size.label')">
                    <i class="size-aa-icon"><span class="size-aa-min">a</span><span class="size-aa-major">A</span></i>
                  </span>
                  <template #dropdown>
                    <el-dropdown-menu class="size-menu">
                      <el-dropdown-item
                        v-for="item in sizeOptions"
                        :key="item.value"
                        :command="item.value"
                        :class="{ 'is-active': item.value === themeStore.size }"
                      >
                        <span>{{ $t(item.labelKey) }}</span>
                        <el-icon v-if="item.value === themeStore.size" class="theme-check">
                          <Check />
                        </el-icon>
                      </el-dropdown-item>
                    </el-dropdown-menu>
                  </template>
                </el-dropdown>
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
                <!-- 通知铃铛：放在主题色切换右侧、头像旁（消息入口贴近账户区） -->
                <NotificationBell />
              </li>
              <li>
                <div class="avatar">
                  <img v-if="datas.adminInfo.avatar" :src="$api.loadFile(datas.adminInfo.avatar)">
                  <i v-else><UserFilled /></i>
                </div>
                <h3>{{ datas.adminInfo.userName }}</h3>
              </li>
              <li>
                <el-dropdown trigger="click" @command="handleMenuCommand">
                  <span class="el-dropdown-link">
                    <i><MoreFilled /></i>
                  </span>
                  <template #dropdown>
                    <el-dropdown-menu class="menu-dropdown">
                      <el-dropdown-item command="/">
                        <el-icon><House /></el-icon>
                        <span>{{ $t('menu.home') }}</span>
                      </el-dropdown-item>
                      <el-dropdown-item command="/account/profile">
                        <el-icon><User /></el-icon>
                        <span>{{ $t('menu.profile') }}</span>
                      </el-dropdown-item>
                      <el-dropdown-item command="/account/sessions">
                        <el-icon><Monitor /></el-icon>
                        <span>{{ $t('menu.sessions') }}</span>
                      </el-dropdown-item>
                      <el-dropdown-item command="lock">
                        <el-icon><Lock /></el-icon>
                        <span>{{ $t('account.lock.menu') }}</span>
                      </el-dropdown-item>
                      <el-dropdown-item divided command="logout">
                        <el-icon><SwitchButton /></el-icon>
                        <span>{{ $t('menu.logout') }}</span>
                      </el-dropdown-item>
                    </el-dropdown-menu>
                  </template>
                </el-dropdown>
              </li>
            </ul>
          </div>
        </el-header>
        <LayoutTabs
          :tabs="layoutTabs"
          :active-key="activeTabKey"
          @select="navigateToTab"
          @close="closeTab"
          @refresh="refreshTab"
          @close-others="closeOtherTabs"
          @close-all="closeAllTabs"
        />
        <el-main class="main-right">
          <div class="layout-marquee">
            <AnnouncementMarquee :enabled="datas.config.webAnnouncementEnabled" />
          </div>
          <router-view v-slot="{ Component, route: currentRoute }">
            <template v-if="Component">
              <KeepAlive :include="cacheNames" :max="MAX_KEEP_ALIVE_VIEWS">
                <component
                  :is="resolveRouteView(String(currentRoute.name || currentRoute.path))"
                  v-if="shouldKeepAlive(currentRoute)"
                  :key="getViewKey(currentRoute)"
                  :component="Component"
                  :config="datas.config"
                  :user="datas.adminInfo"
                  @load-menu="loadMenu"
                />
              </KeepAlive>
              <component
                :is="Component"
                v-if="!shouldKeepAlive(currentRoute)"
                :key="getPlainViewKey(currentRoute)"
                :config="datas.config"
                :user="datas.adminInfo"
                @load-menu="loadMenu"
              />
            </template>
          </router-view>
        </el-main>
      </el-container>
    </el-container>

    <!-- 锁屏态：全屏覆盖层（非路由，锁定期间页面组件保持挂载；点击菜单直接进入，无二次确认） -->
    <LockScreen />

    <!-- 全局搜索（Ctrl+K / Cmd+K 唤起或顶栏按钮，纯前端匹配已授权菜单） -->
    <GlobalSearch ref="globalSearchRef" />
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
	/* 右上角更多菜单：图标+文字 flex 直排，整行可点（每项自身承载点击，不再内嵌 el-link） */
	.menu-dropdown {
		min-width: 148px;
		padding: 6px;
		.el-dropdown-menu__item {
			display: flex;
			align-items: center;
			gap: 8px;
			height: 34px;
			line-height: 34px;
			padding: 0 12px;
			border-radius: 4px;
			cursor: pointer;
			.el-icon {
				font-size: 15px;
				color: var(--el-text-color-secondary);
			}
			&:hover .el-icon {
				color: var(--el-color-primary);
			}
		}
	}
	/* 尺寸切换触发图标：大小写字母“aA”，小 a 叠在大 A 前，形成字号示意（替代无自带的 FontSize 图标） */
	.size-aa-icon {
		display: inline-flex;
		align-items: baseline;
		font-weight: 700;
		line-height: 1;
		.size-aa-min {
			font-size: 13px;
			margin-right: 1px;
		}
		.size-aa-major {
			font-size: 17px;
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
			display: flex;
			flex-direction: column;
			width: 100%;
			overflow: hidden;
			box-sizing: border-box;
			border-right: 1px solid var(--el-border-color-light);
			.sidebar-scrollbar {
				flex: 1;
				height: 100%;
			}
			.el-scrollbar__wrap {
				overflow-x: hidden;
			}
		}
	}
	.sidebar-brand {
		display: flex;
		align-items: center;
		gap: 10px;
		height: 60px;
		padding: 0 14px;
		border-bottom: 1px solid var(--el-border-color-light);
		background: var(--menu-sidebar-bg);
		&.is-collapse {
			justify-content: center;
			padding: 0;
		}
	}
	.sidebar-brand-logo {
		width: 36px;
		height: 36px;
		border-radius: 10px;
		flex: 0 0 auto;
	}
	.sidebar-brand-title {
		min-width: 0;
		overflow: hidden;
		text-overflow: ellipsis;
		white-space: nowrap;
		font-size: 16px;
		font-weight: 700;
		color: var(--el-text-color-primary);
	}
	.head-nav {
		display: flex;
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
			min-width: 0;
			display: flex;
			align-items: center;
			padding-right: 16px;
		}
		.head-nav-right {
			flex-shrink: 0;
			display: flex;
			align-items: center;
			margin: 0;
			padding: 0;
			list-style: none;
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
				display: flex;
				align-items: center;
				h3 {
					display: inline-flex;
					align-items: center;
					height: 50px;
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
					/* 顶栏搜索按钮（el-icon 包裹，与其他触发器图标同尺寸） */
					.search-icon {
						font-size: 20px;
					}
				}
			}
		}
	}
	.layout-breadcrumb {
		min-width: 0;
		font-size: 12px;
		:deep(.el-breadcrumb__item) {
			display: inline-flex;
			align-items: center;
		}
		:deep(.el-breadcrumb__inner) {
			color: var(--el-text-color-secondary);
			font-weight: 400;
			max-width: 220px;
			overflow: hidden;
			text-overflow: ellipsis;
			white-space: nowrap;
		}
		:deep(.el-breadcrumb__item:last-child .el-breadcrumb__inner) {
			color: var(--el-text-color-primary);
			font-weight: 600;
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
		display: flex;
		flex-direction: column;
		min-height: 0;
		position: relative;
		padding: 0 !important;
		overflow: hidden !important;
	}
	.layout-marquee {
		flex: 0 0 auto;
		padding: 8px 16px 6px;
		background: transparent;
	}
	.main-right > :not(.layout-marquee) {
		flex: 1 1 auto;
		min-height: 0;
	}
	.layout-marquee:empty {
		display: none;
		padding: 0;
	}
</style>
