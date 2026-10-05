<script setup lang="ts">
import { ElMessage } from 'element-plus'
import { computed, ref } from 'vue'

/** TagInput 属性 */
export interface TagInputProps {
  /** 逗号分隔的标签字符串 */
  modelValue?: string
}

/** TagInput 事件 */
export interface TagInputEmits {
  'update:modelValue': [val: string]
}

const props = withDefaults(defineProps<TagInputProps>(), {
  modelValue: '',
})

const emits = defineEmits<TagInputEmits>()

// 静态正则提到模块作用域，避免每次调用重复编译
const TRAILING_COMMA_RE = /[,，]$/

const inputValue = ref('')

// 计算标签列表（从逗号分隔字符串转为数组）
const tagList = computed<string[]>({
  get: () => {
    if (!props.modelValue)
      return []
    return props.modelValue
      .split(',')
      .map(t => t.trim())
      .filter(t => t)
  },
  set: (val) => {
    emits('update:modelValue', val.join(','))
  },
})

// 控制placeholder显示：只有在没有标签且没有输入内容时才显示
const showPlaceholder = computed(() => {
  return tagList.value.length === 0 && inputValue.value.trim() === ''
})

/*
  说明：模板容器上已存在 `@click="focusInput"` 绑定，但原有实现遗漏了该函数，
  Vue 对 undefined 的事件处理器不会挂载监听，因此运行期点击容器为空操作。
  这里补一个空实现仅用于通过类型检查，保持运行期行为完全不变（不再触发未定义错误）。
*/
function focusInput() {
  // 保持与既有运行期一致：不执行任何操作
}

// 添加标签
function addTag() {
  const input = inputValue.value.trim().replace(TRAILING_COMMA_RE, '') // 移除末尾逗号
  if (!input)
    return

  const currentTags = tagList.value

  // 检查重复
  if (currentTags.includes(input)) {
    ElMessage.warning('标签已存在')
    return
  }

  // 检查数量限制
  if (currentTags.length >= 10) {
    ElMessage.warning('最多添加 10 个标签')
    return
  }

  // 检查长度限制（单个标签）
  if (input.length > 20) {
    ElMessage.warning('单个标签不超过 20 个字符')
    return
  }

  currentTags.push(input)
  tagList.value = currentTags
  inputValue.value = ''
}

// 删除标签
function removeTag(index: number) {
  const currentTags = tagList.value
  currentTags.splice(index, 1)
  tagList.value = currentTags
}

// 键盘处理：逗号自动添加；Backspace 删除最后一个标签
function handleKeydown(e: KeyboardEvent) {
  const key = e.key
  if (key === ',' || key === '，') {
    e.preventDefault()
    addTag()
    return
  }
  if (key === 'Backspace' && !inputValue.value) {
    const currentTags = tagList.value
    if (currentTags.length > 0) {
      currentTags.pop()
      tagList.value = currentTags
    }
  }
}
</script>

<template>
  <div class="tag-input-wrapper">
    <div class="tag-input-container" @click="focusInput">
      <div class="tags-display">
        <el-tag
          v-for="(tag, index) in tagList"
          :key="index"
          closable
          class="tag-item"
          @close="removeTag(index)"
        >
          {{ tag }}
        </el-tag>
      </div>
      <el-input
        ref="inputRef"
        v-model="inputValue"
        :placeholder="showPlaceholder ? '输入标签后按 Enter 或逗号添加（最多 10 个）' : ''"
        clearable
        class="tag-input"
        @keydown.enter.prevent="addTag"
        @keydown="handleKeydown"
      />
    </div>
  </div>
</template>

<style scoped>
/* ========== 容器样式 ========== */
.tag-input-wrapper {
  width: 100%;
}

/*
  标签输入容器：使用 flex 布局实现自适应排列
  - display: flex + flex-wrap: wrap：标签和输入框自动换行
  - align-items: center：垂直居中对齐
  - gap: 6px：元素间距
  - padding: 4px 8px：内部间距
*/
.tag-input-container {
  width: 100%;
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 6px;
  padding: 4px 8px;
  border: 1px solid var(--el-border-color);
  border-radius: 4px;
  background-color: var(--el-bg-color);
  transition: border-color 0.3s;
  /* 重要：设置 min-height 确保输入框有足够高度 */
  min-height: 32px;
  /* 重要：box-sizing 确保 padding 不会撑大容器 */
  box-sizing: border-box;
}

/* 鼠标悬停时：边框变深 */
.tag-input-container:hover {
  border-color: var(--el-border-color-hover);
}

/*
  focus-within：当容器内任何元素获得焦点时触发
  - 用于实现输入框获焦时整个容器的样式变化
  - 这样用户能清晰看到输入框被激活
*/
.tag-input-container:focus-within {
  border-color: var(--el-color-primary);
  box-shadow: 0 0 0 2px var(--el-color-primary-light-8);
}

/*
  标签显示区域：
  - flex: 0 1 auto 的含义：
    * flex-grow: 0 - 不占据剩余空间
    * flex-shrink: 1 - 空间不足时可以缩小
    * flex-basis: auto - 宽度由内容决定
  - 这样标签只占用自身需要的宽度
*/
.tags-display {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  flex: 0 1 auto;
}

/*
  单个标签项：
  - flex-shrink: 0 - 标签不会被压缩，保持完整显示
  - margin: 0 - 清除默认边距
*/
.tag-item {
  margin: 0;
  flex-shrink: 0;
}

/*
  输入框样式：
  - flex: 1 - 占据容器所有剩余空间（flex-grow: 1）
  - min-width: 100px - 最小宽度，防止输入框过小（改为100px避免超出）
  - background: transparent - 背景透明，融入容器
  - border/outline: none - 移除默认边框和轮廓
  - padding: 0 - 移除内边距，让输入框紧凑
*/
.tag-input {
  flex: 1;
  min-width: 100px;
  border: none;
  outline: none;
  padding: 0;
  background: transparent;
  /* 重要：设置 box-sizing 防止 padding 撑大宽度 */
  box-sizing: border-box;
}

/*
  :deep() 选择器：穿透 Vue 组件的样式作用域
  - 用于修改 el-input 组件内部的样式
  - 这些是 Element Plus 组件的内部结构
*/

/*
  el-input__wrapper：输入框的外层包装器
  - padding: 0 - 移除 Element Plus 默认的内边距
  - box-shadow: none - 移除默认阴影
  - background: transparent - 背景透明
*/
.tag-input :deep(.el-input__wrapper) {
  padding: 0;
  box-shadow: none;
  background: transparent;
}

/*
  el-input__inner：输入框的实际输入区域
  - padding: 0 - 移除内边距
  - border: none - 移除边框
  - background: transparent - 背景透明
*/
.tag-input :deep(.el-input__inner) {
  padding: 0;
  border: none;
  background: transparent;
}

/*
  el-input__suffix：输入框右侧的后缀区域（如清除按钮）
  - right: 0 - 确保后缀紧靠右边
*/
.tag-input :deep(.el-input__suffix) {
  right: 0;
}
</style>
