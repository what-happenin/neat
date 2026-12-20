<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import { InfoFilled } from '@element-plus/icons-vue'
import { getCurrentInstance, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import AccountForm from './setting/AccountForm.vue'
import AiForm from './setting/AiForm.vue'
import EmailForm from './setting/EmailForm.vue'
import LoginForm from './setting/LoginForm.vue'
import SiteBaseForm from './setting/SiteBaseForm.vue'
import StorageForm from './setting/StorageForm.vue'

/** 补上 element-plus 的全局属性 $message 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/**
 * 系统设置页：Tab 容器壳。各 Tab 表单已拆分到 setting/ 子组件，
 * 每个子组件自包含 model/rules/load/save，本壳仅负责编排（加载全部 / 保存当前 Tab）。
 */
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const { t } = useI18n()

// 当前激活的 Tab（保存按钮按此提交对应表单）
const activeTab = ref('info')

// 子表单引用（通过 defineExpose 暴露 load/save）
const siteFormRef = ref<InstanceType<typeof SiteBaseForm> | null>(null)
const accountFormRef = ref<InstanceType<typeof AccountForm> | null>(null)
const emailFormRef = ref<InstanceType<typeof EmailForm> | null>(null)
const storageFormRef = ref<InstanceType<typeof StorageForm> | null>(null)
const aiFormRef = ref<InstanceType<typeof AiForm> | null>(null)
const loginFormRef = ref<InstanceType<typeof LoginForm> | null>(null)

/** 从子表单加载数据：保存前重新拉取，保证"保存的即当前页面值"且多端修改不冲突 */
async function reloadAll() {
  const loads = [
    siteFormRef.value?.load(),
    accountFormRef.value?.load(),
    emailFormRef.value?.load(),
    storageFormRef.value?.load(),
    aiFormRef.value?.load(),
    loginFormRef.value?.load(),
  ].filter(Boolean)
  await Promise.all(loads)
}

/** 保存当前激活 Tab：仅提交当前表单，避免"未动过的配置被全量覆盖" */
async function saveCurrentTab() {
  const form = {
    info: siteFormRef.value,
    account: accountFormRef.value,
    email: emailFormRef.value,
    upload: storageFormRef.value,
    ai: aiFormRef.value,
    login: loginFormRef.value,
  }[activeTab.value]

  if (!form?.save) {
    return
  }

  await form.save()
  proxy.$message.success(t('common.saveSuccess'))
}

onMounted(() => {
  reloadAll()
})
</script>

<template>
  <PageContainer>
    <PageForm :title="$t('system.config.title')">
      <template #headerExtra>
        <span class="save-tip">
          <el-icon class="save-tip__icon"><InfoFilled /></el-icon>
          {{ $t('system.config.saveTip') }}
        </span>
      </template>
      <el-tabs v-model="activeTab">
        <!-- 基本信息 -->
        <el-tab-pane :label="$t('system.config.tab.info')" name="info">
          <SiteBaseForm ref="siteFormRef" />
        </el-tab-pane>

        <!-- 账号设置（注册 + 安全策略） -->
        <el-tab-pane :label="$t('system.config.tab.account')" name="account">
          <AccountForm ref="accountFormRef" />
        </el-tab-pane>

        <!-- 邮箱设置 -->
        <el-tab-pane :label="$t('system.config.tab.email')" name="email">
          <EmailForm ref="emailFormRef" />
        </el-tab-pane>

        <!-- 上传设置 -->
        <el-tab-pane :label="$t('system.config.tab.upload')" name="upload">
          <StorageForm ref="storageFormRef" />
        </el-tab-pane>

        <!-- AI 设置（默认模型 + 白名单） -->
        <el-tab-pane :label="$t('system.config.tab.ai')" name="ai">
          <AiForm ref="aiFormRef" />
        </el-tab-pane>

        <!-- 登录设置（登录页背景/标语/登录方式开关） -->
        <el-tab-pane :label="$t('system.config.tab.login')" name="login">
          <LoginForm ref="loginFormRef" />
        </el-tab-pane>
      </el-tabs>

      <template #footer>
        <el-button v-permission="'system:setting:edit'" type="primary" @click="saveCurrentTab">
          {{ $t('system.config.confirmSave') }}
        </el-button>
        <el-button plain @click="$nav.back()">
          {{ $t('system.config.back') }}
        </el-button>
      </template>
    </PageForm>
  </PageContainer>
</template>

<style scoped lang="scss">
.save-tip {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  font-size: 13px;
  font-weight: normal;
  color: var(--el-color-primary);

  &__icon {
    font-size: 14px;
  }
}
</style>
