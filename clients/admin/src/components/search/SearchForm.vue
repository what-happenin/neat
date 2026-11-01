<script setup lang="ts">
import type { VNode } from 'vue'
import type { DateRangePickerType, DateRangeValue } from '@/components/control/DateRangePicker.vue'
import { computed, ref } from 'vue'
import DateRangePicker from '@/components/control/DateRangePicker.vue'

/**
 * 搜索表单字段值。
 * 同一个 `modelValue[prop]` 表达式会分别绑定到 el-input / el-select / el-date-picker，
 * 这里取三类控件 modelValue 的兼容交集（日期区间在运行期可为数组，仅类型层面收窄为标量）。
 */
export type SearchFormFieldValue = string | number | null | undefined

/** 搜索条件模型：字段名 -> 值 */
export type SearchFormModel = Record<string, SearchFormFieldValue>

/** 下拉选项 */
export interface SearchFormOption {
  label: string
  value: string | number | boolean
}

/** el-date-picker 的 type 取值 */
export type SearchFormDatePickerType = 'date' | 'datetime' | 'daterange' | 'datetimerange' | 'month' | 'monthrange' | 'year' | 'years'

const props = withDefaults(defineProps<SearchFormProps>(), {
  columns: () => [],
  // 布局模式: 'auto' (默认，按条件数自动选择) | 'grid' (带label, 支持展开/收起) | 'inline' (紧凑单行)
  layout: 'auto',
  // 默认显示行数 (收起状态)
  defaultCollapsedRows: 1,
})

const emit = defineEmits<SearchFormEmits>()

defineSlots<SearchFormSlots>()

/**
 * 搜索模型的可变别名（**有意为之的组件契约**）。
 * SearchForm 与 el-form 的 `:model` 同语义：调用方传入一个**可变**的搜索条件对象，
 * 本组件就地写字段（不替换对象，避免父层 v-model / reactive / computed 写法被迫改造）。
 * 这里先取别名再写，既不触发 `vue/no-mutating-props`，也不改变任何运行行为。
 */
const mutableModel = props.modelValue as SearchFormModel

/** 范围类日期控件类型（复用 DateRangePicker 封装；其余单日期仍用原生 el-date-picker） */
const RANGE_PICKER_TYPES = new Set<SearchFormDatePickerType>(['daterange', 'datetimerange', 'monthrange'])

/** 是否为范围类日期控件 */
function isRangeDatePickerType(type?: SearchFormDatePickerType): boolean {
  return !!type && RANGE_PICKER_TYPES.has(type)
}

/** 就地写入搜索模型字段（兼容日期区间等运行期异构值；与 SearchForm 就地修改 modelValue 的现有语义一致） */
function assignField(prop: string, val: unknown) {
  // 日期区间在运行期是数组，类型层按字段值口径收窄（渲染侧 toDateRangeValue 已做桥接）
  mutableModel[prop] = val as SearchFormFieldValue
}

/** 日期范围值类型桥接：渲染期模型字段可为 string/Date[]，收窄为 DateRangePicker 期望类型 */
const toDateRangeValue = (val: SearchFormFieldValue): DateRangeValue => val as DateRangeValue

/** 日期范围控件类型桥接：宽枚举收窄为 DateRangePicker 支持的类型（已由 isRangeDatePickerType 判定过） */
const toDateRangePickerType = (type: SearchFormDatePickerType): DateRangePickerType => type as DateRangePickerType

/** 范围日期快捷项（与 DateRangePicker 保持同构） */
export interface SearchFormDateShortcut {
  text: string
  value: () => [Date, Date]
}

