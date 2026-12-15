<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useLayoutData } from '@/composables/useLayoutData'
import { useLockStore } from '@/stores/lock'

/**
 * 锁定确认对话框（锁屏入口的第一步：先确认再进入全屏锁屏态）。
 * 展示当前用户头像 + 用户名 + 「锁定屏幕」主按钮；可取消不锁定。
 */
const props = withDefaults(defineProps<{
  modelValue?: boolean
}>(), {
  modelValue: false,
})

const emits = defineEmits<{
  'update:modelValue': [val: boolean]
}>()

const { t } = useI18n()
const lockStore = useLockStore()
const { datas } = useLayoutData()

const visible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

/** 运行期 adminInfo 形状（接口未导出 realName，此处仅按运行期实际字段收窄，不改运行期值） */
interface LockAdminInfo {
  avatar?: string
  userName?: string
  realName?: string
}

/** 展示名：realName 优先，缺省回退 userName，再回退占位文案 */
const displayName = computed(() => {
  const info = datas.adminInfo as LockAdminInfo
  return info.realName || info.userName || t('account.profile.unnamed')
})

function confirmLock() {
  visible.value = false
  lockStore.lock()
}
</script>

<template>
  <el-dialog
    v-model="visible"
    :title="$t('account.lock.dialogTitle')"
    width="440px"
    append-to-body
    align-center
  >
    <div class="lock-confirm">
      <div class="lock-confirm__avatar">
        <el-avatar :size="56" :src="datas.adminInfo.avatar ? $api.loadFile(datas.adminInfo.avatar) : undefined">
          <el-icon :size="26">
            <UserFilled />
          </el-icon>
        </el-avatar>
      </div>
      <div class="lock-confirm__name">
        {{ displayName }}
      </div>
      <div class="lock-confirm__desc">
        {{ $t('account.lock.dialogDesc') }}
      </div>
    </div>
    <template #footer>
      <el-button @click="visible = false">
        {{ $t('common.cancel') }}
      </el-button>
      <el-button type="primary" icon="Lock" @click="confirmLock">
        {{ $t('account.lock.lockBtn') }}
      </el-button>
    </template>
  </el-dialog>
</template>

<style scoped lang="scss">
.lock-confirm {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 8px 0 12px;

  &__avatar {
    margin-bottom: 12px;
  }

  &__name {
    font-size: 16px;
    font-weight: 600;
    color: var(--el-text-color-primary);
  }

  &__desc {
    margin-top: 6px;
    font-size: 13px;
    color: var(--el-text-color-secondary);
  }
}
</style>
