<script setup lang="ts">
import type { Language } from 'element-plus/es/locale'
import { ElConfigProvider } from 'element-plus'
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useThemeStore } from '@/stores/theme'

const { messages, locale } = useI18n()
const themeStore = useThemeStore()

const elLocale = computed<Language>(() => {
  // 运行时 messages 为 { [locale]: { el: Element Plus 语言包, ...业务词条 } }，
  // vue-i18n 未声明该结构，这里按实际形状收窄（运行期不变）
  const localeMessages = messages.value as unknown as Record<string, { el: Language }>
  return localeMessages[locale.value].el
})
</script>

<template>
  <ElConfigProvider :locale="elLocale" :size="themeStore.size" :z-index="2000">
    <router-view />
  </ElConfigProvider>
</template>
