<script setup lang="ts">
import { computed, onMounted, watch } from 'vue'
import { useDictStore } from '@/stores/dict'

/**
 * 字典下拉组件：按字典类型码从数据库字典取选项（label/value），默认选中 isDefault 项由业务绑定 v-model 决定。
 * 用法：<DictSelect v-model="form.sex" type-code="sys_user_sex" />
 */
const props = withDefaults(defineProps<{
  /** 字典类型码（如 sys_user_sex） */
  typeCode: string
  modelValue?: string | number
  placeholder?: string
  clearable?: boolean
  disabled?: boolean
  /**
   * 是否自动回填默认项：类型存在 IsDefault=true 项且当前无值时，加载后自动选中该项。
   * 默认关闭——默认选中由业务绑定 v-model 决定；需要"创建表单自动带默认值"时才开启。
   */
  autoDefault?: boolean
}>(), {
  modelValue: '',
  placeholder: '',
  clearable: true,
  disabled: false,
  autoDefault: false,
})

const emit = defineEmits<{
  'update:modelValue': [val: string | number | undefined]
  'change': [val: string | number | undefined]
}>()

const dictStore = useDictStore()

const options = computed(() => dictStore.cache[props.typeCode] ?? [])

/** 选项就绪且开启 autoDefault 且无当前值时，回填 IsDefault 项（仅一次） */
watch(options, (list) => {
  if (!props.autoDefault)
    return
  if (props.modelValue !== '' && props.modelValue != null)
    return
  const def = list.find(o => o.isDefault)
  if (def && def.value != null)
    emit('update:modelValue', def.value)
}, { immediate: true })

function load() {
  if (props.typeCode)
    dictStore.getDict(props.typeCode)
}

onMounted(load)
watch(() => props.typeCode, load)
</script>

<template>
  <el-select
    :model-value="modelValue"
    :placeholder="placeholder"
    :clearable="clearable"
    :disabled="disabled"
    :loading="!(typeCode in dictStore.cache)"
    class="dict-select"
    @update:model-value="(v: any) => emit('update:modelValue', v ?? undefined)"
    @change="(v: any) => emit('change', v ?? undefined)"
  >
    <el-option
      v-for="opt in options"
      :key="opt.value"
      :label="opt.label"
      :value="opt.value ?? ''"
    />
  </el-select>
</template>

<style scoped lang="scss">
.dict-select {
  width: 100%;
}
</style>
