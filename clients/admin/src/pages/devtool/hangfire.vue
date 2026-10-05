<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import { getCurrentInstance } from 'vue'
import { useUserStore } from '../../stores/user'
import config from '/public/config.js'

/** 补上 element-plus 的全局属性 $message 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const userStore = useUserStore()

function goHangfire() {
  const token = userStore?.token?.accessToken
  if (!token) {
    proxy.$message.error('尚未登录或令牌失效')
    return
  }
  window.location.href = `${config.baseApi}/admin/hangfire?access_token=${encodeURIComponent(token)}`
}

function openNew() {
  const token = userStore?.token?.accessToken
  if (!token) {
    proxy.$message.error('尚未登录或令牌失效')
    return
  }
  window.open(`${config.baseApi}/admin/hangfire?access_token=${encodeURIComponent(token)}`, '_blank')
}
</script>

<template>
  <div class="devtool-page">
    <div class="panel">
      <el-card shadow="hover" class="card">
        <div class="header">
          <div class="title">
            定时任务（Hangfire）
          </div>
          <div class="subtitle">
            使用当前登录令牌进入 Hangfire Dashboard
          </div>
        </div>
        <div class="content">
          <p>点击下方按钮将使用当前登录令牌跳转到 Hangfire Dashboard。</p>
          <div class="actions">
            <el-button type="primary" @click="goHangfire">
              打开 Hangfire 面板
            </el-button>
            <el-button @click="openNew">
              在新窗口打开
            </el-button>
          </div>
          <el-alert class="tip" type="info" :closable="false" show-icon title="说明">
            若无法访问，请确认当前账号具备 SuperAdmin 角色，且令牌未过期。
          </el-alert>
        </div>
      </el-card>
    </div>
  </div>
</template>

<style lang="scss" scoped>
.devtool-page {
  padding: 24px 20px; /* 页面上下留白更大 */
  background: #f6f8fb;
  min-height: calc(100vh - 64px);
}
.panel { min-width: 880px; margin: 0 auto; }
.card { border-radius: 10px; }
:deep(.el-card__body) { padding: 24px 28px; }
.header .title { font-size: 18px; font-weight: 600; margin: 4px 0 6px; }
.header .subtitle { font-size: 13px; color: var(--el-text-color-secondary); margin-bottom: 10px; }
.content p { margin: 12px 0 18px; color: var(--el-text-color-regular); }
.actions { margin-top: 6px; }
.actions :deep(.el-button) { min-width: 140px; }
.actions :deep(.el-button + .el-button) { margin-left: 12px; }
.tip { margin-top: 14px; }
</style>
