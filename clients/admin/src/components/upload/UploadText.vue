<script setup lang="ts">
import type { AxiosProgressEvent } from 'axios'
import type { UploadFile, UploadInstance, UploadRawFile, UploadRequestOptions } from 'element-plus'
import { ElMessage } from 'element-plus'
import { getCurrentInstance, reactive, ref, watchEffect } from 'vue'
import service from '@/request/http'

/** 上传接口返回的文件信息 */
export interface UploadTextResult {
  filePath: string
}

/** UploadText 属性 */
export interface UploadTextProps {
  /** 绑定的值 */
  modelValue?: string | null
  /** 上传地址 */
  action?: string
  /** 显示文本（占位） */
  placeholder?: string | null
  /** 上传大小 单位KB 默认5120KB */
  size?: number
  /** 是否加水印 1加水印0不加 默认0 */
  water?: number
  /** 生成缩略图 1生成0不生成 默认0 */
  thumb?: number
  /** 允许上传的类型（逗号分隔） */
  exts?: string
}

/** UploadText 事件 */
export interface UploadTextEmits {
  'update:modelValue': [val: string | null]
}

// 接收props传值
const props = withDefaults(defineProps<UploadTextProps>(), {
  modelValue: null,
  action: '/upload',
  placeholder: null,
  size: 5120,
  water: 0,
  thumb: 0,
  exts: 'jpg,jpeg,png,gif,bmp,webp',
})
// 通知父组件响应
const emit = defineEmits<UploadTextEmits>()
// 获取全局属性（setup 阶段组件实例与公共实例必然存在，断言仅为通过类型检查，运行期不变）
const proxy = getCurrentInstance()!.proxy!
// ref定义
const uploadRef = ref<UploadInstance>()
// 定义组件属性
const datas = reactive<{
  filePath: string | null
  imgSrc: string
  isImage: boolean
  isLoading: boolean
  buttonText: string
}>({
  filePath: null,
  imgSrc: '',
  isImage: false,
  isLoading: false,
  buttonText: '浏览...',
})

// 上传前检查
function handleBefore(file: UploadRawFile) {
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
  // 计算文件大小：file.size 单位为字节，props.size 为大小上限（单位 KB）
  const fileSize = Number.parseFloat(String(file.size / 1024)) // 转换成KB
  if (fileSize > props.size) {
    ElMessage.error(`错误：文件大小不能超过${props.size}KB`)
    return false
  }
  return true
}
// 上传文件
function handleUpload(data: UploadRequestOptions) {
  const formData = new FormData()
  formData.append('file', data.file)
  datas.isLoading = true
  service<unknown, UploadTextResult[]>({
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
      uploadRef.value!.clearFiles()
    })
}
// 上传成功
function handleSuccess(data: UploadTextResult[], file: UploadRawFile) {
  datas.filePath = data[0].filePath
  // 通知更新
  emit('update:modelValue', datas.filePath)
}
// 上传进度
function handleProcess(event: AxiosProgressEvent, file: UploadRawFile) {
  // 浏览器端上传进度事件始终带 total，断言仅为通过类型检查；run time 不变
  datas.buttonText = `${(event.loaded / event.total! * 100).toFixed(0)}%`
}
// 上传失败
function handleError(err: Error, file: UploadFile, fileList: UploadFile[]) {
  ElMessage.error(`错误：${err.message}`)
}
// 输入框变化
function inputChange() {
  // 通知更新
  emit('update:modelValue', datas.filePath)
}
// 验证是否是图片
function verifyImage(src?: string | null): boolean {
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
function setImage(src?: string | null) {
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
      <el-input v-model="datas.filePath" :placeholder="props.placeholder ?? undefined" @change="inputChange">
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
