<script setup lang="ts">
/*
  重置密码确认弹框（账号列表「更多」下拉复用）
  职责：二次确认 → 调 reset-password 接口 → 成功 toast → 通知列表刷新。
  后端保证响应不含明文密码；确认文案本就声明「不显示明文密码」。
*/
import { ElMessage, ElMessageBox } from 'element-plus'
import { useI18n } from 'vue-i18n'

import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'

const emit = defineEmits<{ success: [] }>()

const { t } = useI18n()
const identityUserApi = createApi(IdentityUserApi)

/** 打开确认框：id 为用户主键 */
async function open(id: number) {
  try {
    await ElMessageBox.confirm(
      t('identity.user.tips.confirmResetPassword'),
      t('common.tips'),
      {
        confirmButtonText: t('common.confirm'),
        cancelButtonText: t('common.cancel'),
        type: 'warning',
      },
    )
  }
  catch {
    return // 用户取消
  }

  await identityUserApi.apiAdminIdentityIdentityUsersIdResetPasswordPost(id)
  ElMessage.success(t('identity.user.tips.resetPasswordSuccess'))
  emit('success')
}

defineExpose({ open })
</script>

<!-- 承载方法的面板组件：无任何可见 UI，仅对外暴露 open() -->
<template>
  <span v-if="false" />
</template>
