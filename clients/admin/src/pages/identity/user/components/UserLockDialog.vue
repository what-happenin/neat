<script setup lang="ts">
/*
  锁定 / 解锁确认弹框（账号列表行操作 + 「更多」下拉共用）
  职责：确认文案 → 调 lock/unlock 接口 → 成功 toast → 通知列表刷新。
  交互沿用 ElMessageBox 确认框（保持与旧版视觉一致），组件化只是把
  文案 + 接口 + 刷新回调收口，避免在 list.vue 里重复堆 $confirm。
*/
import { ElMessage, ElMessageBox } from 'element-plus'
import { useI18n } from 'vue-i18n'

import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'

const emit = defineEmits<{ success: [] }>()

const { t } = useI18n()
const identityUserApi = createApi(IdentityUserApi)

/** 打开确认框：mode=lock 锁定 / unlock 解锁 */
async function open(id: number, mode: 'lock' | 'unlock') {
  const isLock = mode === 'lock'
  try {
    await ElMessageBox.confirm(
      t(isLock ? 'identity.user.tips.confirmLock' : 'identity.user.tips.confirmUnlock'),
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

  await (isLock
    ? identityUserApi.apiAdminIdentityIdentityUsersIdLockPost(id)
    : identityUserApi.apiAdminIdentityIdentityUsersIdUnlockPost(id))
  ElMessage.success(t(isLock ? 'identity.user.tips.lockSuccess' : 'identity.user.tips.unlockSuccess'))
  emit('success')
}

defineExpose({ open })
</script>

<!-- 承载方法的面板组件：无任何可见 UI，仅对外暴露 open() -->
<template>
  <span v-if="false" />
</template>
