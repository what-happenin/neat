<script setup lang="ts">
import type { AxiosProgressEvent } from 'axios'
import type { UploadFile, UploadInstance, UploadRawFile, UploadRequestOptions } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import { CircleCloseFilled } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getCurrentInstance, onMounted, reactive, ref, watchEffect } from 'vue'
import { VueCropper } from 'vue-cropper'
import service from '@/request/http'
import 'vue-cropper/dist/index.css'

/*
  说明：vue-cropper 的类型壳（src/types/vue-cropper.d.ts）将组件声明为宽松的
  `DefineComponent<{}, {}, any>`，实例方法未静态暴露。这里按运行期实际调用的方法
  定义一个最小实例接口，供模板 ref 断言使用（不引入 any，运行期不变）。
*/
export interface VueCropperInstance {
  getCropBlob: (callback: (blob: Blob) => void) => void
  startCrop: () => void
  stopCrop: () => void
  rotateLeft: () => void
  rotateRight: () => void
  changeScale: (num: number) => void
  clearCrop: () => void
}

/** 补上 element-plus 的全局属性 $message 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 上传接口返回的文件信息 */
export interface UploadImageResult {
  filePath: string
}

/** 裁剪比例选项 */
export interface UploadImageFixedItem {
  label: string
  value: number[]
}

/** UploadImage 属性 */
export interface UploadImageProps {
  /** 绑定值（图片地址） */
  modelValue?: string | null
  /** 上传地址 */
  action?: string
  /** 上传大小 单位KB 默认5120KB */
  size?: number
  /** 对话框标题 */
  title?: string
  /** 预览框宽高（px） */
  boxwh?: number
}

/** UploadImage 事件 */
export interface UploadImageEmits {
  'update:modelValue': [val: string]
}

// 接收props传值
const props = withDefaults(defineProps<UploadImageProps>(), {
  modelValue: null,
  action: '/upload',
  size: 5120,
  title: '上传图片',
  boxwh: 98,
})

// 通知父组件响应
const emit = defineEmits<UploadImageEmits>()

// 图片 MIME 校验正则（提到模块作用域，避免每次调用重复编译）
const imageTypeRegex = /^image\/\w+$/i

// 获取全局属性（setup 阶段组件实例与公共实例必然存在，断言仅为通过类型检查，运行期不变）
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
// ref定义
const cropperRef = ref<VueCropperInstance>()
const uploadRef = ref<UploadInstance>()
// 定义组件属性
const datas = reactive<{
  showDialog: boolean
  fullDialog: boolean
  imgSrc: string
  uploadFlag: boolean
  uploadPercent: number
}>({
  showDialog: false,
  fullDialog: false,
  imgSrc: '',
  uploadFlag: false,
  uploadPercent: 0,
})

// 删除图片
function handleDelete() {
  if (datas.imgSrc) {
    if (props.modelValue) {
      service({ method: 'delete', url: `${props.action}?fileUri=${props.modelValue}` })
        .then(() => {
          ElMessage.success('删除成功')
        })
        .catch(() => {
          // 错误提示由 http.js 拦截器统一处理
        })
    }
    datas.imgSrc = ''
    emit('update:modelValue', '')
  }
}

// 定义裁剪属性
const options = reactive<{
  remoteType: number
  imgUri: string
  imgSource: string
  fixed: boolean
  fixedSelect: '' | number[]
  fixedNumber: number[]
  fillColor: string
  outputType: string
  outputSize: number
  fixedItems: UploadImageFixedItem[]
}>({
  remoteType: 0, // 远程代理
  imgUri: '', // 远程文件网址
  imgSource: '', // 画布图片地址
  fixed: false, // 是否开启截图框宽高固定比例
  fixedSelect: '', // 选择框选中的值，分开绑定
  fixedNumber: [1, 1], // 截图框的宽高比例, 开启fixed生效
  fillColor: '#ffffff', // 导出时背景颜色填充
  outputType: 'webp', // jpeg, png, webp
  outputSize: 0.8, // 裁剪生成图片的质量0.1-1
  fixedItems: [
    { label: '1：1', value: [1, 1] },
    { label: '4：3', value: [4, 3] },
    { label: '3：4', value: [3, 4] },
    { label: '16：9', value: [16, 9] },
    { label: '9：16', value: [9, 16] },
  ],
})

