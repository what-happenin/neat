<script setup lang="ts">
import type { AxiosProgressEvent } from 'axios'
import type { UploadFile, UploadInstance, UploadRawFile, UploadRequestOptions } from 'element-plus'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getCurrentInstance, onMounted, reactive, ref, watchEffect } from 'vue'
import service from '@/request/http'

/** 相册图片项 */
export interface UploadAlbumItem {
  id: number
  url: string
  thumbPath: string
  originalPath: string
  remark: string
  sortId: number
  progressFlag: boolean
  progressPercent: number
  [key: string]: unknown
}

/** 上传接口返回的图片信息 */
export interface UploadAlbumResult {
  thumbPath: string[]
  filePath: string
}

/** UploadAlbum 属性 */
export interface UploadAlbumProps {
  /** 绑定的图片数组 */
  modelValue?: UploadAlbumItem[]
  /** 上传地址 */
  action?: string
  /** 上传大小 单位KB 默认5120KB */
  size?: number
  /** 最大允许上传个数，0不限制 */
  limit?: number
  /** 是否加水印 1加0不加 默认1 */
  water?: number
  /** 生成缩略图 1生成0不生成 默认1 */
  thumb?: number
  /** 生成缩略图宽度 */
  twidth?: number
  /** 生成缩略图高度 */
  theight?: number
}

/** UploadAlbum 事件 */
export interface UploadAlbumEmits {
  'update:modelValue': [val: UploadAlbumItem[]]
}

// 接收props传值
const props = withDefaults(defineProps<UploadAlbumProps>(), {
  modelValue: () => [],
  action: '/upload',
  size: 5120,
  limit: 0,
  water: 1,
  thumb: 1,
  twidth: 0,
  theight: 0,
})

// 通知父组件响应
const emit = defineEmits<UploadAlbumEmits>()

// 图片 MIME 校验正则（提到模块作用域，避免每次调用重复编译）
const imageTypeRegex = /^image\/\w+$/i

// 获取全局属性（setup 阶段组件实例与公共实例必然存在，断言仅为通过类型检查，运行期不变）
const proxy = getCurrentInstance()!.proxy!
// ref定义
const uploadRef = ref<UploadInstance>()
// 定义组件属性
const datas = reactive<{
  listData: UploadAlbumItem[]
  showImgDialog: boolean
  showImgUrl?: string
  showSizeDialog: boolean
  fullDialog: boolean
  options: { width: number, height: number, remark: string }
}>({
  listData: [],
  showImgDialog: false,
  showImgUrl: undefined,
  showSizeDialog: false,
  fullDialog: false,
  options: {
    width: 0,
    height: 0,
    remark: '',
  },
})

