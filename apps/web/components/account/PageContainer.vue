<script setup>
/**
 * AccountPageContainer
 *
 * 会员中心页面标准容器。
 * 处理面包屑（通过 useState）、内边距和标准化插槽。
 *
 * 注意：父页面必须定义 `definePageMeta({ layout: 'member' })`
 *
 * 插槽：
 * - default: 主要内容
 * - toolbar: 顶部工具栏（搜索、按钮）
 * - footer: 底部操作栏
 */
const props = defineProps({
  // 面包屑项数组 (例如 ['会员中心', '设置'])
  breadcrumbs: {
    type: Array,
    default: () => [],
  },
  // 可选页面标题 (如果与最后一个面包屑不同)
  title: {
    type: String,
    default: '',
  },
})

// 自动更新全局面包屑状态
const globalBreadcrumbs = useState('account-breadcrumbs')
// 监听 props 变化以支持动态更新
watch(() => props.breadcrumbs, (newVal) => {
  if (newVal && newVal.length) {
    // 转换简单的字符串数组为对象数组格式
    globalBreadcrumbs.value = newVal.map((item) => {
      return typeof item === 'string' ? { text: item } : item
    })
  }
}, { immediate: true })
</script>

<template>
  <div class="account-page-container radius-box full pad-20">
    <!-- Toolbar Slot (Optional) -->
    <div v-if="$slots.toolbar" class="page-toolbar marb-20">
      <slot name="toolbar" />
    </div>

    <!-- Main Content Slot -->
    <div class="page-content">
      <slot />
    </div>

    <!-- Footer Slot (Optional) -->
    <div v-if="$slots.footer" class="page-footer mart-20">
      <slot name="footer" />
    </div>
  </div>
</template>

<style scoped>
/* Scoped styles if needed, but prefer global classes */
</style>
