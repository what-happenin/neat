<script setup lang="ts">
import { computed, onMounted, watch } from 'vue'
import { useDictStore } from '@/stores/dict'

/**
 * 字典标签组件：列表值 → 字典标签 + 颜色。
 * 颜色映射自字典数据的 listClass（default/primary/success/info/warning/danger，FastapiAdmin 同款）。
 * 用法：<DictTag type-code="sys_user_sex" value="0" />
 */
const props = withDefaults(defineProps<{
  /** 字典类型码（如 sys_user_sex） */
  typeCode?: string
  /** 数据值（value） */
  value?: string | number
}>(), {
  typeCode: '',
  value: '',
})

const dictStore = useDictStore()

// 标签与颜色均从缓存派生（同一数据源，缓存刷新后同步更新，不再用一次性 ref）
const option = computed(() =>
  dictStore.cache[props.typeCode]?.find(o => String(o.value) === String(props.value)),
)

const label = computed(() => option.value?.label || '')

const tagType = computed<'primary' | 'success' | 'info' | 'warning' | 'danger' | ''>(() => {
  const normalized = (option.value?.listClass || 'default').toLowerCase()
  return normalized === 'default' ? '' : (normalized as 'primary' | 'success' | 'info' | 'warning' | 'danger')
})

function load() {
  if (props.typeCode)
    dictStore.getDict(props.typeCode)
}

onMounted(load)
watch(() => [props.typeCode, props.value], load)
</script>

<template>
  <el-tag :type="tagType" size="small" class="dict-tag">
    {{ label || value }}
  </el-tag>
</template>

<style scoped lang="scss">
.dict-tag {
  white-space: nowrap;
}
</style>
