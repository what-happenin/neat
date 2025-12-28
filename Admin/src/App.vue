<template>
  <el-config-provider :locale="elLocale">
    <router-view />
  </el-config-provider>
</template>

<script setup>
import { computed } from 'vue'
import { ElConfigProvider } from 'element-plus'
import { useI18n } from 'vue-i18n'

const { messages, locale } = useI18n()

const elLocale = computed(() => {
  return messages.value[locale.value].el
})
</script>