// 上传前检查
function handleBefore(file: UploadRawFile) {
  const isImg = imageTypeRegex.test(file.type)
  if (!isImg) {
    ElMessage.error('只能上传 JPG、PNG、GIF 格式')
    return false
  }
  const fileSize = Number.parseFloat(String(file.size / 1024)) // 字节转为KB
  if (fileSize > props.size) {
    ElMessage.error(`图片大小不能超过${props.size}KB`)
    return false
  }
  return true
}
// 选取文件后
function handleChange(_file: UploadFile) {
  // 打开设置Dialog
  datas.showSizeDialog = true
}
// 提交上传
function handleSubmit() {
  // 关闭设置Dialog
  datas.showSizeDialog = false
  uploadRef.value!.submit()
}
// 上传文件
function handleUpload(data: UploadRequestOptions) {
  const formData = new FormData()
  formData.append('file', data.file)

  // 添加到列表
  const itemObj = reactive<UploadAlbumItem>({
    id: 0,
    url: window.URL.createObjectURL(data.file),
    thumbPath: '',
    originalPath: '',
    remark: datas.options.remark,
    sortId: 99,
    progressFlag: true,
    progressPercent: 0,
  })
  datas.listData.push(itemObj)
  // 发送上传请求
  let sendUrl = `${props.action}?water=${props.water}&thumb=${props.thumb}`
  if (datas.options.width && datas.options.height) {
    sendUrl += `&twidth=${datas.options.width}&theight=${datas.options.height}`
  }
  service<unknown, UploadAlbumResult[]>({
    method: 'post',
    url: sendUrl,
    data: formData,
    headers: { 'Content-Type': 'multipart/form-data' },
    onUploadProgress: event => handleProcess(event, itemObj),
  })
    .then((res) => {
      handleSuccess(res, itemObj)
    })
    .catch(() => {
      // 从列表中排除
      datas.listData = datas.listData.filter(item => item !== itemObj)
      // 通知更新
      emit('update:modelValue', datas.listData)
    })
    .finally(() => {
      itemObj.progressFlag = false
      itemObj.progressPercent = 0
      // 清空上传控制文件列表
      uploadRef.value!.clearFiles()
    })
}
// 上传进度
function handleProcess(event: AxiosProgressEvent, item: UploadAlbumItem) {
  // 浏览器端上传进度事件始终带 total，断言仅为通过类型检查；run time 不变
  item.progressPercent = Math.abs(Number((event.loaded / event.total! * 100).toFixed(0)))
}
// 上传成功
function handleSuccess(data: UploadAlbumResult[], item: UploadAlbumItem) {
  item.url = proxy.$api.loadFile(data[0].thumbPath[0])
  item.thumbPath = data[0].thumbPath[0]
  item.originalPath = data[0].filePath
  // 通知更新
  emit('update:modelValue', datas.listData)
}
// 超出限制
function handleExceed(_files: File[], _fileList: UploadFile[]) {
  // 清空上传控制文件列表
  uploadRef.value!.clearFiles()
  ElMessage.error('错误：超出上传最大限制数量')
}
// 上传失败
function handleError(err: Error, _file: UploadFile, _fileList: UploadFile[]) {
  ElMessage.error(`错误：${err}`)
}
// 取消上传
function handCancel() {
  // 清空上传控制文件列表
  uploadRef.value!.clearFiles()
  datas.showSizeDialog = false
}
// 删除文件
function handleRemove(item: UploadAlbumItem) {
  ElMessageBox.confirm('确认要删除该图片吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    // 从列表中排除
    datas.listData = datas.listData.filter(val => val !== item)
    // 通知更新
    emit('update:modelValue', datas.listData)
  }).catch(() => {})
}
// 修改备注
function handleRemark(item: UploadAlbumItem) {
  ElMessageBox.prompt('请输入备注：', '图片描述', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    inputValue: item.remark,
    closeOnClickModal: false,
  }).then(({ value }) => {
    item.remark = value
    emit('update:modelValue', datas.listData)
  }).catch(() => {})
}
// 查看图片
function handlePreview(item: UploadAlbumItem) {
  datas.showImgUrl = proxy.$api.loadFile(item.originalPath)
  datas.showImgDialog = true
}
// 设置拖拽的数据（图片的索引）
function dragImageStart(index: number) {
  // dragstart 阶段全局 event 即当前 DragEvent，按运行期形状断言；setData 会把数值隐式转字符串
  (event as DragEvent).dataTransfer!.setData('index', String(index))
}
// 阻止默认的拖拽行为
function dragImageOver(event: DragEvent) {
  event.preventDefault()
}
// 获取拖拽的数据
function dropImage(event: DragEvent) {
  // 图片的索引（splice 会把字符串隐式转为整数，Number 结果一致）
  const oldIndex = event.dataTransfer!.getData('index')
  const newIndex = (event.target as HTMLElement).getAttribute('key')
  // 重新排序图片数组
  const movedImage = datas.listData.splice(Number(oldIndex), 1)[0]
  datas.listData.splice(Number(newIndex), 0, movedImage)
  datas.listData.forEach((item, i) => item.sortId = i)
}

// 页面挂载完成
onMounted(() => {
  // 如果页面宽度小于600则全屏Dialog
  if (window.innerWidth < 600)
    datas.fullDialog = true
})

// 监视modelValue赋值的方法
watchEffect(() => {
  if (props.modelValue.length > 0 && datas.listData.length === 0) {
    datas.listData = props.modelValue
    datas.listData.forEach((item) => {
      // 等价改写：`!url.indexOf(x) == 0` 在运行期等价于 `url.indexOf(x) !== 0`（非 http/blob 开头的相对地址才加载）
      if (item.url && item.url.indexOf('http') !== 0 && item.url.indexOf('blob:http') !== 0) {
        item.url = proxy.$api.loadFile(item.url)
      }
    })
  }
  if (props.twidth > 0 && props.theight > 0) {
    datas.options.width = props.twidth
    datas.options.height = props.theight
  }
})
/* watch(() => props.modelValue, (newVal, oldVal) => {
		if (newVal.length > 0 && datas.listData.length == 0) {
			nextTick(() => {
				newVal.forEach(item => {
					if (item.url && !item.url.indexOf('http') == 0 && !item.url.indexOf('blob:http') == 0) {
						item.url = proxy.$api.loadFile(item.url);
					}
				})
				datas.listData = newVal
			});
		}
	}) */
</script>