// 选取后检查
function handleBefore(file: UploadRawFile) {
  const isImage = imageTypeRegex.test(file.type)
  if (!isImage) {
    ElMessage.error('错误：只能上传图片文件')
    return false
  }
  const fileSize = Number.parseFloat(String(file.size / 1024)) // 字节转为KB
  if (fileSize > props.size) {
    ElMessage.error(`错误：图片大小不能超过${props.size}KB`)
    return false
  }
  return true
}
// 选取文件后
function handleChange(file: UploadFile) {
  // on-change 阶段 raw 已存在，断言仅为通过类型检查，运行期不变
  options.imgSource = window.URL.createObjectURL(file.raw!)
  options.imgUri = '' // 清空远程图片URL
}
// 上传裁剪图片
function handleCropUpload() {
  // 检查是否有上传文件
  if (!options.imgSource) {
    ElMessage.error('错误提示：没有找到上传文件')
    return
  }
  // 关闭Dialog窗体
  datas.showDialog = false
  // 开始上传
  cropperRef.value!.getCropBlob((data) => {
    const formData = new FormData()
    formData.append('file', data)
    uploadFile(formData)
  })
}
// 上传原图
function handleSourceUpload(data: UploadRequestOptions) {
  const formData = new FormData()
  formData.append('file', data.file)
  uploadFile(formData)
}
// 提交上传（统一处理进度、状态与完成清理）
function uploadFile(formData: FormData) {
  datas.uploadFlag = true
  datas.uploadPercent = 0
  service<unknown, UploadImageResult[]>({
    method: 'post',
    url: `${props.action}`,
    data: formData,
    headers: { 'Content-Type': 'multipart/form-data' },
    onUploadProgress: handleProcess,
  })
    .then((res) => {
      options.imgSource = '' // 清空文件
      handleSuccess(res)
    })
    .catch(() => {
      // 错误提示由 http.js 拦截器统一处理
    })
    .finally(() => {
      datas.uploadFlag = false
      datas.uploadPercent = 0
      // 清空上传控制文件列表
      uploadRef.value!.clearFiles()
    })
}
// 上传成功
function handleSuccess(data: UploadImageResult[]) {
  // 拼接得到图片url
  const imageUrl = data[0].filePath
  datas.imgSrc = proxy.$api.loadFile(imageUrl)
  // 触发事件，父组件会修改绑定的value值
  emit('update:modelValue', imageUrl)
}
// 上传进度
function handleProcess(event: AxiosProgressEvent) {
  // 浏览器端上传进度事件始终带 total，断言仅为通过类型检查；run time 不变
  datas.uploadPercent = Math.abs(Number((event.loaded / event.total! * 100).toFixed(0)))
}
// 上传出错时
function handleError(err: Error) {
  ElMessage.error(`错误：${err}`)
}
// 启用裁剪功能
function cropStart() {
  if (!options.imgSource)
    return
  cropperRef.value!.startCrop()
}
// 取消裁剪
function cropStop() {
  if (!options.imgSource)
    return
  cropperRef.value!.stopCrop()
}
// 图片左旋转
function cropRotateLeft() {
  if (!options.imgSource)
    return
  cropperRef.value!.rotateLeft()
}
// 图片右旋转
function cropRotateRight() {
  if (!options.imgSource)
    return
  cropperRef.value!.rotateRight()
}
// 图片缩放
function cropChangeScale(num: number) {
  if (!options.imgSource)
    return
  cropperRef.value!.changeScale(num)
}
// 图片比例
function cropFixedNumber() {
  // 清除截图
  cropperRef.value!.clearCrop()
  // 检查是否没有选中值
  if (options.fixedSelect) {
    // 开启比例
    if (!options.fixed)
      options.fixed = true
    // 设置比例值
    options.fixedNumber = options.fixedSelect
  }
  else {
    // 关闭比例
    options.fixed = false
  }
}
// 载入远程图片
function cropLoadRemote() {
  if (!options.imgUri)
    return
  const uriSource = options.imgUri.trim()
  if (options.remoteType === 1) {
    // 请求服务器获取图片
    service<unknown, string>({ url: `/upload/remote?uri=${encodeURIComponent(uriSource)}` })
      .then((res) => {
        options.imgSource = res
      })
      .catch(() => {
        // 错误提示由 http.js 拦截器统一处理
      })
  }
  else {
    // 不使用代理直接赋值
    options.imgSource = uriSource
  }
}
// 提交原图上传
function submitSourceUpload() {
  // 检查远程图片URL，如果非空则直接赋值地址
  if (options.imgUri) {
    // 检查是否有上传文件
    if (!options.imgUri.startsWith('http')) {
      ElMessage.error('错误：图片的URL格式有误')
      return
    }
    datas.showDialog = false // 关闭Dialog
    // 触发事件，父组件会修改绑定的value值
    emit('update:modelValue', options.imgUri)
    return
  }
  // 检查是否有上传文件
  if (!options.imgSource) {
    ElMessage.error('错误：没有找到上传文件')
    return
  }
  // 关闭Dialog窗体
  datas.showDialog = false
  // 否则使用上传控制
  uploadRef.value!.submit()
}

// 页面挂载完成
onMounted(() => {
  // 如果页面宽度小于600则全屏Dialog
  if (window.innerWidth < 600)
    datas.fullDialog = true
})

// 监视modelValue赋值的方法
watchEffect(() => {
  datas.imgSrc = proxy.$api.loadFile(props.modelValue)
})
</script>

