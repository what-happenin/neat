<script setup lang="ts">
import { ArrowDown } from '@element-plus/icons-vue'
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { getLocalizationStatus } from '../../config'
import { useEnumStore } from '../../stores/enums'
import { setItem, STORAGE_KEYS } from '../../utils/storage'

/** LangSwitch 属性 */
export interface LangSwitchProps {
  /** 额外类名（用于控制文字颜色等） */
  colorClass?: string
}

const props = withDefaults(defineProps<LangSwitchProps>(), {
  colorClass: '',
})

const { locale } = useI18n()
const enumStore = useEnumStore()

// 全局开关：关闭多语言时隐藏切换入口（服务端同步：关闭态忽略 Accept-Language，统一返回默认语）
const i18nEnabled = computed(() => getLocalizationStatus().i18nEnabled)

function handleLangChange(lang: string) {
  locale.value = lang
  setItem(STORAGE_KEYS.lang, lang)
  enumStore.clear()
  location.reload()
}
</script>

<template>
  <el-dropdown v-if="i18nEnabled" trigger="click" class="lang-switch" @command="handleLangChange">
    <span class="el-dropdown-link" :class="props.colorClass">
      {{ locale === 'zh-CN' ? '中文' : 'En' }}
      <el-icon class="el-icon--right"><ArrowDown /></el-icon>
    </span>
    <template #dropdown>
      <el-dropdown-menu>
        <el-dropdown-item command="zh-CN">
          简体中文
        </el-dropdown-item>
        <el-dropdown-item command="en-US">
          English
        </el-dropdown-item>
      </el-dropdown-menu>
    </template>
  </el-dropdown>
</template>

<style scoped>
.el-dropdown-link {
	cursor: pointer;
	display: flex;
	align-items: center;
	outline: none;
    min-width: 40px;
    white-space: nowrap;   /* 防止中文两个字换行了 */
}
</style>