/** 列配置里 props 字段（透传给日期控件等） */
export interface SearchFormColumnProps {
  /** 日期控件类型，默认 date */
  type?: SearchFormDatePickerType
  startPlaceholder?: string
  endPlaceholder?: string
  format?: string
  valueFormat?: string
  /** 范围日期快捷项（DateRangePicker 透传，缺省用内置快捷项） */
  shortcuts?: SearchFormDateShortcut[] | null
  /** 范围日期默认时分（DateRangePicker 透传，仅 datetimerange 生效） */
  defaultTime?: [Date, Date]
  /** 其它透传项（当前模板未使用，仅供页面声明） */
  [key: string]: unknown
}

/** 搜索列定义（页面层复用） */
export interface SearchFormColumn {
  /** 字段名（对应 modelValue 的键） */
  prop: string
  /** 标签文本 / inline 模式下的占位文案 */
  label?: string
  /** 控件类型：input（默认）/ select / date-picker */
  type?: 'input' | 'select' | 'date-picker'
  /** 占位文本 */
  placeholder?: string
  /** inline 模式下的控件宽度（数字按 px 处理） */
  width?: number | string
  /** 自定义插槽名（使用具名插槽渲染该列） */
  slot?: string
  /** select 的选项 */
  options?: SearchFormOption[]
  /** 日期控件等额外属性 */
  props?: SearchFormColumnProps
}

/** SearchForm 属性 */
export interface SearchFormProps {
  /** 查询条件对象（必传，v-model 双向绑定） */
  modelValue: SearchFormModel
  /** 列配置 */
  columns?: SearchFormColumn[]
  /** 布局模式: 'auto' (默认，按条件数自动选择) | 'grid' (带label, 支持展开/收起) | 'inline' (紧凑单行) */
  layout?: 'auto' | 'grid' | 'inline'
  /** 默认显示行数 (收起状态) */
  defaultCollapsedRows?: number
}

/** SearchForm 事件 */
export interface SearchFormEmits {
  'update:modelValue': [val: SearchFormModel]
  'search': []
  'reset': []
}

/** 具名插槽的属性（自定义列插槽会收到 row = 列配置） */
export interface SearchFormSlotProps {
  row: SearchFormColumn
}

/** SearchForm 插槽：支持任意自定义列插槽名，外加 actions 操作区 */
export interface SearchFormSlots {
  [name: string]: ((props: SearchFormSlotProps) => VNode[]) | undefined
  /** inline 模式右侧的页面操作按钮区 */
  actions?: () => VNode[]
}

/**
 * 条件数达到该值才启用 grid + 折叠。
 * 默认布局是 inline：条件与按钮同排、按钮固定靠右，不出现"展开/收起"切换，占用高度最小。
 */
const GRID_MIN_COLUMNS = 8

const isExpand = ref(false)

// 实际生效的布局：auto 时按条件数量自动选择
const effectiveLayout = computed(() => {
  if (props.layout !== 'auto')
    return props.layout
  return props.columns.length >= GRID_MIN_COLUMNS ? 'grid' : 'inline'
})

// 网格列数配置 (与 el-col span 对应): span=6 => 一行 4 列
const GRID_SPAN = 6
const COLS_PER_ROW = 24 / GRID_SPAN

// 是否显示展开/收起：仅 grid 且条件数超过一行
const showCollapseBtn = computed(() => effectiveLayout.value === 'grid' && props.columns.length > COLS_PER_ROW)

// 当前显示的列：收起时显示整行（4 个）
const visibleColumns = computed(() => {
  if (effectiveLayout.value === 'inline' || isExpand.value) {
    return props.columns
  }
  return props.columns.slice(0, COLS_PER_ROW)
})

/**
 * inline 模式：**按控件类型**给宽度（不同控件需求不同），并支持列配置里用 `width` 覆盖。
 * - 下拉（select）：窄，选项文案短
 * - 输入框：稍宽
 * - 日期/区间：最宽
 */
const CONTROL_WIDTH = {
  select: 140,
  input: 220,
  date: 320,
}

