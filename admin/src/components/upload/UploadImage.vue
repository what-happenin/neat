<script setup>
import { CircleCloseFilled } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getCurrentInstance, onMounted, reactive, ref, watchEffect } from 'vue'
import { VueCropper } from 'vue-cropper'
import 'vue-cropper/dist/index.css'

// 接收props传值
const props = defineProps({
  modelValue: {
    type: String,
    default: null,
  },
  action: {
    type: String,
    default: '/upload',
  },
  size: {
    type: Number,
    default: 5120,
  },
  title: {
    type: String,
    default: '上传图片',
  },
  boxwh: {
    type: Number,
    default: 98,
  },
})
// 通知父组件响应
const emit = defineEmits(['update:modelValue'])
// 获取全局属性
const { proxy } = getCurrentInstance()
// ref定义
const cropperRef = ref(null)
const uploadRef = ref(null)
// 定义组件属性
const datas = reactive({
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
      proxy.$api.request({
        url: `${props.action}?fileUri=${props.modelValue}`,
        method: 'delete',
        success: () => {
          ElMessage.success('删除成功')
        },
      })
    }
    datas.imgSrc = ''
    emit('update:modelValue', '')
  }
}

// 定义裁剪属性
const options = reactive({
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
function handleBefore(file) {
  const isImage = /^image\/\w+$/i.test(file.type)
  if (!isImage) {
    ElMessage.error('错误：只能上传图片文件')
    return false
  }
  const fileSize = Number.parseFloat(file.size / 1024) // 字节转为KB
  if (fileSize > props.size) {
    ElMessage.error(`错误：图片大小不能超过${props.size}KB`)
    return false
  }
  return true
}
// 选取文件后
function handleChange(file) {
  options.imgSource = window.URL.createObjectURL(file.raw)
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
  cropperRef.value.getCropBlob((data) => {
    const formData = new FormData()
    formData.append('file', data)
    proxy.$api.request({
      method: 'file',
      url: `${props.action}`,
      data: formData,
      progress(event) {
        handleProcess(event)
      },
      beforeSend() {
        datas.uploadFlag = true
        datas.uploadPercent = 0
      },
      success(res) {
        options.imgSource = '' // 请空文件
        handleSuccess(res.data)
      },
      complete() {
        datas.uploadFlag = false
        datas.uploadPercent = 0
        // 清空上传控制文件列表
        uploadRef.value.clearFiles()
      },
    })
  })
}
// 上传原图
function handleSourceUpload(data) {
  const formData = new FormData()
  formData.append('file', data.file)
  proxy.$api.request({
    method: 'file',
    url: `${props.action}`,
    data: formData,
    progress(event) {
      handleProcess(event)
    },
    beforeSend() {
      datas.uploadFlag = true
      datas.uploadPercent = 0
    },
    success(res) {
      options.imgSource = '' // 请空文件
      handleSuccess(res.data)
    },
    complete() {
      datas.uploadFlag = false
      datas.uploadPercent = 0
      // 清空上传控制文件列表
      uploadRef.value.clearFiles()
    },
  })
}
// 上传成功
function handleSuccess(data) {
  // 拼接得到图片url
  const imageUrl = data[0].filePath
  datas.imgSrc = proxy.$api.loadFile(imageUrl)
  // 触发事件，父组件会修改绑定的value值
  emit('update:modelValue', imageUrl)
}
// 上传进度
function handleProcess(event) {
  datas.uploadPercent = Math.abs((event.loaded / event.total * 100).toFixed(0))
}
// 上传出错时
function handleError(err) {
  ElMessage.error(`错误：${err}`)
}
// 启用裁剪功能
function cropStart() {
  if (!options.imgSource)
    return
  cropperRef.value.startCrop()
}
// 取消裁剪
function cropStop() {
  if (!options.imgSource)
    return
  cropperRef.value.stopCrop()
}
// 图片左旋转
function cropRotateLeft() {
  if (!options.imgSource)
    return
  cropperRef.value.rotateLeft()
}
// 图片右旋转
function cropRotateRight() {
  if (!options.imgSource)
    return
  cropperRef.value.rotateRight()
}
// 图片缩放
function cropChangeScale(num) {
  if (!options.imgSource)
    return
  cropperRef.value.changeScale(num)
}
// 图片比例
function cropFixedNumber() {
  // 清除截图
  cropperRef.value.clearCrop()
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
    proxy.$api.request({
      url: `/upload/remote?uri=${encodeURIComponent(uriSource)}`,
      success(res) {
        options.imgSource = res.data
      },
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
  uploadRef.value.submit()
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
