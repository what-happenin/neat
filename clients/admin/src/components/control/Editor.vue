<script setup>
import { Editor, Toolbar } from '@wangeditor/editor-for-vue'
import { ElLoading } from 'element-plus'
import { getCurrentInstance, onBeforeUnmount, reactive, shallowRef, watchEffect } from 'vue'
import service from '@/request/http'
import '@wangeditor/editor/dist/css/style.css'
// 接收props传值
const props = defineProps({
  mini: {
    type: Boolean,
    default: false,
  },
  modelValue: {
    type: String,
    default: '',
  },
  placeholder: {
    type: String,
    default: '',
  },
})
// 通知父组件响应
const emits = defineEmits(['update:modelValue'])
// 引入 css

// 获取全局属性
const { proxy } = getCurrentInstance()
// 编辑器实例，必须用 shallowRef
const editorRef = shallowRef()
// 定义组件变量
const datas = reactive({
  isload: false,
  content: '',
  mode: props.mini ? 'simple' : 'default',
})

// 创建编辑器
function handleCreated(editor) {
  editorRef.value = editor // 记录 editor 实例，重要！
  // 如果动态加载时有问题，加上下面这些代码
  if (props.modelValue) {
    editorRef.value.setHtml(datas.content)
  }
}
// 编辑器响应
function handleChange(editor) {
  const html = editor.getHtml()
  // 替换图片成相对路径
  const newContent = proxy.$api.replaceEditor(html)
  // 通知更新
  emits('update:modelValue', newContent)
}
// 上传图片
function handleUploadImage(file, insertFn) {
  const formData = new FormData()
  formData.append('file', file)
  // 开始上传
  const loadingInstance = ElLoading.service({ body: true, lock: true })
  service({
    method: 'post',
    url: '/upload',
    data: formData,
    headers: { 'Content-Type': 'multipart/form-data' },
  })
    .then((res) => {
      const src = proxy.$api.loadFile(res[0].filePath)
      const name = res[0].fileName
      insertFn(src, name, '')
    })
    .catch(() => {
      // 错误提示由 http.js 拦截器统一处理
    })
    .finally(() => loadingInstance.close())
}
// 上传视频
function handleUploadVideo(file, insertFn) {
  const formData = new FormData()
  formData.append('file', file)
  // 开始上传
  const loadingInstance = ElLoading.service({ body: true, lock: true })
  service({
    method: 'post',
    url: '/upload',
    data: formData,
    headers: { 'Content-Type': 'multipart/form-data' },
  })
    .then((res) => {
      const src = proxy.$api.loadFile(res[0].filePath)
      insertFn(src, '')
    })
    .catch(() => {
      // 错误提示由 http.js 拦截器统一处理
    })
    .finally(() => loadingInstance.close())
}

// 编辑器工具栏配置
const toolbarConfig = { }
const editorConfig = {
  placeholder: props.placeholder,
  MENU_CONF: {
    // 配置上传图片
    uploadImage: {
      customUpload: handleUploadImage,
    },
    // 配置上传视频
    uploadVideo: {
      customUpload: handleUploadVideo,
    },
  },
}

// 组件销毁时，也及时销毁编辑器
onBeforeUnmount(() => {
  const editor = editorRef.value
  if (editor == null)
    return
  editor.destroy()
})

// 监视modelValue赋值的方法
watchEffect(() => {
  datas.content = proxy.$api.loadEditor(props.modelValue)
})
// 监视modelValue赋值的方法
/* watch(() => props.modelValue, (newVal, oldVal) => {
		//console.log('content：',newVal)
		//解决自动聚焦导致AJAX内容无法赋值
		if(!newVal) {
			datas.content = ''
			return false
		}
		var replaceStr = newVal.replace('<p><br></p>', '')
		if (replaceStr && !datas.isload) {
			let newContent = proxy.$api.loadEditor(newVal)
			datas.isload = true
			datas.content = newContent
		}
	}) */
</script>

<template>
  <div class="editor-container">
    <Toolbar
      class="toolbar-box"
      :editor="editorRef"
      :default-config="toolbarConfig"
      :mode="datas.mode"
    />
    <Editor
      v-model="datas.content"
      class="editor-box"
      :default-config="editorConfig"
      :mode="datas.mode"
      @on-created="handleCreated"
      @on-change="handleChange"
    />
  </div>
</template>

<style lang="scss">
	.editor-container {
		border: 1px solid var(--el-border-color);
		border-radius: 4px;
		z-index: 5;
		width: 100%;
		display: flex;
		flex-direction: column;
		min-width: 0; /* 允许在 flex 容器内收缩，避免超出 */
		flex: 1 1 auto; /* 在父级为 flex (.el-form-item__content) 时可收缩 */
		max-width: 100%;
		.toolbar-box {
			margin: 0;
			padding: 0;
			border-bottom: 1px solid var(--el-border-color);
			border-radius: 4px 4px 0 0;
			overflow: inherit;
		}
		.editor-box {
			margin: 0;
			padding: 0;
			line-height: normal;
			min-height: 380px; /* 调小默认最小高度，避免撑开产生横向滚动 */
			border-radius: 4px;
			overflow-x: hidden; /* 禁止横向滚动 */
			overflow-y: auto;
			max-width: 100%;
		}
		/* 防止编辑器内部产生横向滚动条 */
		:deep(.w-e-text-container) {
			overflow-x: hidden !important;
		}
		:deep(.w-e-text) {
			word-break: break-word;
			white-space: pre-wrap;
		}
	}
</style>
