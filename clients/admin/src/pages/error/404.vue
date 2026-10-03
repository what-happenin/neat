<script setup>
import { useRouter } from 'vue-router'

// 回到首页前需要清掉的后台菜单缓存键
const MENU_URL_STORAGE_KEY = 'neat_admin_menu_url'

const router = useRouter()

function backHome() {
  localStorage.removeItem(MENU_URL_STORAGE_KEY)
  router.push('/')
}
</script>

<template>
  <div class="exception">
    <div class="img-box">
      <img src="../../assets/images/404.svg">
    </div>
    <div class="content">
      <h1>404</h1>
      <div class="desc">
        抱歉，你访问的页面不存在或仍在开发中
      </div>
      <div class="action">
        <el-button type="primary" @click="backHome">
          返回首页
        </el-button>
      </div>
    </div>
  </div>
</template>

<style lang="scss">
	.exception {
		border-radius: 4px;
		display: flex;
		justify-content: center;
		align-items: center;
		height: 100%;
		.img-box {
			display: flex;
			padding-right: 52px;
			width: 200px;
			height: 200px;
			img {
				width: 100%;
			}
		}
		.content {
			h1 {
				color: #434e59;
				font-size: 72px;
				font-weight: 600;
				line-height: 72px;
				margin-bottom: 24px;
			}
			.desc {
				color: #666;
				font-size: 18px;
				line-height: 28px;
				margin-bottom: 16px;
			}
		}
	}
</style>