<template>
  <div class="dt-upload-image">
    <div class="image-box" :style="`width:${props.boxwh}px;height:${props.boxwh}px;`" @click="datas.showDialog = true">
      <img v-if="datas.imgSrc" :src="datas.imgSrc">
      <el-icon v-if="datas.imgSrc" class="delete-icon" @click.stop="handleDelete">
        <CircleCloseFilled />
      </el-icon>
      <el-icon v-else-if="!datas.uploadFlag">
        <Plus />
      </el-icon>
      <el-progress v-if="datas.uploadFlag" type="circle" :percentage="datas.uploadPercent" :width="props.boxwh - 22" />
    </div>
    <el-dialog v-model="datas.showDialog" :title="props.title" :fullscreen="datas.fullDialog" append-to-body>
      <div class="cropper-wrap">
        <div class="canvas-box">
          <div v-if="datas.imgSrc && !options.imgSource" class="img-box">
            <img :src="datas.imgSrc">
          </div>
          <VueCropper
            v-else
            ref="cropperRef"
            :info="true"
            :full="true"
            :info-true="true"
            :img="options.imgSource"
            :output-size="options.outputSize"
            :output-type="options.outputType"
            :fixed="options.fixed"
            :fixed-number="options.fixedNumber"
            :fill-color="options.fillColor"
          />
        </div>
        <div class="btns-box">
          <div class="list-box">
            <el-button-group>
              <el-button icon="Crop" :disabled="!options.imgSource" @click="cropStart" />
              <el-button icon="Rank" :disabled="!options.imgSource" @click="cropStop" />
              <el-button icon="RefreshLeft" :disabled="!options.imgSource" @click="cropRotateLeft" />
              <el-button icon="RefreshRight" :disabled="!options.imgSource" @click="cropRotateRight" />
              <el-button icon="Plus" :disabled="!options.imgSource" @click="cropChangeScale(1)" />
              <el-button icon="Minus" :disabled="!options.imgSource" @click="cropChangeScale(-1)" />
            </el-button-group>
            <el-select
              v-model="options.fixedSelect"
              :disabled="!options.imgSource"
              placeholder="截图比例"
              clearable
              @change="cropFixedNumber"
            >
              <el-option
                v-for="(item, index) in options.fixedItems"
                :key="index"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
          </div>
          <div class="list-box">
            <el-upload
              ref="uploadRef"
              accept="image/*"
              :disabled="datas.uploadFlag"
              :action="props.action"
              :show-file-list="false"
              :auto-upload="false"
              :http-request="handleSourceUpload"
              :before-upload="handleBefore"
              :on-change="handleChange"
              :on-error="handleError"
            >
              <el-button icon="FolderOpened">
                浏览..
              </el-button>
            </el-upload>
            <el-input v-model="options.imgUri" placeholder="请输入图片网址" clearable>
              <template #prepend>
                <el-select v-model="options.remoteType">
                  <el-option label="普通加载" :value="0" />
                  <el-option label="服务器代理" :value="1" />
                </el-select>
              </template>
              <template #append>
                <el-button icon="UploadFilled" @click="cropLoadRemote">
                  载入
                </el-button>
              </template>
            </el-input>
          </div>
        </div>
      </div>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" :disabled="datas.uploadFlag" @click="handleCropUpload">
            上传截图
          </el-button>
          <el-button type="success" :disabled="datas.uploadFlag" @click="submitSourceUpload">
            上传原图
          </el-button>
          <el-button @click="datas.showDialog = false">
            取消
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<style lang="scss">
	.image-box {
		position: relative;
		display: flex;
		justify-content: center;
		align-items: center;
		border: 1px dashed #d9d9d9;
		border-radius: 6px;
		box-sizing: border-box;
		cursor: pointer;
		&>i {
			color: #888;
			font-size: 24px;
		}
		&>img {
			margin: auto;
			max-width: 100%;
			max-height: 100%
		}
		.delete-icon {
			position: absolute;
			top: -8px;
			right: -8px;
			font-size: 20px;
			color: #f56c6c;
			background: #fff;
			border-radius: 50%;
			cursor: pointer;
			z-index: 10;
            display: none;
		}
        &:hover .delete-icon {
            display: block;
        }
		.el-progress{
			position: absolute;
			top: 0;
			left: 0;
			margin: 10px;
		}
	}
	.cropper-wrap {
		position: relative;
		margin: -20px 0;
		.canvas-box {
			width: 100%;
			height: 35vh;
			.img-box {
				display: flex;
				justify-content: center;
				align-items: center;
				width: 100%;
				height: 100%;
				box-sizing: border-box;
				border: 1px solid #E4E7ED;
				border-radius: 4px;
				&>img {
					margin: auto;
					max-width: 100%;
					max-height: 100%
				}
			}
		}

		.btns-box {
			.list-box {
				display: flex;
				justify-content: space-between;
				margin: 10px -5px 0 -5px;
				&> div {
					margin: 0 5px;
					&:first-child {
						flex-shrink: 0;
					}
					&:last-child {
						flex-grow: 1;
					}
				}
			}
		}
	}
</style>
