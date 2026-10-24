<script setup lang="ts">
import { computed, ref } from 'vue'

/** 日期区间取值：数组（日期对）或字符串（value-format 后的区间结果） */
export type DateRangeValue = Date[] | string

/** 日期范围控件类型（仅范围类：不处理单日期） */
export type DateRangePickerType = 'daterange' | 'datetimerange' | 'monthrange'

/** 快捷选项 */
export interface DateRangeShortcut {
  text: string
  value: () => [Date, Date]
}

/** DateRangePicker 属性 */
export interface DateRangePickerProps {
  /** 绑定值 */
  modelValue?: DateRangeValue
  /** 范围控件类型（默认 datetimerange，兼容既有调用；搜索区可按需传 daterange） */
  type?: DateRangePickerType
  /** 开始时间占位文案 */
  startPlaceholder?: string
  /** 结束时间占位文案 */
  endPlaceholder?: string
  /** 面板显示格式（默认只显示日期，缩小占用宽度） */
  format?: string
  /** 值格式（影响 v-model 输出与后端取值，默认带时分秒） */
  valueFormat?: string
  /** 快捷项；传空数组 [] 表示不显示内置快捷项 */
  shortcuts?: DateRangeShortcut[] | null
  /** 默认时间（datetimerange 起止的时分秒，仅 type=datetimerange 生效） */
  defaultTime?: [Date, Date]
  /** 是否可清空 */
  clearable?: boolean
}

/** DateRangePicker 事件 */
export interface DateRangePickerEmits {
  'update:modelValue': [val: DateRangeValue]
  'change': [val: DateRangeValue]
}

const props = withDefaults(defineProps<DateRangePickerProps>(), {
  modelValue: () => [],
  type: 'datetimerange',
  startPlaceholder: '开始时间',
  endPlaceholder: '结束时间',
  format: 'YYYY-MM-DD',
  valueFormat: 'YYYY-MM-DD HH:mm:ss',
  shortcuts: undefined,
  defaultTime: undefined,
  clearable: true,
})

const emit = defineEmits<DateRangePickerEmits>()

const modelValue = computed<DateRangeValue>({
  get: () => props.modelValue,
  set: val => emit('update:modelValue', val || []),
})

const defaultTime = ref<[Date, Date]>(
  props.defaultTime ?? [
    new Date(2000, 1, 1, 0, 0, 0),
    new Date(2000, 2, 1, 23, 59, 59),
  ],
)

/** 内置快捷项：仅当 props.shortcuts 未显式提供时兜底展示 */
const builtinShortcuts: DateRangeShortcut[] = [
  {
    text: '最近一周',
    value: () => {
      const end = new Date()
      const start = new Date()
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 7)
      return [start, end]
    },
  },
  {
    text: '最近一个月',
    value: () => {
      const end = new Date()
      const start = new Date()
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 30)
      return [start, end]
    },
  },
  {
    text: '最近三个月',
    value: () => {
      const end = new Date()
      const start = new Date()
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 90)
      return [start, end]
    },
  },
  {
    text: '最近一年',
    value: () => {
      const end = new Date()
      const start = new Date()
      start.setTime(start.getTime() - 3600 * 1000 * 24 * 365)
      return [start, end]
    },
  },
]

/** 生效的快捷项：显式传入（含 []）则用之；undefined 时用内置 */
const effectiveShortcuts = computed<DateRangeShortcut[]>(() => {
  if (props.shortcuts)
    return props.shortcuts
  return props.shortcuts === null ? [] : builtinShortcuts
})

function handleChange(val: DateRangeValue) {
  emit('change', val)
}
</script>

<template>
  <el-date-picker
    v-model="modelValue"
    :type="type"
    range-separator="~"
    :start-placeholder="startPlaceholder"
    :end-placeholder="endPlaceholder"
    :format="format"
    :value-format="valueFormat"
    :shortcuts="effectiveShortcuts"
    :default-time="type === 'datetimerange' ? defaultTime : undefined"
    :clearable="clearable"
    class="date-range-picker"
    v-bind="$attrs"
    @change="handleChange"
  />
</template>

<style scoped>
.date-range-picker {
  width: 100%;
}

/*
  说明：type=datetimerange 默认按 "YYYY-MM-DD HH:mm:ss" 显示两个时间戳（≈450px 才放得下），
  故显式设置 format="YYYY-MM-DD" 只显示日期（value-format 仍带时分秒，后端拿到的值不变）；
  同时收紧 Element 区间选择器的左右内边距，给日期文案多留约 20px。
*/
.date-range-picker :deep(.el-range-editor) {
  padding-left: 8px;
  padding-right: 24px;
}
</style>
