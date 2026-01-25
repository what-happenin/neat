<script setup>
import { Document, House, MagicStick, Postcard, Setting, SwitchButton } from '@element-plus/icons-vue'
import { useAccountMenu } from '@/composables/account/useAccountMenu'

// 图标映射
const iconMap = {
  ElIconHouse: House,
  ElIconPostcard: Postcard,
  ElIconDocument: Document,
  ElIconSetting: Setting,
  ElIconMagicStick: MagicStick,
}

// 解析图标
function resolveIcon(iconName) {
  return iconMap[iconName] || iconName
}

// 获取当前用户信息 (改为非阻塞模式，避免页面卡顿)
const userInfo = useState('dtcms_web_user_info')

// DEBUG: 打印详细日志排查菜单显示问题
console.log('=== Navbar Debug Start ===')
console.log('1. Navbar setup executed')
console.log('2. Current userInfo:', userInfo.value)

onMounted(async () => {
  console.log('=== Navbar Mounted ===')
  console.log('3. Checking userInfo in mounted:', userInfo.value)
  
  if (!userInfo.value) {
    console.log('4. User info missing, initiating fetch...')
    try {
      await useUser('info')
      console.log('5. Fetch success. New userInfo:', userInfo.value)
    }
    catch (e) {
      console.error('5. Fetch failed:', e)
    }
  }
 else {
    console.log('4. User info already exists, skipping fetch.')
  }
})

// 获取菜单配置
const { menuItems } = useAccountMenu()
console.log('6. Menu items loaded:', menuItems)

const route = useRoute()
console.log('7. Current route path:', route.path)

// 初始化默认激活项 (仅初始化一次，后续由 el-menu router 模式自动托管)
// 修复问题：避免 computed 导致 el-menu 在路由切换时重复初始化状态，引起菜单收缩闪烁
const defaultActive = route.path
console.log('8. Default active menu:', defaultActive)
console.log('=== Navbar Debug End ===')

// 退出登录
function exit() {
  useToken().remove()
}
</script>

<template>
  <div class="navbar">
    <!-- <div class="head-box">
      <div class="img-box">
        <img v-if="userInfo.avatar" :src="common.loadFile(userInfo.avatar)">
        <i v-else class="iconfont icon-user-full" />
      </div>
      <div class="txt-box">
        <div class="item">
          <span class="text">用户名</span>
          <span class="title">{{ userInfo.userName }}</span>
        </div>
        <div class="item">
          <span class="text">用户组</span>
          <span class="title">{{ userInfo.groupTitle }}</span>
        </div>
      </div>
    </div> -->
    <div class="nav-box">
      <el-menu
        mode="vertical"
        :unique-opened="true"
        :default-active="defaultActive"
        active-text-color="#ffd04b"
        background-color="#fff"
        text-color="unset"
        router
      >
        <template v-for="menu in menuItems" :key="menu.id">
          <el-sub-menu v-if="menu.children && menu.children.length" :index="menu.index">
            <template #title>
              <el-icon><component :is="resolveIcon(menu.icon)" /></el-icon>
              <span>{{ menu.title }}</span>
            </template>
            <el-menu-item v-for="child in menu.children" :key="child.path" :index="child.path">
              {{ child.title }}
            </el-menu-item>
          </el-sub-menu>
          <el-menu-item v-else :index="menu.path">
            <el-icon><component :is="resolveIcon(menu.icon)" /></el-icon>
            <span>{{ menu.title }}</span>
          </el-menu-item>
        </template>

        <el-menu-item index="/account/login" @click="exit">
          <el-icon><SwitchButton /></el-icon>
          <span>退出登录</span>
        </el-menu-item>
      </el-menu>
    </div>
  </div>
</template>

<style lang="scss" scoped>
$member-primary-color: var(--primary-color, #409EFF);
$member-active-color: var(--warn-color);
$member-bg-hover: rgba(0, 0, 0, 0.03);
$member-muted-3-color: var(--muted-3-color, #b1b1b1);

.navbar,
.navbar-skeleton {
  padding: 1.25rem;
  margin-bottom: 1.25rem;
  background: var(--main-bg-color);
  box-shadow: 0 0 10px var(--main-shadow);
  border-radius: var(--main-radius);
  min-height: 820px;
}

.navbar {
  .head-box {
    display: flex;
    margin-bottom: 1.25rem;
    padding-bottom: 1.25rem;
    border-bottom: 1px solid rgba(0, 0, 0, 0.05);

    .img-box {
      flex-shrink: 0;
      display: flex;
      justify-content: center;
      align-items: center;
      margin-right: 1rem;
      width: 3.375rem;
      height: 3.375rem;
      border-radius: 0.38rem;
      background: $member-bg-hover;
      overflow: hidden;

      i {
        color: $member-muted-3-color;
        font-size: 1.25rem;
      }
      .el-image, img {
        width: 100%;
        height: 100%;
      }
    }

    .txt-box {
      flex-grow: 1;
      text-overflow: ellipsis;
      white-space: nowrap;
      overflow: hidden;

      .item {
        display: flex;
        font-size: 0.93rem;
        line-height: 1.8em;
        .text {
          margin-right: 0.5rem;
          color: $member-muted-3-color;
        }
        .title {
          color: var(--main-color);
        }
      }
    }
  }

  .nav-box {
    // 覆盖 Element Plus 菜单缩进变量
    --el-menu-level-padding: 40px;

    :deep(.el-menu) {
      border: none;
    }
    :deep(.el-menu-item),
    :deep(.el-sub-menu__title) {
      color: var(--main-color);
      font-size: 0.94rem;
      height: 3.12rem;
      line-height: 3.12rem;

      &.is-active,
      &:hover {
        color: $member-active-color;
        border-radius: 0.38rem;
        background: $member-bg-hover;
      }
    }

    :deep(.el-sub-menu) {
      .el-menu-item {
        height: 2.8rem;
        line-height: 2.8rem;
        opacity: 0.9;

        position: relative;
        &.is-active::before {
          content: '';
          position: absolute;
          left: 1.5rem;
          top: 50%;
          transform: translateY(-50%);
          width: 4px;
          height: 4px;
          border-radius: 50%;
          background-color: $member-active-color;
        }
      }
    }
  }
}
</style>
