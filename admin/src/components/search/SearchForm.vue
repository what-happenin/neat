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
  // 布局模式: 'grid' (默认, 响应式网格, 带label, 支持展开/收起) | 'inline' (行内布局, 无label, 紧凑)
  layout: {
    type: String,
    default: 'grid',
    validator: value => ['grid', 'inline'].includes(value),
  },
  // 默认显示行数 (收起状态)
  defaultCollapsedRows: {
    type: Number,
    default: 1,
  },
})

const emit = defineEmits(['update:modelValue', 'search', 'reset'])

const isExpand = ref(false)

// 网格列数配置 (与 el-col span 对应)
// span=6 => 24/6 = 4列
const GRID_SPAN = 6
const COLS_PER_ROW = 24 / GRID_SPAN

// 是否显示展开/收起按钮 (仅 Grid 模式)
const showCollapseBtn = computed(() => {
  if (props.layout === 'inline')
    return false
  return props.columns.length >= COLS_PER_ROW
})

// 计算当前显示的列
const visibleColumns = computed(() => {
  if (props.layout === 'inline' || isExpand.value) {
    return props.columns
  }
  // 收起状态下，保留最后一个位置给按钮
  const count = COLS_PER_ROW - 1
  return props.columns.slice(0, count)
})

// 计算按钮组的 Offset，使其始终靠右
const buttonOffset = computed(() => {
  const currentItemCount = visibleColumns.value.length
  // 计算当前行剩余的空位
  // 比如一行4列。当前有3个item。 3 % 4 = 3。 剩余 4 - 3 - 1(自己) = 0。 Offset=0。
  // 当前有4个item (满行)。 4 % 4 = 0。 剩余 4 - 0 - 1 = 3。 Offset=3*6 = 18。
  const remainder = currentItemCount % COLS_PER_ROW
  const emptySlots = COLS_PER_ROW - remainder - 1
  return emptySlots * GRID_SPAN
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
  <div class="search-form-container" :class="layout">
    <el-form
      ref="formRef"
      :model="modelValue"
      :label-width="layout === 'grid' ? '100px' : '0'"
      :inline="layout === 'inline'"
      class="search-form"
      @submit.prevent
    >
      <!-- Grid 布局 -->
      <el-row v-if="layout === 'grid'" :gutter="20">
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

        <!-- 操作按钮组 (始终在最后，且靠右) -->
        <el-col
          :span="6"
          :xs="24"
          :sm="12"
          :md="8"
          :lg="6"
          :xl="6"
          :offset="buttonOffset"
          class="operation-col"
        >
          <div class="operation-wrapper">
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
        </el-col>
      </el-row>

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
    /* 抵消最后一行 form-item 的 margin-bottom，减少底部留白 */
    margin-bottom: -14px;

    :deep(.el-form-item) {
      margin-bottom: 18px; /* 保持适度行间距 */
    }
  }

  .operation-col {
    display: flex;
    justify-content: flex-end; /* 按钮靠右 */
  }

  .operation-wrapper {
    display: flex;
    gap: 10px;
    align-items: center;
  }
}
</style>
