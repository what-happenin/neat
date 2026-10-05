<script setup>
import { ElMessage } from 'element-plus'
import { getCurrentInstance, reactive, ref, watchEffect } from 'vue'
import service from '@/request/http'

/*
	 * modelValue 绑定的值
	 * action 上传地址
	 * placeholder 显示文本
	 * size 上传大小 单位KB 默认1024KB
	 * water 是否加水印 1加水印0不加 默认0
	 * thumb 生成缩略图 1生成0不生成 默认0
	 * exts 允许上传的类型 多个类型用逗号分开，例如 jpg,png,gif
	 */
const props = defineProps({
  modelValue: {
    type: String,
    default: null,
  },
  action: {
    type: String,
    default: '/upload',
  },
  placeholder: {
    type: String,
    default: null,
  },
  size: {
    type: Number,
    default: 5120,
  },
  water: {
    type: Number,
    default: 0,
  },
  thumb: {
    type: Number,
    default: 0,
  },
  exts: {
    type: String,
    default: 'jpg,jpeg,png,gif,bmp,webp',
  },
})
// 通知父组件响应
const emit = defineEmits(['update:modelValue'])
// 获取全局属性
const { proxy } = getCurrentInstance()
// ref定义
const uploadRef = ref(null)
// 定义组件属性
const datas = reactive({
  filePath: null,
  imgSrc: null,
  isImage: false,
  isLoading: false,
  buttonText: '浏览...',
})

// 上传前检查
function handleBefore(file) {
  const isUploadExt = false
  const fileName = file.name
  // 检查是否合法的扩展名
  if (!fileName.includes('.')) {
    ElMessage.error('错误：不支持的上传类型')
    return false
  }
  const ext = fileName.substring(fileName.lastIndexOf('.') + 1, fileName.length).toLowerCase()
  const extArr = props.exts.toLowerCase().split(',') // 允许的扩展名数组
  const extObj = extArr.find(val => val == ext)
  if (!extObj) {
    ElMessage.error('错误：不支持的上传类型')
    return false
  }
  // 计算文件大小
  const fileSize = Number.parseFloat(props.size / 1024) // 转换成KB
  if (fileSize > props.size) {
    ElMessage.error(`错误：文件大小不能超过${props.size}KB`)
    return false
  }
  return true
}
// 上传文件
function handleUpload(data) {
  const formData = new FormData()
  formData.append('file', data.file)
  datas.isLoading = true
  service({
    method: 'post',
    url: `${props.action}?water=${props.water}&thumb=${props.thumb}`,
    data: formData,
    headers: { 'Content-Type': 'multipart/form-data' },
    onUploadProgress: event => handleProcess(event, data.file),
  })
    .then((res) => {
      handleSuccess(res, data.file)
    })
    .catch(() => {
      // 错误提示由 http.js 拦截器统一处理
    })
    .finally(() => {
      datas.buttonText = '浏览...'
      datas.isLoading = false
      // 清空上传控制文件列表
      uploadRef.value.clearFiles()
    })
}
// 上传成功
function handleSuccess(data, file) {
  datas.filePath = data[0].filePath
  // 通知更新
  emit('update:modelValue', datas.filePath)
}
// 上传进度
function handleProcess(event, file) {
  datas.buttonText = `${(event.loaded / event.total * 100).toFixed(0)}%`
}
// 上传失败
function handleError(err, file, fileList) {
  ElMessage.error(`错误：${err.message}`)
}
// 输入框变化
function inputChange() {
  // 通知更新
  emit('update:modelValue', datas.filePath)
}
// 验证是否是图片
function verifyImage(src) {
  if (!src)
    return false
  const imgExtArr = ['jpg', 'jpeg', 'png', 'gif', 'webp']
  const startIndex = src.lastIndexOf('.')
  if (startIndex === -1) {
    return false
  }
  const ext = src.substring(startIndex + 1, src.length).toLowerCase()
  const extObj = imgExtArr.find(val => val == ext)
  if (extObj)
    return true
  return false
}
// 给预览图赋值
function setImage(src) {
  // 如果是图片则赋值给预览图
  datas.isImage = verifyImage(src)
  if (datas.isImage) {
    datas.imgSrc = proxy.$api.loadFile(src)
  }
}

// 监视modelValue赋值的方法
/* watch(() => props.modelValue, (newVal, oldVal) => {
		//if(!newVal) return
		datas.filePath = newVal
		setImage(newVal)
	}) */
watchEffect(() => {
  datas.filePath = props.modelValue
  setImage(props.modelValue)
})
</script>

<template>
  <div class="dt-upload-text">
    <div class="upload-box">
      <el-input v-model="datas.filePath" :placeholder="props.placeholder" @change="inputChange">
        <template v-if="datas.isImage" #prepend>
          <el-image :src="datas.imgSrc" fit="contain" :preview-src-list="new Array(datas.imgSrc)" />
        </template>
      </el-input>
      <el-upload
        ref="uploadRef"
        :disabled="datas.isLoading"
        :action="props.action"
        :show-file-list="false"
        :http-request="handleUpload"
        :before-upload="handleBefore"
        :on-error="handleError"
      >
        <el-button type="primary" :loading="datas.isLoading">
          {{ datas.buttonText }}
        </el-button>
      </el-upload>
    </div>
  </div>
</template>

<style lang="scss">
	.dt-upload-text {
		width: 100%;
		.upload-box {
			display: flex;
			justify-content: flex-start;
			align-items: center;
			.el-input-group__prepend{
				margin: 0;
				padding: 0;
				.el-image {
					padding: 1px 1px 1px 2px;
					height: var(--el-component-size);
					box-sizing: border-box;
				}
			}
			.el-input__wrapper {
				border-top-right-radius: 0px;
				border-bottom-right-radius: 0px;
			}
			.el-button {
				border-top-left-radius: 0px;
				border-bottom-left-radius: 0px;
			}
		}
	}
</style>