<template>
  <div class="album-box">
    <div
      v-for="(item, index) in datas.listData"
      :key="index"
      class="list-box"
      :draggable="true"
      @dragstart="dragImageStart(index)"
      @dragover="dragImageOver"
      @drop="dropImage"
    >
      <div class="img-box">
        <img :src="item.url">
      </div>
      <span v-if="item.remark" class="text-box">{{ item.remark }}</span>
      <div class="tools-box">
        <span class="icon" @click="handleRemove(item)">
          <el-icon><Delete /></el-icon>
        </span>
        <span class="icon" @click="handlePreview(item)">
          <el-icon><ZoomIn /></el-icon>
        </span>
        <span class="icon" @click="handleRemark(item)">
          <el-icon><Edit /></el-icon>
        </span>
      </div>
      <el-progress v-if="item.progressFlag" type="circle" :width="96" :percentage="item.progressPercent" />
    </div>
    <el-upload
      ref="uploadRef"
      class="list-bin"
      multiple
      list-type="picture-card"
      accept="image/*"
      :action="props.action"
      :http-request="handleUpload"
      :before-upload="handleBefore"
      :on-change="handleChange"
      :on-error="handleError"
      :on-exceed="handleExceed"
      :limit="props.limit"
      :file-list="datas.listData"
      :show-file-list="false"
      :auto-upload="false"
    >
      <el-icon><Plus /></el-icon>
    </el-upload>
    <!-- 图片预览 -->
    <el-dialog v-model="datas.showImgDialog" title="图片预览" :fullscreen="datas.fullDialog" append-to-body>
      <div class="preview-box">
        <img :src="datas.showImgUrl">
      </div>
    </el-dialog>
    <!-- 图片设置 -->
    <el-dialog v-model="datas.showSizeDialog" title="相册设置" width="30%" :fullscreen="datas.fullDialog" append-to-body>
      <div class="option-box">
        <h3>缩略图尺寸</h3>
        <div class="rows-box">
          <el-input v-model="datas.options.width" type="number">
            <template #prepend>
              宽
            </template>
            <template #append>
              px
            </template>
          </el-input>
        </div>
        <div class="rows-box">
          <el-input v-model="datas.options.height" type="number">
            <template #prepend>
              高
            </template>
            <template #append>
              px
            </template>
          </el-input>
        </div>
        <h3>图片描述</h3>
        <div class="rows-box">
          <el-input v-model="datas.options.remark" type="textarea" :rows="3" placeholder="请输入图片描述" />
        </div>
      </div>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" @click="handleSubmit">
            确认上传
          </el-button>
          <el-button @click="handCancel">
            取消
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<style lang="scss">
	.album-box {
		display: flex;
		flex-flow: row wrap;
		justify-content: flex-start;
		margin-right: -20px;
		margin-bottom: -20px;
		&.small {
			margin-right: -10px;
			.el-upload--picture-card {
				width: 106px;
				height: 106px;
			}
			.list-bin {
				margin: 0 10px 10px 0;
			}
			.list-box {
				margin: 0 10px 10px 0;
				width: 106px;
				height: 106px;
			}
		}
		.el-upload--picture-card {
			display: flex;
			align-items: center;
			justify-content: center;
			width: 98px;
			height: 98px;
			border-radius: 4px;
			&>i {
				font-size: 24px;
			}
		}
		.list-bin {
			margin: 0 20px 20px 0;
		}
		.list-box {
			display: block;
			position: relative;
			margin: 0 20px 20px 0;
			width: 98px;
			height: 98px;
			box-sizing: border-box;
			border-radius: 4px;
			border: 1px solid var(--el-border-color);
			cursor: move;
			overflow: hidden;
			&:hover {
				.tools-box {
					opacity: 1;
					transition: opacity .3s;
				}
			}
			.el-progress {
				position: absolute;
				top: 0;
				left: 0;
				background-color: rgba(0, 0, 0, 0.3);
				.el-progress__text {
					color: var(--el-color-primary);
				}
			}
			.img-box {
				display: flex;
				justify-content: center;
				align-items: center;
				width: 100%;
				height: 100%;
				img {
					max-width: 100%;
					max-height: 100%;
				}
			}
			.text-box {
				display: block;
				position: absolute;
				left: 0;
				bottom: 0;
				box-sizing: border-box;
				padding: 0 10px;
				width: 100%;
				color: var(--el-text-color-regular);
				font-size: 12px;
				text-shadow: 1px 1px 1px #fff;
				height: 28px;
				line-height: 28px;
				background-color: rgba(255, 255, 255, 0.4);
				white-space: nowrap;
				text-overflow: ellipsis;
				overflow: hidden;
			}
			.tools-box {
				display: flex;
				justify-content: center;
				align-items: center;
				position: absolute;
				width: 100%;
				height: 100%;
				color: #fff;
				font-size: 20px;
				left: 0;
				top: 0;
				opacity: 0;
				transition: opacity .3s;
				background-color: rgba(0, 0, 0, 0.5);
				.icon {
					display: block;
					margin: 5px;
					width: 20px;
					height: 20px;
					line-height: 20px;
					cursor: pointer;
				}
			}
		}
	}
	.preview-box {
		margin: -20px 0;
		img {
			width: 100%;
		}
	}
	.option-box {
		margin: -20px 0;
		h3 {
			margin-bottom: 15px;
			color: #1f2f3d;
			font-size: 16px;
			font-weight: 400;
		}
		.rows-box {
			margin: 15px 0;
		}
	}
</style>
