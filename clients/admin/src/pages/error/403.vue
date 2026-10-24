<script setup lang="ts">
import { useRouter } from 'vue-router'
import { removeItem, STORAGE_KEYS } from '../../utils/storage'

const router = useRouter()

function backHome() {
  // 回到首页前清掉后台菜单缓存
  removeItem(STORAGE_KEYS.menuUrl)
  router.push('/')
}
</script>

<template>
  <div class="exception">
    <div class="code-box">
      403
    </div>
    <div class="content">
      <h1>页面禁止访问</h1>
      <div class="desc">
        抱歉，你没有权限访问该页面，请联系管理员授权
      </div>
      <div class="action">
        <el-button type="primary" @click="backHome">
          返回首页
        </el-button>
      </div>
    </div>
  </div>
</template>

<style lang="scss" scoped>
.exception {
  border-radius: 4px;
  display: flex;
  justify-content: center;
  align-items: center;
  height: 100%;
  .code-box {
    padding-right: 52px;
    width: 200px;
    height: 200px;
    display: flex;
    justify-content: center;
    align-items: center;
    color: var(--el-color-warning);
    font-size: 88px;
    font-weight: 700;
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