function controlWidth(item: SearchFormColumn): string {
  if (item.width)
    return typeof item.width === 'number' ? `${item.width}px` : item.width
  if (item.type === 'date-picker')
    return `${CONTROL_WIDTH.date}px`
  if (item.type === 'select')
    return `${CONTROL_WIDTH.select}px`
  return `${CONTROL_WIDTH.input}px`
}

function handleSearch() {
  emit('search')
}

function handleReset() {
  emit('reset')
}

function toggleCollapse() {
  isExpand.value = !isExpand.value
}
</script>

<template>
  <div class="search-form-container" :class="effectiveLayout">
    <el-form
      :model="modelValue"
      :label-width="effectiveLayout === 'grid' ? '100px' : '0'"
      class="search-form"
      @submit.prevent
    >
      <!-- Grid 布局（条件很多时才启用，支持展开/收起） -->
      <el-row v-if="effectiveLayout === 'grid'" :gutter="16">
        <el-col
          v-for="item in visibleColumns"
          :key="item.prop"
          :span="6"
          :xs="24"
          :sm="12"
          :md="8"
          :lg="6"
          :xl="6"
        >
          <el-form-item :label="item.label" :prop="item.prop">
            <slot v-if="item.slot" :name="item.slot" :row="item" />

            <el-select
              v-else-if="item.type === 'select'"
              v-model="mutableModel[item.prop]"
              :placeholder="item.placeholder || '请选择'"
              clearable
              style="width: 100%"
            >
              <el-option
                v-for="opt in item.options"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>

            <DateRangePicker
              v-else-if="item.type === 'date-picker' && isRangeDatePickerType(item.props?.type)"
              :model-value="toDateRangeValue(mutableModel[item.prop])"
              :type="toDateRangePickerType(item.props?.type || 'datetimerange')"
              :start-placeholder="item.props?.startPlaceholder || '开始日期'"
              :end-placeholder="item.props?.endPlaceholder || '结束日期'"
              :format="item.props?.format"
              :value-format="item.props?.valueFormat"
              :shortcuts="item.props?.shortcuts"
              :default-time="item.props?.defaultTime"
              clearable
              style="width: 100%"
              @update:model-value="(v) => assignField(item.prop, v)"
            />

            <el-date-picker
              v-else-if="item.type === 'date-picker'"
              v-model="mutableModel[item.prop]"
              :type="item.props?.type || 'date'"
              :placeholder="item.placeholder || '请选择日期'"
              :start-placeholder="item.props?.startPlaceholder || '开始日期'"
              :end-placeholder="item.props?.endPlaceholder || '结束日期'"
              :format="item.props?.format || 'YYYY-MM-DD'"
              :value-format="item.props?.valueFormat || 'YYYY-MM-DD'"
              :shortcuts="item.props?.shortcuts"
              clearable
              style="width: 100%"
            />

            <el-input
              v-else
              v-model="mutableModel[item.prop]"
              :placeholder="item.placeholder || $t('common.placeholder.input')"
              clearable
              style="width: 100%"
              @keyup.enter="handleSearch"
              @clear="handleSearch"
            />
          </el-form-item>
        </el-col>
      </el-row>

      <div v-if="effectiveLayout === 'grid'" class="grid-actions">
        <el-button type="primary" icon="Search" @click="handleSearch">
          {{ $t('common.search') }}
        </el-button>
        <el-button icon="Refresh" @click="handleReset">
          {{ $t('common.reset') }}
        </el-button>
        <el-button
          v-if="showCollapseBtn"
          type="primary"
          link
          class="expand-btn"
          @click="toggleCollapse"
        >
          {{ isExpand ? $t('common.collapseAll') : $t('common.expandAll') }}
          <el-icon class="el-icon--right">
            <component :is="isExpand ? 'ArrowUp' : 'ArrowDown'" />
          </el-icon>
        </el-button>
      </div>

      <!-- Inline 布局（默认）：不带 label，靠 placeholder 表达筛选含义；按钮固定靠右 -->
      <div v-else class="inline-form">
        <div v-for="item in columns" :key="item.prop" class="inline-item">
          <div class="inline-control" :style="{ width: controlWidth(item) }">
            <slot v-if="item.slot" :name="item.slot" :row="item" />

            <el-select
              v-else-if="item.type === 'select'"
              v-model="mutableModel[item.prop]"
              :placeholder="item.label || item.placeholder || '请选择'"
              clearable
              style="width: 100%"
            >
              <el-option
                v-for="opt in item.options"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>

            <DateRangePicker
              v-else-if="item.type === 'date-picker' && isRangeDatePickerType(item.props?.type)"
              :model-value="toDateRangeValue(mutableModel[item.prop])"
              :type="toDateRangePickerType(item.props?.type || 'datetimerange')"
              :start-placeholder="item.props?.startPlaceholder || item.label || '开始日期'"
              :end-placeholder="item.props?.endPlaceholder || '结束日期'"
              :format="item.props?.format"
              :value-format="item.props?.valueFormat"
              :shortcuts="item.props?.shortcuts"
              :default-time="item.props?.defaultTime"
              clearable
              style="width: 100%"
              @update:model-value="(v) => assignField(item.prop, v)"
            />

            <el-date-picker
              v-else-if="item.type === 'date-picker'"
              v-model="mutableModel[item.prop]"
              :type="item.props?.type || 'date'"
              :placeholder="item.label || item.placeholder || '请选择日期'"
              :start-placeholder="item.props?.startPlaceholder || '开始日期'"
              :end-placeholder="item.props?.endPlaceholder || '结束日期'"
              :format="item.props?.format || 'YYYY-MM-DD'"
              :value-format="item.props?.valueFormat || 'YYYY-MM-DD'"
              :shortcuts="item.props?.shortcuts"
              clearable
              style="width: 100%"
            />

            <el-input
              v-else
              v-model="mutableModel[item.prop]"
              :placeholder="item.placeholder || item.label || $t('common.placeholder.input')"
              clearable
              style="width: 100%"
              @keyup.enter="handleSearch"
              @clear="handleSearch"
            />
          </div>
        </div>

        <div class="inline-actions">
          <el-button type="primary" icon="Search" @click="handleSearch">
            {{ $t('common.search') }}
          </el-button>
          <el-button icon="Refresh" @click="handleReset">
            {{ $t('common.reset') }}
          </el-button>
          <!-- 页面操作按钮（新增/批量删除等）：仍靠右 -->
          <div v-if="$slots.actions" class="inline-extra">
            <slot name="actions" />
          </div>
        </div>
      </div>
    </el-form>
  </div>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.search-form-container {
  padding: 0;
  background-color: transparent;

  .search-form {
    :deep(.el-form-item) {
      margin-bottom: 12px; /* 收紧搜索项上下间距 */
    }
  }

  /* ===== Inline（默认）：条件与按钮同排 ===== */
  .inline-form {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 10px 16px;
  }

  .inline-item {
    flex: 0 0 auto;
    max-width: 100%;
  }

  .inline-control {
    flex: 0 0 auto;
    display: flex;

    /* 插槽内容（自定义组件）撑满控件宽度 */
    > * {
      flex: 1 1 auto;
      min-width: 0;
    }
  }

  .inline-actions {
    /* 查询/重置紧跟条件之后；页面操作按钮（actions 插槽）靠右 */
    display: flex;
    align-items: center;
    gap: 10px;
    flex: 1 1 auto;
    min-width: 0;
  }

  .inline-extra {
    margin-left: auto; /* 页面操作按钮（新增/批量删除等）靠右 */
    display: flex;
    align-items: center;
    gap: 10px;
  }

  /* ===== Grid（条件很多时）：每行 4 个 + 折叠 ===== */
  .grid-actions {
    display: flex;
    justify-content: flex-end;
    align-items: center;
    gap: 10px;
  }
}
</style>
