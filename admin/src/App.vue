<script setup>
import { ElConfigProvider } from 'element-plus'
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'

const { messages, locale } = useI18n()

const elLocale = computed(() => {
  return messages.value[locale.value].el
})
</script>

<template>
  <ElConfigProvider :locale="elLocale">
    <router-view />
  </ElConfigProvider>
</template>
