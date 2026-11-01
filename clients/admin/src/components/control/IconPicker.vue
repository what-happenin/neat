<script setup lang="ts">
import type { IconCategoryKey } from '@/components/control/icon-picker'
/**
 * IconPicker 图标选择器
 *
 * 轻量自封装：不依赖第三方图标选择库。
 * 能力：全量 element-plus 图标 → 分类分组 + 名称搜索 + 网格预览 + 点击选中 + 清空。
 * 兼容：v-model 绑定图标名字符串（如 User / Setting），未知名称可手输（兜底）。
 *
 * 图标元数据与校验函数见同目录 icon-picker.ts。
 */
import { computed, ref } from 'vue'
import {
  ALL_ICON_NAMES,
  CATEGORY_LABELS,
  ICON_CATEGORY_MAP,

  isKnownIcon
} from '@/components/control/icon-picker'

// ============ Props / Emits ============

export interface IconPickerProps {
  /** 已选图标名（如 User / Setting）；未知名称允许手输兜底 */
  modelValue?: string
  /** 占位文案 */
  placeholder?: string
  /** 是否禁用 */
  disabled?: boolean
  /** 是否可清空 */
  clearable?: boolean
}

export interface IconPickerEmits {
  'update:modelValue': [val: string]
  'change': [val: string]
}

const props = withDefaults(defineProps<IconPickerProps>(), {
  modelValue: '',
  placeholder: '请选择图标，或直接输入图标名',
  disabled: false,
  clearable: true,
})

const emits = defineEmits<IconPickerEmits>()

// ============ 交互状态 ============

const popVisible = ref(false)
const activeCategory = ref<IconCategoryKey>('all')
const keyword = ref('')

/** 当前合法选中图标（未知名称返回空串，前缀不渲染） */
const selectedIconName = computed(() => (isKnownIcon(props.modelValue) ? props.modelValue : ''))

/** 分类页签列表 */
const categoryTabs = computed(() => {
  return (Object.keys(CATEGORY_LABELS) as IconCategoryKey[])
    .map(key => ({ key, label: CATEGORY_LABELS[key] }))
})

/** 过滤后的图标：先按分类，再按搜索关键词 */
const filteredIcons = computed(() => {
  let list = ALL_ICON_NAMES
  if (activeCategory.value !== 'all') {
    list = list.filter(name => ICON_CATEGORY_MAP.get(name) === activeCategory.value)
  }
  const kw = keyword.value.trim().toLowerCase()
  if (kw) {
    list = list.filter(name => name.toLowerCase().includes(kw))
  }
  return list
})

/** 打开面板时重置搜索与分类，便于重新筛选 */
function handleShow() {
  keyword.value = ''
  activeCategory.value = 'all'
}

/** 手输兜底：直接输入图标名时同步回写（trim 掉首尾空格） */
function handleInput(val: string) {
  emits('update:modelValue', val.trim())
}

/** 点击图标：选中并关闭面板 */
function handleSelect(name: string) {
  emits('update:modelValue', name)
  emits('change', name)
  popVisible.value = false
}

/** 清空已选 */
function handleClear() {
  emits('update:modelValue', '')
  emits('change', '')
}
</script>

<template>
  <el-popover
    v-model:visible="popVisible"
    placement="bottom-start"
    trigger="click"
    :width="380"
    :disabled="props.disabled"
    @show="handleShow"
  >
    <template #reference>
      <el-input
        :model-value="props.modelValue"
        :placeholder="props.placeholder"
        :disabled="props.disabled"
        class="icon-picker-input"
        @update:model-value="handleInput"
      >
        <template #prefix>
          <el-icon v-if="selectedIconName">
            <component :is="selectedIconName" />
          </el-icon>
        </template>
        <template v-if="props.clearable && props.modelValue" #suffix>
          <el-icon class="icon-picker-clear" @click.stop="handleClear">
            <CircleClose />
          </el-icon>
        </template>
      </el-input>
    </template>

    <div class="icon-picker-panel">
      <!-- 搜索框 -->
      <el-input v-model="keyword" size="small" placeholder="搜索图标名称" clearable class="icon-picker-search">
        <template #prefix>
          <el-icon><Search /></el-icon>
        </template>
      </el-input>

      <!-- 分类页签 -->
      <el-radio-group v-model="activeCategory" size="small" class="icon-picker-tabs">
        <el-radio-button v-for="tab in categoryTabs" :key="tab.key" :value="tab.key">
          {{ tab.label }}
        </el-radio-button>
      </el-radio-group>

      <!-- 图标网格 -->
      <div class="icon-picker-grid-wrap">
        <div v-if="filteredIcons.length > 0" class="icon-picker-grid">
          <div
            v-for="name in filteredIcons"
            :key="name"
            class="icon-picker-item"
            :class="{ 'is-active': name === props.modelValue }"
            :title="name"
            @click="handleSelect(name)"
          >
            <el-icon class="icon-picker-item__icon">
              <component :is="name" />
            </el-icon>
            <span class="icon-picker-item__name">{{ name }}</span>
          </div>
        </div>
        <el-empty v-else description="未找到匹配图标" :image-size="60" />
      </div>
    </div>
  </el-popover>
</template>

<style lang="scss" scoped>
.icon-picker-input {
  cursor: pointer;

  :deep(.el-input__inner) {
    cursor: pointer;
  }
}

.icon-picker-clear:hover {
  color: var(--el-color-danger);
}

.icon-picker-panel {
  .icon-picker-search {
    margin-bottom: 8px;
  }

  .icon-picker-tabs {
    display: flex;
    flex-wrap: wrap;
    margin-bottom: 8px;
  }

  .icon-picker-grid-wrap {
    max-height: 260px;
    overflow-y: auto;
    /* 移除横向滚动条：网格列用 minmax(0,1fr) 解决内容撑宽，这里兜底隐藏 */
    overflow-x: hidden;
    /* 纵向滚动条美化：与 TreeMenu mini 浮层统一为细条，避免原生滚动条突兀 */
    scrollbar-width: thin; /* Firefox */
    scrollbar-color: var(--el-border-color) transparent;

    &::-webkit-scrollbar {
      width: 6px;
    }
    &::-webkit-scrollbar-thumb {
      background: var(--el-border-color);
      border-radius: 3px;
    }
    &::-webkit-scrollbar-thumb:hover {
      background: var(--el-text-color-placeholder);
    }
  }

  .icon-picker-grid {
    display: grid;
    /* minmax(0,1fr)：列最小宽度为 0，防止长图标名把某列撑宽导致整表超出容器出横向滚动条 */
    grid-template-columns: repeat(5, minmax(0, 1fr));
    gap: 4px;
  }

  .icon-picker-item {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    padding: 6px 2px;
    border: 1px solid transparent;
    border-radius: 4px;
    cursor: pointer;
    transition: all 0.2s;

    &__icon {
      font-size: 20px;
      margin-bottom: 2px;
    }

    &__name {
      width: 100%;
      font-size: 10px;
      line-height: 14px;
      text-align: center;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      color: var(--el-text-color-secondary);
    }

    &:hover {
      background-color: var(--el-color-primary-light-9);
      border-color: var(--el-color-primary-light-7);

      .icon-picker-item__icon {
        color: var(--el-color-primary);
      }
    }

    &.is-active {
      background-color: var(--el-color-primary-light-8);
      border-color: var(--el-color-primary);

      .icon-picker-item__icon,
      .icon-picker-item__name {
        color: var(--el-color-primary);
      }
    }
  }
}
</style>
