<script setup lang="ts">
import type { DropdownInstance, TreeInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import { computed, getCurrentInstance, nextTick, onMounted, reactive, ref, watch } from 'vue'

/** 补上 element-plus 的全局属性 $message 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 下拉树节点（id 必填，其余字段通过索引签名承载业务数据） */
export interface DropdownSelectNode {
  id: number
  children?: DropdownSelectNode[]
  [key: string]: unknown
}

/** el-tree 的字段映射配置 */
export interface DropdownSelectPropsOptions {
  label: string
  children?: string
  [key: string]: unknown
}

/** DropdownSelect 属性 */
export interface DropdownSelectProps {
  /** 触发方式 */
  trigger?: string
  /** 占位文案 */
  placeholder?: string
  /** 绑定值：0 表示未选，null 表示无父级 */
  modelValue?: number | null
  /** 是否禁用 */
  disabled?: boolean
  /** 禁止选中的节点 id（不能将自己设为父级） */
  disabledId?: number
  /** 树数据（非 lazy 一次性数据源） */
  data?: DropdownSelectNode[]
  /** el-tree 字段映射 */
  propsOptions?: DropdownSelectPropsOptions
  /** 是否可清空 */
  clearable?: boolean
  /** 懒加载模式（用于大数据量树形，如地区按级加载） */
  lazy?: boolean
  /** 懒加载回调：node 为 el-tree 的 Node，level 0 根节点时加载顶级，否则按 node.data.id 加载子级 */
  load?: (node: unknown, resolve: (children: DropdownSelectNode[]) => void) => void
  /** 回显文案覆盖（lazy 模式数据未全量加载，由外部提供父级名称确保选中项正确显示） */
  modelLabel?: string
}

/** DropdownSelect 事件 */
export interface DropdownSelectEmits {
  'update:modelValue': [val: number | null]
  'change': [val: number | null]
}

// 接收props传值
const props = withDefaults(defineProps<DropdownSelectProps>(), {
  trigger: 'click',
  placeholder: '请选择..',
  modelValue: 0,
  disabled: false,
  disabledId: 0,
  data: () => [],
  propsOptions: () => ({
    label: 'title',
    children: 'children',
  }),
  clearable: false,
  lazy: false,
  load: undefined,
  modelLabel: '',
})
const emits = defineEmits<DropdownSelectEmits>()
// 获取全局属性（setup 阶段组件实例与公共实例必然存在，断言仅为通过类型检查，运行期不变）
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
// 定义ref
const drop = ref<DropdownInstance>()
const tree = ref<TreeInstance>()
// 定义变量
const datas = reactive<{ title: string, cleared: boolean }>({
  title: props.placeholder,
  cleared: false,
})

// 是否已选择有效值（0 代表占位/未选；null 代表"无父级"也视为已选）
const hasValue = computed(() => datas.title !== props.placeholder)

/**
 * 用户最后一次主动选中的 id。
 * lazy 模式下 `modelLabel` 是"外部注入的回显文案"（数据未全量加载，组件自己取不到名字），
 * 但用户主动选过之后必须以用户的选择为准，否则会被旧的外部文案覆盖回原值。
 */
let pickedKey: number | null = null

// 清空选择（恢复占位文案，并通知父组件）
function handleClear() {
  datas.title = props.placeholder
  pickedKey = null
  try { tree.value && tree.value.setCurrentKey(null) }
  catch {}
  // 清空时统一传递 null，父组件可按"未选择"处理（例如不附带查询参数）
  emits('update:modelValue', null)
  emits('change', null)
}

// 选中回调
function handleClick(item: DropdownSelectNode, _node: unknown, _tList: unknown) {
  // 虚拟节点（无父级）的特殊处理
  if (item.id === 0) {
    // 索引签名取值为 unknown，节点文案按约定为字符串（运行期不变）
    datas.title = item[props.propsOptions.label] as string
    pickedKey = null
    // 给父组件传值 null 表示无父级
    emits('update:modelValue', null)
    emits('change', null)
    // 触发组件的点击事件关闭下拉框
    drop.value!.handleClose()
    return
  }

  if (props.disabledId === item.id) {
    proxy.$message({ type: 'error', message: '不能将自己设为父级' })
    tree.value!.setCurrentKey(props.modelValue)
    return false
  }
  datas.title = item[props.propsOptions.label] as string
  // 先登记"用户主动选中的 id"，再 emit；这样随后触发的 syncSelection 不会用旧 modelLabel 覆盖
  pickedKey = item.id
  // 给父组件传值
  emits('update:modelValue', item.id)
  emits('change', item.id)
  // 触发组件的点击事件关闭下拉框
  drop.value!.handleClose()
}
// 迭代遍历树，查找指定 ID 的节点
function initData(obj: DropdownSelectNode[], targetId: number): boolean {
  for (const item of obj) {
    if (item.id === targetId) {
      datas.title = item[props.propsOptions.label] as string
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
      datas.title = noneNode[props.propsOptions.label] as string
      try { tree.value && tree.value.setCurrentKey(0) }
      catch {}
    }
  }
}

// 统一的初始化逻辑：当 data 和 modelValue 都准备好时执行
function syncSelection() {
  // lazy 模式：数据按级加载，选中的深层节点通常不在已加载数据里，
  // 因此文案回显由外部传入的 modelLabel（完整路径）覆盖；
  // 若该节点恰好已加载，同时补一次 setCurrentKey 让树内高亮也生效。
  if (props.lazy) {
    // 用户主动选过（modelValue === pickedKey）时以用户选择为准，不用外部文案覆盖；
    // 否则用外部传入的 modelLabel（完整路径）回显。
    if (props.modelLabel && props.modelValue !== pickedKey) {
      datas.title = props.modelLabel
    }
    if (props.modelValue && props.modelValue > 0) {
      try { tree.value && tree.value.setCurrentKey(props.modelValue) }
      catch {}
    }
    if (props.modelValue === null && props.data.length > 0) {
      handleNullValue()
    }
    return
  }

  if (!tree.value || props.data.length === 0)
    return

  if (props.modelValue === null) {
    handleNullValue()
  }
  // 与旧写法等价的收窄：null/0 均不大于 0，不会进入此分支
  else if (props.modelValue && props.modelValue > 0) {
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
  // 值不是用户刚点的那一个（属于外部驱动，如弹窗换了一条记录）→ 回到"外部回显"模式
  if (newVal !== pickedKey) {
    pickedKey = null
  }
  nextTick(() => {
    syncSelection()
  })
})

// 监视 modelLabel 赋值的方法（lazy 模式下父级名称由外部补偿接口异步回填，
// 补偿完成前 title 仍停留在占位文案，此处兜底刷新选中回显）
watch(() => props.modelLabel, (val) => {
  // 用户已主动选择后，不再被外部回显文案覆盖
  if (props.lazy && val && props.modelValue !== pickedKey) {
    datas.title = val
  }
})

// 挂载时兜底回显：弹窗 destroy-on-close 重建场景下 modelValue/modelLabel 初始即有值，
// watch 不会触发（无"变化"），这里主动刷新一次选中文案
onMounted(() => {
  syncSelection()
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
        <div class="dropdown-panel">
          <!-- lazy 模式下选中的深层节点不在已加载数据里（树上只加载到当前展开层级），
               这里单独回显当前选中项，保证"回显绑定"始终可见可核对 -->
          <div v-if="props.lazy && hasValue" class="current-row" :title="datas.title">
            <el-icon class="current-row__icon">
              <Check />
            </el-icon>
            <span class="current-row__text">{{ datas.title }}</span>
          </div>
          <el-dropdown-menu class="dropdown-menu">
            <el-tree
              ref="tree"
              :data="props.data"
              :props="props.propsOptions"
              :lazy="props.lazy"
              :load="props.lazy ? props.load : undefined"
              node-key="id"
              :default-expand-all="!props.lazy"
              :current-node-key="props.modelValue"
              :highlight-current="true"
              :expand-on-click-node="false"
              @node-click="handleClick"
            />
          </el-dropdown-menu>
        </div>
      </template>
    </el-dropdown>
  </div>
</template>

<style scoped>
/* 宽度由外层容器（如搜索区 inline-control）决定，组件自身撑满，不再写死 min-width */
.dropdown {
  width: 100%;
}

/* 下拉面板：lazy 模式下顶部多一行"当前选中"回显 */
.dropdown-panel {
  min-width: 220px;
}

.current-row {
  display: flex;
  align-items: center;
  gap: 6px;
  max-width: 360px;
  padding: 6px 12px;
  font-size: 13px;
  line-height: 20px;
  color: var(--el-color-primary);
  border-bottom: 1px solid var(--el-border-color-lighter);
}

.current-row__icon {
  flex: 0 0 auto;
}

.current-row__text {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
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
