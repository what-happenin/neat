<script setup lang="ts">
import type { AxiosProgressEvent } from 'axios'
import type { UploadFile, UploadInstance, UploadRawFile, UploadRequestOptions } from 'element-plus'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getCurrentInstance, onMounted, reactive, ref, watchEffect } from 'vue'
import service from '@/request/http'

/** 附件项 */
export interface UploadAttachItem {
  id: number
  url: string
  fileName: string
  point: number
  sortId: number
  downCount: number
  progressFlag: boolean
  progressPercent: number
  filePath?: string
  fileSize?: number
  fileExt?: string
  assetId?: number | string
  sha256?: string
  contentType?: string
  storageProvider?: string
  [key: string]: unknown
}

/** 上传接口返回的资产信息 */
export interface UploadAttachAsset {
  filePath: string
  fileName: string
  fileSize: number
  fileExt: string
  assetId: number | string
  sha256: string
  contentType: string
  storageProvider: string
}

/** UploadAttach 属性 */
export interface UploadAttachProps {
  /** 绑定的附件数组 */
  modelValue?: UploadAttachItem[]
  /** 上传地址 */
  action?: string
  /** 显示文本 */
  placeholder?: string
  /** 最大允许上传个数 */
  limit?: number
  /** 上传大小 单位KB 默认5MB */
  size?: number
  /** 允许上传的类型（逗号分隔） */
  exts?: string
  /** 是否显示积分设置弹框 默认true */
  showPointDialog?: boolean
  /** 默认积分值 默认0 */
  defaultPoint?: number
}

/** UploadAttach 事件 */
export interface UploadAttachEmits {
  'update:modelValue': [val: UploadAttachItem[]]
}

// 接收props传值
const props = withDefaults(defineProps<UploadAttachProps>(), {
  modelValue: () => [],
  action: '/upload',
  placeholder: '点击上传',
  limit: 0,
  size: 5120,
  exts: 'rar,zip,7z,doc,docx,xls,xlsx,jpg,jpeg,png,gif,webp,bmp',
  showPointDialog: true,
  defaultPoint: 0,
})
// 通知父组件响应
const emit = defineEmits<UploadAttachEmits>()
// 获取全局属性（setup 阶段组件实例与公共实例必然存在，断言仅为通过类型检查，运行期不变）
const proxy = getCurrentInstance()!.proxy!
// ref定义
const uploadRef = ref<UploadInstance>()
// 定义组件属性
const datas = reactive<{
  showUploadDialog: boolean
  showUpdateDialog: boolean
  fullDialog: boolean
  listData: UploadAttachItem[]
  options: { index: number, fileName: string, point: number, downCount: number, allPoint: number }
}>({
  showUploadDialog: false,
  showUpdateDialog: false,
  fullDialog: false,
  listData: [],
  options: {
    index: -1,
    fileName: '',
    point: 0,
    downCount: 0,
    allPoint: 0,
  },
})

