<script setup>
import { computed, ref } from 'vue'

const props = defineProps({
  modelValue: {
    type: Object,
    required: true,
  },
  columns: {
    type: Array,
    default: () => [],
  },
  // 布局模式: 'auto' (默认，按条件数自动选择) | 'grid' (带label, 支持展开/收起) | 'inline' (无label, 紧凑)
  layout: {
    type: String,
    default: 'auto',
    validator: value => ['auto', 'grid', 'inline'].includes(value),
  },
  // 默认显示行数 (收起状态)
  defaultCollapsedRows: {
    type: Number,
    default: 1,
  },
})

const emit = defineEmits(['update:modelValue', 'search', 'reset'])

/** 条件数阈值：≥ 该值走 grid（带 label + 折叠），否则走 inline（轻量） */
const GRID_MIN_COLUMNS = 4

const isExpand = ref(false)

// 实际生效的布局：auto 时按条件数量自动选择（新骨架标准）
const effectiveLayout = computed(() => {
  if (props.layout !== 'auto')
    return props.layout
  return props.columns.length >= GRID_MIN_COLUMNS ? 'grid' : 'inline'
})

// 网格列数配置 (与 el-col span 对应): span=6 => 一行 4 列
const GRID_SPAN = 6
const COLS_PER_ROW = 24 / GRID_SPAN

// 是否显示展开/收起：条件数超过一行（> 4）才需要折叠
const showCollapseBtn = computed(() => {
  if (effectiveLayout.value === 'inline')
    return false
  return props.columns.length > COLS_PER_ROW
})

// 计算当前显示的列：收起时显示整行（4 个），不再为按钮让位
const visibleColumns = computed(() => {
  if (effectiveLayout.value === 'inline' || isExpand.value) {
    return props.columns
  }
  return props.columns.slice(0, COLS_PER_ROW)
})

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
      ref="formRef"
      :model="modelValue"
      :label-width="effectiveLayout === 'grid' ? '100px' : '0'"
      :inline="effectiveLayout === 'inline'"
      class="search-form"
      @submit.prevent
    >
      <!-- Grid 布局 -->
      <el-row v-if="effectiveLayout === 'grid'" :gutter="16">
        <!-- 动态生成搜索表单项 -->
        <el-col
          v-for="(item, index) in visibleColumns"
          :key="item.prop"
          :span="6"
          :xs="24"
          :sm="12"
          :md="8"
          :lg="6"
          :xl="6"
        >
          <el-form-item :label="item.label" :prop="item.prop">
            <template v-if="true">
              <!-- 自定义插槽 -->
              <slot v-if="item.slot" :name="item.slot" :row="item" />

              <!-- 下拉选择 -->
              <el-select
                v-else-if="item.type === 'select'"
                v-model="modelValue[item.prop]"
                :placeholder="item.placeholder || '请选择'"
                clearable
                style="width: 100%"
                @change="handleSearch"
              >
                <el-option
                  v-for="opt in item.options"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>

              <!-- 日期选择 -->
              <el-date-picker
                v-else-if="item.type === 'date-picker'"
                v-model="modelValue[item.prop]"
                :type="item.props?.type || 'date'"
                :placeholder="item.placeholder || '请选择日期'"
                :start-placeholder="item.props?.startPlaceholder || '开始日期'"
                :end-placeholder="item.props?.endPlaceholder || '结束日期'"
                :format="item.props?.format || 'YYYY-MM-DD'"
                :value-format="item.props?.valueFormat || 'YYYY-MM-DD'"
                clearable
                style="width: 100%"
                @change="handleSearch"
              />

              <!-- 文本输入 (默认) -->
              <el-input
                v-else
                v-model="modelValue[item.prop]"
                :placeholder="item.placeholder || '请输入'"
                clearable
                style="width: 100%"
                @keyup.enter="handleSearch"
                @clear="handleSearch"
              />
            </template>
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 操作按钮：整行靠右（不与条件抢同一行的格子，条件可完整占满一行） -->
      <div v-if="effectiveLayout === 'grid'" class="grid-actions">
        <el-button type="primary" icon="Search" @click="handleSearch">
          查询
        </el-button>
        <el-button icon="Refresh" @click="handleReset">
          重置
        </el-button>
        <el-button
          v-if="showCollapseBtn"
          type="primary"
          link
          class="expand-btn"
          @click="toggleCollapse"
        >
          {{ isExpand ? '收起' : '展开' }}
          <el-icon class="el-icon--right">
            <component :is="isExpand ? 'ArrowUp' : 'ArrowDown'" />
          </el-icon>
        </el-button>
      </div>

      <!-- Inline 布局 (紧凑，无 Label，无 Grid) -->
      <template v-else>
        <el-form-item v-for="(item, index) in visibleColumns" :key="item.prop" :prop="item.prop" style="margin-right: 18px;">
          <!-- 自定义插槽 -->
          <slot v-if="item.slot" :name="item.slot" :row="item" />

          <!-- 下拉选择 -->
          <el-select
            v-else-if="item.type === 'select'"
            v-model="modelValue[item.prop]"
            :placeholder="item.label || item.placeholder || '请选择'"
            clearable
            style="width: 180px"
            @change="handleSearch"
          >
            <el-option
              v-for="opt in item.options"
              :key="opt.value"
              :label="opt.label"
              :value="opt.value"
            />
          </el-select>

          <!-- 日期选择 -->
          <el-date-picker
            v-else-if="item.type === 'date-picker'"
            v-model="modelValue[item.prop]"
            :type="item.props?.type || 'date'"
            :placeholder="item.label || item.placeholder || '请选择日期'"
            :start-placeholder="item.props?.startPlaceholder || '开始日期'"
            :end-placeholder="item.props?.endPlaceholder || '结束日期'"
            :format="item.props?.format || 'YYYY-MM-DD'"
            :value-format="item.props?.valueFormat || 'YYYY-MM-DD'"
            clearable
            style="width: 240px"
            @change="handleSearch"
          />

          <!-- 文本输入 (默认) -->
          <el-input
            v-else
            v-model="modelValue[item.prop]"
            :placeholder="item.label || item.placeholder || '请输入'"
            clearable
            style="width: 180px"
            @keyup.enter="handleSearch"
            @clear="handleSearch"
          />
        </el-form-item>

        <el-form-item>
          <el-button type="primary" icon="Search" @click="handleSearch">
            查询
          </el-button>
          <el-button icon="Refresh" @click="handleReset">
            重置
          </el-button>
        </el-form-item>

        <!-- 轻量列表：操作按钮与搜索条件同行、靠右 -->
        <div v-if="$slots.actions" class="actions-slot">
          <slot name="actions" />
        </div>
      </template>
    </el-form>
  </div>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.search-form-container {
  /* 移除容器内边距，因为外层 el-card 已有 padding */
  padding: 0;
  background-color: transparent;

  .search-form {
    :deep(.el-form-item) {
      margin-bottom: 12px; /* 收紧搜索项上下间距（原 18） */
    }
  }

  /* Grid 模式：操作按钮整行靠右 */
  .grid-actions {
    display: flex;
    justify-content: flex-end;
    align-items: center;
    gap: 10px;
  }

  /* 轻量列表：搜索与操作同行，操作用按钮靠右 */
  &.inline {
    .search-form {
      display: flex;
      flex-wrap: wrap;
      align-items: flex-start;
    }

    .actions-slot {
      margin-left: auto;
      display: flex;
      align-items: center;
      gap: 10px;
    }
  }
}
</style>
