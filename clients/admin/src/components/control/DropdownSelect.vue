<script setup>
import { computed, getCurrentInstance, nextTick, reactive, ref, watch } from 'vue'

// 接收props传值
const props = defineProps({
  trigger: {
    type: String,
    default: 'click',
  },
  placeholder: {
    type: String,
    default: '请选择..',
  },
  modelValue: {
    type: [Number, Object], // 允许 null（typeof null === 'object'）
    default: 0,
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  disabledId: {
    type: Number,
    default: 0,
  },
  data: {
    type: Array,
    default: [],
  },
  propsOptions: {
    type: Object,
    default: {
      label: 'title',
      children: 'children',
    },
  },
  clearable: {
    type: Boolean,
    default: false,
  },
})
const emits = defineEmits(['update:modelValue', 'change'])
// 获取全局属性
const { proxy } = getCurrentInstance()
// 定义ref
const drop = ref(null)
const tree = ref(null)
// 定义变量
const datas = reactive({
  title: props.placeholder,
  cleared: false,
})

// 是否已选择有效值（0 代表占位/未选；null 代表“无父级”也视为已选）
const hasValue = computed(() => datas.title !== props.placeholder)

// 清空选择（恢复占位文案，并通知父组件）
function handleClear() {
  datas.title = props.placeholder
  try { tree.value && tree.value.setCurrentKey(null) }
  catch {}
  // 清空时统一传递 null，父组件可按“未选择”处理（例如不附带查询参数）
  emits('update:modelValue', null)
  emits('change', null)
}

// 选中回调
function handleClick(item, node, tList) {
  // 虚拟节点（无父级）的特殊处理
  if (item.id === 0) {
    datas.title = item[props.propsOptions.label]
    // 给父组件传值 null 表示无父级
    emits('update:modelValue', null)
    emits('change', null)
    // 触发组件的点击事件关闭下拉框
    drop.value.handleClose()
    return
  }

  if (props.disabledId == item.id) {
    proxy.$message({ type: 'error', message: '不能将自己设为父级' })
    tree.value.setCurrentKey(props.modelValue)
    return false
  }
  datas.title = item[props.propsOptions.label]
  // 给父组件传值
  emits('update:modelValue', item.id)
  emits('change', item.id)
  // 触发组件的点击事件关闭下拉框
  drop.value.handleClose()
}
// 迭代遍历树，查找指定 ID 的节点
function initData(obj, targetId) {
  for (const item of obj) {
    if (item.id == targetId) {
      datas.title = item[props.propsOptions.label]
      try { tree.value && tree.value.setCurrentKey(item.id) }
      catch {}
      return true
    }
    if (item.children && item.children.length > 0) {
      if (initData(item.children, targetId)) {
        return true
      }
    }
  }
  return false
}

// 处理 null 值（无父级）
function handleNullValue() {
  if (props.modelValue === null && props.data.length > 0) {
    const noneNode = props.data.find(item => item.id === 0)
    if (noneNode) {
      datas.title = noneNode[props.propsOptions.label]
      try { tree.value && tree.value.setCurrentKey(0) }
      catch {}
    }
  }
}

// 统一的初始化逻辑：当 data 和 modelValue 都准备好时执行
function syncSelection() {
  if (!tree.value || props.data.length === 0)
    return

  if (props.modelValue === null) {
    handleNullValue()
  }
  else if (props.modelValue > 0) {
    initData(props.data, props.modelValue)
  }
  else if (props.modelValue === 0) {
    datas.title = props.placeholder
  }
}

// 监视 data 赋值的方法（分类树加载完成）
watch(() => props.data, (newVal) => {
  if (newVal.length > 0) {
    nextTick(() => {
      syncSelection()
    })
  }
})

// 监视 modelValue 赋值的方法（categoryId 变化）
watch(() => props.modelValue, (newVal) => {
  nextTick(() => {
    syncSelection()
  })
})
</script>

<template>
  <div class="dropdown">
    <el-dropdown ref="drop" :trigger="trigger" placement="bottom-start">
      <el-button class="select" plain>
        <span class="label" :class="{ 'is-placeholder': !hasValue }">{{ datas.title }}</span>
        <span class="icons">
          <el-icon v-if="props.clearable && hasValue" @click.stop="handleClear"><CircleClose /></el-icon>
          <el-icon><ArrowDown /></el-icon>
        </span>
      </el-button>
      <template #dropdown>
        <el-dropdown-menu class="dropdown-menu">
          <el-tree
            ref="tree"
            :data="props.data"
            :props="props.propsOptions"
            node-key="id"
            default-expand-all
            :current-node-key="props.modelValue"
            :highlight-current="true"
            :expand-on-click-node="false"
            @node-click="handleClick"
          />
        </el-dropdown-menu>
      </template>
    </el-dropdown>
  </div>
</template>

<style scoped>
/* 宽度由外层容器（如搜索区 inline-control）决定，组件自身撑满，不再写死 min-width */
.dropdown {
  width: 100%;
}

.dropdown :deep(.el-dropdown) {
  width: 100%;
}

.dropdown .select {
  width: 100%;
  min-width: 0;
  position: relative;
  display: inline-flex;
  align-items: center;
  justify-content: flex-start; /* 文本与内容靠左对齐 */
  text-align: left;            /* 文本靠左 */
  /* 为右侧固定图标区域预留空间，避免覆盖文字 */
  padding-right: 40px;
}

.dropdown .select .label {
  display: inline-block;
  max-width: 100%;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  padding-right: 6px;
}

/* 右侧图标始终固定在按钮最右侧，避免随文字长度变化而移动 */
.dropdown .select .icons {
  position: absolute;
  right: 10px;
  top: 50%;
  transform: translateY(-50%);
  display: inline-flex;
  gap: 6px;
}

/* 兼容 Element Plus 内部包裹层：强制内容靠左对齐 */
.dropdown .select :deep(.el-button__content) {
  justify-content: flex-start;
  width: 100%;
}

/* 让文本区域占据可用宽度，进一步保证左对齐与省略号显示 */
.dropdown .select .label {
  flex: 1 1 auto;
  text-align: left;
}

.dropdown .select .label.is-placeholder {
  color: var(--el-text-color-placeholder);
}
</style>