// 上传前检查
function handleBefore(file: UploadRawFile) {
  let isUploadExt = false
  const fileName = file.name
  let ext = '' // 扩展名
  // 获取最后一个.的位置
  const extIndex = fileName.lastIndexOf('.')
  if (extIndex === -1) {
    ElMessage.error('错误：不支持的上传类型')
    return false
  }
  ext = fileName.substring(extIndex + 1, fileName.length).toLowerCase()
  const extArr = props.exts.toLowerCase().split(',') // 允许的扩展名数组
  // 判断是否包含该扩展名
  extArr.forEach((item) => {
    if (item === ext) {
      isUploadExt = true
    }
  })
  if (!isUploadExt) {
    ElMessage.error('错误：不支持的上传类型')
    return false
  }
  const fileSize = Number.parseFloat(String(file.size / 1024))// 转换成KB
  if (fileSize > props.size) {
    ElMessage.error(`错误：文件大小不能超过${props.size}KB`)
    return false
  }
  return true
}
// 选取文件后
function handleChange(file: UploadFile) {
  // 如果不显示积分弹框，则使用默认积分值并直接上传
  if (!props.showPointDialog) {
    datas.options.allPoint = props.defaultPoint
    uploadRef.value!.submit()
  }
  else {
    // 打开设置Dialog
    datas.showUploadDialog = true
  }
}
// 提交上传
function handleSubmit() {
  // 关闭设置Dialog
  datas.showUploadDialog = false
  uploadRef.value!.submit()
}
// 上传文件
function handleUpload(data: UploadRequestOptions) {
  const formData = new FormData()
  formData.append('file', data.file)

  // 添加到列表
  const itemObj = reactive<UploadAttachItem>({
    id: 0,
    url: window.URL.createObjectURL(data.file),
    fileName: data.file.name,
    point: datas.options.allPoint,
    sortId: 99,
    downCount: 0,
    progressFlag: true,
    progressPercent: 0,
  })
  datas.listData.push(itemObj)
  // 开始上传文件
  service<unknown, UploadAttachAsset | UploadAttachAsset[]>({
    method: 'post',
    url: `${props.action}`,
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
function handleProcess(event: AxiosProgressEvent, item: UploadAttachItem) {
  // 浏览器端上传进度事件始终带 total，断言仅为通过类型检查；run time 不变
  item.progressPercent = Math.abs(Number((event.loaded / event.total! * 100).toFixed(0)))
}
// 上传成功（后端已返回 FileAsset 资产信息，直接写入 assetId 等字段）
function handleSuccess(data: UploadAttachAsset | UploadAttachAsset[], item: UploadAttachItem) {
  const d = Array.isArray(data) ? data[0] : data
  item.url = proxy.$api.loadFile(d.filePath)
  item.fileName = d.fileName
  item.filePath = d.filePath
  item.fileSize = d.fileSize
  item.fileExt = d.fileExt
  // 新增：资产与元信息（供后续直接使用）
  item.assetId = d.assetId
  item.sha256 = d.sha256
  item.contentType = d.contentType
  item.storageProvider = d.storageProvider
  // 通知更新
  emit('update:modelValue', datas.listData)
}
// 超出文件限制
function handleExceed(files: File[], fileList: UploadFile[]) {
  // 清空上传控制文件列表
  uploadRef.value!.clearFiles()
  ElMessage.error('错误提示：超出上传最大限制数量')
}
// 上传失败
function handleError(err: Error, file: UploadFile, fileList: UploadFile[]) {
  ElMessage.error(`错误提示：上传失败，${err.message}`)
}
// 取消上传
function handCancel() {
  // 清空上传控制文件列表
  uploadRef.value!.clearFiles()
  datas.showUploadDialog = false
}
// 修改附件信息
function handleUpdate(item: UploadAttachItem, i: number) {
  // 赋值临时变量
  datas.options.index = i
  datas.options.fileName = item.fileName
  datas.options.point = item.point
  datas.options.downCount = item.downCount
  // 打开设置Dialog
  datas.showUpdateDialog = true
}
// 确认修改附件信息
function handleUpdateConfirm() {
  // 查找要修改的对象
  if (datas.options.index === -1)
    return
  const itemObj = datas.listData[datas.options.index]
  // 赋值要修改的项
  itemObj.fileName = datas.options.fileName
  itemObj.point = datas.options.point
  itemObj.downCount = datas.options.downCount
  // 通知父组件更新
  emit('update:modelValue', datas.listData)
  // 清空临时变量
  datas.options.index = -1
  // 关闭设置Dialog
  datas.showUpdateDialog = false
}
// 取消修改附件信息
function handleUpdateCancel() {
  // 清空临时变量
  datas.options.index = -1
  // 关闭设置Dialog
  datas.showUpdateDialog = false
}
// 下载文件
function handleDownload(item: UploadAttachItem) {
  window.location.href = item.url
}
// 删除文件
function handleRemove(item: UploadAttachItem) {
  ElMessageBox.confirm('确认要删除文件吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    // 从列表中排除
    datas.listData = datas.listData.filter(val => val !== item)
    // 通知父组件
    emit('update:modelValue', datas.listData)
  }).catch(() => {})
}
// 转换大小
function handleFileSize(val: number): string | undefined {
  if (val < 1024.00)
    return `${val}B`
  else if (val >= 1024.00 && val < 1048576)
    return `${Number.parseInt(String(val / 1024.00))}KB`
  else if (val >= 1048576 && val < 1073741824)
    return `${(val / 1024.00 / 1024.00).toFixed(2)}MB`
  else if (val >= 1073741824)
    return `${(val / 1024.00 / 1024.00 / 1024.00).toFixed(2)}GB`
}
// 设置拖拽的数据（索引）
function dragFileStart(index: number) {
  // dragstart 阶段全局 event 即当前 DragEvent，按运行期形状断言；setData 会把数值隐式转字符串
  (event as DragEvent).dataTransfer!.setData('index', String(index))
}
// 阻止默认的拖拽行为
function dragFileOver(event: DragEvent) {
  event.preventDefault()
}
// 获取拖拽的数据
function dropFile(event: DragEvent) {
  // 文件的索引（splice 会把字符串隐式转为整数，Number 结果一致）
  const oldIndex = event.dataTransfer!.getData('index')
  const newIndex = (event.target as HTMLElement).getAttribute('key')
  // 重新排序数组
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
  if (props.modelValue.length > 0 && datas.listData.length == 0) {
    datas.listData = props.modelValue
    datas.listData.forEach((item) => {
      // 等价改写：`!url.indexOf(x) == 0` 在运行期等价于 `url.indexOf(x) !== 0`（非 http/blob 开头的相对地址才加载）
      if (item.url && item.url.indexOf('http') !== 0 && item.url.indexOf('blob:http') !== 0) {
        item.url = proxy.$api.loadFile(item.url)
      }
    })
  }
})
/* watch(() => props.modelValue, (newVal, oldVal) => {
		if (newVal.length > 0 && datas.listData.length == 0) {
			nextTick(() => {
				newVal.forEach(item => {
					if (item.url && !item.url.indexOf('http') == 0 && !item.url.indexOf('blob:http') == 0) {
						item.url = proxy.$api.loadFile(item.url)
					}
				})
				datas.listData = newVal
			})
		}
	}) */
</script>

<template>
  <div class="attach-box">
    <el-upload
      ref="uploadRef"
      class="list-btn"
      multiple
      list-type="picture"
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
      <el-button type="primary">
        {{ placeholder }}
      </el-button>
      <template #tip>
        <div v-if="props.limit > 0" class="el-upload__tip">
          只能上传 {{ props.exts }} 文件，且不超过 {{ props.size }}KB，最多可添加 {{ props.limit }} 个文件。
        </div>
        <div v-else class="el-upload__tip">
          只能上传 {{ props.exts }} 文件，且不超过 {{ props.size }}KB。
        </div>
      </template>
    </el-upload>
    <div class="list-wrap">
      <div
        v-for="(item, index) in datas.listData"
        :key="index"
        class="list-box"
        :draggable="true"
        @dragstart="dragFileStart(index)"
        @dragover="dragFileOver"
        @drop="dropFile"
      >
        <div class="img-box">
          <span v-if="item.fileExt">{{ item.fileExt.toUpperCase() }}</span>
          <el-icon v-else>
            <Loading />
          </el-icon>
        </div>
        <div class="info-box">
          <h3>{{ item.fileName }}</h3>
          <dl>
            <dt>
              <span v-if="item.fileSize">大小 {{ handleFileSize(item.fileSize) }}</span>
              <span>积分 {{ item.point }} 分</span>
              <span>下载 {{ item.downCount }} 次</span>
            </dt>
            <dd>
              <span @click="handleDownload(item)"><el-icon><Download /></el-icon></span>
              <span @click="handleUpdate(item, index)"><el-icon><Edit /></el-icon></span>
            </dd>
          </dl>
        </div>
        <div class="close" @click="handleRemove(item)">
          <el-icon><Close /></el-icon>
        </div>
        <el-progress v-if="item.progressFlag" :show-text="false" :percentage="item.progressPercent" />
      </div>
    </div>
    <!-- 附件设置 -->
    <el-dialog v-model="datas.showUploadDialog" title="积分设置" width="30%" :fullscreen="datas.fullDialog" append-to-body>
      <div class="option-box">
        <div class="rows-box">
          <el-input v-model="datas.options.allPoint" type="number">
            <template #prepend>
              扣减
            </template>
            <template #append>
              分
            </template>
          </el-input>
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
    <!-- 附件设置 -->
    <el-dialog v-model="datas.showUpdateDialog" title="附件设置" width="30%" :fullscreen="datas.fullDialog" append-to-body>
      <div class="option-box">
        <h3>文件设置</h3>
        <div class="rows-box">
          <el-input v-model="datas.options.fileName" placeholder="请输入文件名">
            <template #prepend>
              名称
            </template>
          </el-input>
        </div>
        <div class="rows-box">
          <el-input v-model="datas.options.downCount" type="number">
            <template #prepend>
              下载
            </template>
            <template #append>
              次
            </template>
          </el-input>
        </div>
        <h3>积分设置</h3>
        <div class="rows-box">
          <el-input v-model="datas.options.point" type="number">
            <template #prepend>
              扣减
            </template>
            <template #append>
              分
            </template>
          </el-input>
        </div>
      </div>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" @click="handleUpdateConfirm">
            确认
          </el-button>
          <el-button @click="handleUpdateCancel">
            取消
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<style lang="scss">
	.attach-box {
		.list-wrap {
			display: flex;
			flex-flow: row wrap;
			justify-content: space-between;
			margin-right: -20px;
			.list-box {
				display: block;
				position: relative;
				margin: 20px 20px 0 0;
				width: 230px;
				flex-grow: 1;
				box-sizing: border-box;
				border-radius: 4px;
				border: 1px solid var(--el-border-color);
				cursor: move;
				overflow: hidden;
				.img-box {
					display: block;
					float: left;
					margin: 5px 10px 5px 5px;
					color: #fff;
					font-size: 24px;
					width: 60px;
					height: 60px;
					line-height: 60px;
					text-align: center;
					background: #67C23A;
				}
				.info-box {
					margin: 5px;
					h3 {
						margin-bottom: 10px;
						color: var(--el-text-color-regular);
						font-size: 14px;
						font-weight: 600;
						line-height: 1.5em;
						white-space: nowrap;
						text-overflow: ellipsis;
						overflow: hidden;
					}
					dl {
						display: flex;
						justify-content: space-between;
						margin-bottom: 5px;
						dt {
							color: #C0C4CC;
							font-size: 12px;
							line-height: 1em;
							white-space: nowrap;
							text-overflow: ellipsis;
							overflow: hidden;
							span {
								margin-right: 5px;
							}
						}
						dd {
							display: flex;
							justify-content: space-between;
							color: #67C23A;
							font-size: 20px;
							height: 20px;
							line-height: 20px;
							span {
								margin: 0 5px;
								cursor: pointer;
								&:hover {
									color: var(--el-color-primary);
								}
							}
						}
					}
				}
				.close {
					display: block;
					position: absolute;
					top: -20px;
					right: -20px;
					width: 40px;
					height: 40px;
					border-radius: 40px;
					color: #fff;
					font-size: 16px;
					background: var(--el-color-primary);
					cursor: pointer;
					overflow: hidden;
					&:hover {
						background: #E6A23C;
					}
					i {
						position: absolute;
						display: block;
						bottom: 4px;
						left: 3px;
					}
				}
			}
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
