<script setup>
import { Document, House, MagicStick, Postcard, Setting, SwitchButton } from '@element-plus/icons-vue'
import { useAccountMenu } from '@/composables/account/useAccountMenu'
import common from '@/utils/common'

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

onMounted(async () => {
  console.log('Navbar mounted, checking user info...')
  if (!userInfo.value) {
    console.log('User info missing, fetching...')
    try {
      await useUser('info')
      console.log('User info fetched:', userInfo.value)
    }
    catch (e) {
      console.error('Failed to fetch user info:', e)
    }
  }
})

// 获取菜单配置
const { menuItems } = useAccountMenu()
const route = useRoute()

// 初始化默认激活项 (仅初始化一次，后续由 el-menu router 模式自动托管)
// 修复问题：避免 computed 导致 el-menu 在路由切换时重复初始化状态，引起菜单收缩闪烁
const defaultActive = route.path

// 退出登录
function exit() {
  useToken().remove()
}
</script>

<template>
  <div v-if="userInfo" class="navbar">
    <div class="head-box">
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
    </div>
    <div class="nav-box">
      <client-only>
        <el-menu
          mode="vertical"
          :unique-opened="true"
          :default-active="defaultActive"
          active-text-color="#ffd04b"
          background-color="#fff"
          text-color="unset"
          router
        >
          <!-- Dynamic Menu Rendering -->
          <template v-for="menu in menuItems" :key="menu.id">
            <el-sub-menu v-if="menu.children && menu.children.length" :index="menu.index">
              <template #title>
                <el-icon><component :is="menu.icon" /></el-icon>
                <span>{{ menu.title }}</span>
              </template>
              <el-menu-item v-for="child in menu.children" :key="child.path" :index="child.path">
                {{ child.title }}
              </el-menu-item>
            </el-sub-menu>
            <el-menu-item v-else :index="menu.path">
              <el-icon><component :is="menu.icon" /></el-icon>
              <span>{{ menu.title }}</span>
            </el-menu-item>
          </template>

          <el-menu-item index="/account/login" @click="exit">
            <el-icon><SwitchButton /></el-icon>
            <span>退出登录</span>
          </el-menu-item>
        </el-menu>
      </client-only>
    </div>
  </div>
  <div v-else class="navbar-skeleton">
    <el-skeleton :rows="5" animated />
  </div>
</template>
