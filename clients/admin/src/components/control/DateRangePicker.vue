<script setup>
import { computed, ref } from 'vue'

const props = defineProps({
  modelValue: {
    type: [Array, String],
    default: () => [],
  },
  startPlaceholder: {
    type: String,
    default: '开始时间',
  },
  endPlaceholder: {
    type: String,
    default: '结束时间',
  },
})

const emit = defineEmits(['update:modelValue', 'change'])

const modelValue = computed({
  get: () => props.modelValue,
  set: val => emit('update:modelValue', val || []),
})

const defaultTime = ref([
  new Date(2000, 1, 1, 0, 0, 0),
  new Date(2000, 2, 1, 23, 59, 59),
])

const shortcuts = [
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
  // {
  //   text: '全部(默认)',
  //   value: () => {
  //       // 默认事件范围 一年前的某一天0点开始 到今天 23.59.59结束
  //       // 这里理解为比较宽泛的时间范围，或者根据用户描述 "默认事件范围 一年前的某一天0点开始 到今天 23.59.59结束"
  //       // 假设用户想要一个比较长的时间段作为"全部"或者"默认"
  //       // 实际上"全部"通常意味着清空筛选，但这里作为快捷选项，我们可以提供一个较大的范围
  //       // 或者按照用户描述：一年前的今天开始
  //       const end = dayjs().endOf('day').toDate()
  //       const start = dayjs().subtract(1, 'year').startOf('day').toDate()
  //       return [start, end]
  //   }
  // }
]

function handleChange(val) {
  emit('change', val)
}
</script>

<template>
  <el-date-picker
    v-model="modelValue"
    type="datetimerange"
    range-separator="~"
    :start-placeholder="startPlaceholder"
    :end-placeholder="endPlaceholder"
    format="YYYY-MM-DD"
    value-format="YYYY-MM-DD HH:mm:ss"
    :shortcuts="shortcuts"
    :default-time="defaultTime"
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
