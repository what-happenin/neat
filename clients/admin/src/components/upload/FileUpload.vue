<script setup lang="ts">
import type { UploadRawFile } from 'element-plus'
import { Delete, Document, Plus, RefreshRight, UploadFilled, WarningFilled, ZoomIn } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { computed, getCurrentInstance, reactive, ref, watch } from 'vue'
import { requestUpload, validateBeforeUpload } from '@/composables/useUpload'
import service from '@/request/http'

/*
  FileUpload —— 多文件通用上传组件（替代旧 UploadAlbum / UploadAttach / UploadText）
  形态按 list-type 区分：
    - picture-card：图集卡片（点击预览灯箱 el-image-viewer）
    - text        ：附件行列表（文件名/大小/扩展名）
  能力：拖拽上传（drag）、每文件进度条、失败态重试、数量限制（limit）、类型/大小校验（useUpload）。
  modelValue 统一输出 FileAssetItem[]（path/size/name/contentType）。
*/
export interface FileAssetItem {
  /** 后端相对路径（如 /upload/20261022/xxx.png） */
  path: string
  /** 文件名 */
  name?: string
  /** 文件大小（字节） */
  size?: number
  /** MIME 类型 */
  contentType?: string
  /** 文件扩展名（不含点） */
  ext?: string
  /** 上传中局部状态：progress 0-100 / status uploading|success|fail */
  progress?: number
  status?: 'uploading' | 'success' | 'fail'
  /** 失败重试时保留的原文件引用（不入 modelValue 输出） */
  _raw?: File
}

/** FileUpload 属性 */
export interface FileUploadProps {
  /** 绑定的资产列表 */
  modelValue?: FileAssetItem[]
  /** 上传接口地址 */
  action?: string
  /** 列表形态：图集卡片 / 附件行 */
  listType?: 'picture-card' | 'text'
  /** 最大文件数，0 不限制 */
  limit?: number
  /** 允许的文件扩展名（逗号分隔，大小写不敏感） */
  accept?: string
  /** 允许的最大大小（KB），默认 5MB */
  size?: number
  /** 是否多选 */
  multiple?: boolean
  /** 是否启用拖拽上传 */
  drag?: boolean
  /** 是否禁用 */
  disabled?: boolean
}

/** FileUpload 事件 */
export interface FileUploadEmits {
  'update:modelValue': [val: FileAssetItem[]]
}

const props = withDefaults(defineProps<FileUploadProps>(), {
  modelValue: () => [],
  action: '/api/admin/system/uploads',
  listType: 'picture-card',
  limit: 0,
  accept: 'jpg,jpeg,png,gif,bmp,webp',
  size: 5120,
  multiple: true,
  drag: false,
  disabled: false,
})

const emit = defineEmits<FileUploadEmits>()

// 静态正则提到模块作用域，避免每次预览判断重复编译
const IMAGE_MIME_RE = /^image\//i
const IMAGE_EXT_RE = /\.(jpe?g|png|gif|bmp|webp)$/i

// 经运行时全局属性拿到 $api.loadFile（与旧组件一致）
const proxy = getCurrentInstance()!.proxy as unknown as { $api: { loadFile: (path: string) => string } }

/** 内部条目：初始从 modelValue 映射，随后维护上传中状态 */
const items = reactive<FileAssetItem[]>([])
watch(() => props.modelValue, (val) => {
  const existing = items.filter(i => i.status === 'uploading').length === 0
  if (existing && val && val.length !== items.length) {
    items.splice(0, items.length, ...val.map(i => ({ ...i, status: 'success' as const })))
  }
}, { immediate: true })

/** 是否还有空位（limit 限制） */
const hasSlot = computed(() => props.limit <= 0 || items.length < props.limit)

/** 预览灯箱状态（picture-card 模式） */
const viewerVisible = ref(false)
const viewerStartIndex = ref(0)
const viewableList = computed(() => items.filter(i => i.path).map(i => proxy.$api.loadFile(i.path)))

/** 选择前校验：扩展名 + 大小，统一走 useUpload */
function handleBefore(file: UploadRawFile) {
  return validateBeforeUpload(file, { exts: props.accept, sizeLimitKB: props.size })
}

/** 多次选择超限拦截 */
function handleExceed(files: File[]) {
  ElMessage.error(`超出上传最大数量限制（${props.limit}），本次已忽略 ${files.length} 个文件`)
}

/** 上传单个文件（初次上传与失败重试共用） */
async function uploadOne(file: File) {
  // 空位检查（重试不占新坑）
  const isRetry = items.some(i => i._raw === file)
  if (!isRetry && !hasSlot.value) {
    ElMessage.warning('已达数量上限，无法继续上传')
    return
  }

  const item: FileAssetItem = reactive({
    path: '',
    name: file.name,
    size: file.size,
    contentType: file.type || undefined,
    ext: file.name.split('.').pop()?.toLowerCase(),
    progress: 0,
    status: 'uploading',
    _raw: file,
  })
  items.push(item)

  try {
    const res = await requestUpload<Array<{ filePath: string }>>({
      file,
      url: props.action,
      onProgress: (percent) => {
        item.progress = percent
      },
    })
    const filePath = res?.[0]?.filePath
    if (!filePath)
      throw new Error('上传响应缺少 filePath')
    item.path = filePath
    item.status = 'success'
    item._raw = undefined
    emitChange()
  }
  catch {
    item.status = 'fail' // 保留 _raw 供重试
    emitChange()
  }
}

/** 选择文件入口：批量过滤后逐个上传 */
async function handlePick(files: File[] | FileList) {
  const list = Array.from(files)
  for (const raw of list) {
    const file = raw as UploadRawFile
    if (!handleBefore(file))
      continue
    // 选择前同步触发超限判断（数量+已选）
    if (props.limit > 0 && items.filter(i => i.status !== 'fail').length >= props.limit)
      continue
    await uploadOne(file)
  }
}

/** el-upload on-change 转接：取 raw 交给 handlePick（去掉模板内联箭头，便于类型与单测） */
function handleChange(uploadFile: { raw?: File }) {
  if (uploadFile.raw)
    handlePick([uploadFile.raw])
}

/** 移除条目（已上传成功的清理后端文件失败不阻断，错误由拦截器提示） */
function handleRemove(item: FileAssetItem) {
  if (item.path) {
    // 后端文件删除走统一 service 拦截器；静默忽略失败（看似已删，接口错误由拦截器提示）
    void service({ method: 'delete', url: `${props.action}?fileUri=${encodeURIComponent(item.path)}` }).catch(() => null)
  }
  items.splice(items.indexOf(item), 1)
  emitChange()
}

/** 失败重试 */
function handleRetry(item: FileAssetItem) {
  if (item._raw) {
    uploadOne(item._raw)
  }
}

/** 输出：仅保留成功且有 path 的条目（剔除上传中/失败，失败附件不落库） */
function emitChange() {
  const out = items
    .filter(i => i.status === 'success' && i.path)
    .map(i => ({
      path: i.path,
      name: i.name,
      size: i.size,
      contentType: i.contentType,
      ext: i.ext,
    }) as FileAssetItem)
  emit('update:modelValue', out)
}

/** picture-card 点击预览灯箱；text 模式打开资源（图片进灯箱，其它新窗口） */
function openPreview(index: number) {
  const item = items[index]
  if (!item?.path)
    return
  const url = proxy.$api.loadFile(item.path)
  const isImage = IMAGE_MIME_RE.test(item.contentType ?? '') || IMAGE_EXT_RE.test(item.path)
  if (props.listType === 'picture-card' || isImage) {
    viewerStartIndex.value = index
    viewerVisible.value = true
  }
  else {
    window.open(url, '_blank')
  }
}

/** 文件大小格式化 */
function formatSize(bytes?: number): string {
  if (bytes == null)
    return ''
  if (bytes < 1024)
    return `${bytes}B`
  if (bytes < 1024 * 1024)
    return `${(bytes / 1024).toFixed(0)}KB`
  if (bytes < 1024 * 1024 * 1024)
    return `${(bytes / 1024 / 1024).toFixed(2)}MB`
  return `${(bytes / 1024 / 1024 / 1024).toFixed(2)}GB`
}
</script>

<template>
  <div class="file-upload" :class="`is-${listType}`">
    <!-- picture-card：卡片网格 -->
    <template v-if="listType === 'picture-card'">
      <div class="card-grid">
        <div v-for="(item, index) in items" :key="index" class="card-item">
          <div class="card-body">
            <img v-if="item.path && item.status !== 'fail'" :src="proxy.$api.loadFile(item.path)" alt="">
            <el-progress v-if="item.status === 'uploading'" type="circle" :percentage="item.progress ?? 0" :width="64" />
            <el-icon v-else-if="item.status === 'fail'" class="fail-icon">
              <WarningFilled />
            </el-icon>
          </div>
          <!-- 操作遮罩：成功可预览/删除；失败显示重试/删除 -->
          <div v-if="item.status !== 'uploading'" class="card-mask">
            <el-icon v-if="item.status === 'success'" title="预览" @click="openPreview(index)">
              <ZoomIn />
            </el-icon>
            <el-icon v-else title="重试" @click="handleRetry(item)">
              <RefreshRight />
            </el-icon>
            <el-icon title="删除" @click="handleRemove(item)">
              <Delete />
            </el-icon>
          </div>
        </div>

        <!-- 上传入口 -->
        <el-upload
          v-if="hasSlot && !disabled"
          :action="action"
          :accept="`${accept.replace(/,/g, ',')}`"
          :show-file-list="false"
          :multiple="multiple"
          :drag="drag"
          :before-upload="handleBefore"
          :on-exceed="handleExceed"
          :http-request="() => Promise.resolve()"
          class="card-add"
          @change="handleChange"
        >
          <div v-if="drag" class="drag-area">
            <el-icon :size="28">
              <UploadFilled />
            </el-icon>
            <span>拖拽文件到此处，或<em>点击选择</em></span>
          </div>
          <div v-else class="add-icon">
            <el-icon><Plus /></el-icon>
          </div>
        </el-upload>
      </div>
    </template>

    <!-- text：附件行列表 -->
    <template v-else>
      <div v-if="items.length" class="text-list">
        <div v-for="(item, index) in items" :key="index" class="text-item">
          <div class="text-icon">
            <span v-if="item.ext">{{ item.ext.toUpperCase() }}</span>
            <el-icon v-else>
              <Document />
            </el-icon>
          </div>
          <div class="text-info">
            <div class="text-name">
              {{ item.name || item.path }}
            </div>
            <div class="text-meta">
              <span v-if="item.size">大小 {{ formatSize(item.size) }}</span>
              <el-progress
                v-if="item.status === 'uploading'"
                class="text-progress"
                :percentage="item.progress ?? 0"
                :stroke-width="4"
                :show-text="false"
              />
              <el-tag v-else-if="item.status === 'fail'" type="danger" size="small">
                上传失败
              </el-tag>
            </div>
          </div>
          <div class="text-actions">
            <el-icon v-if="item.status === 'fail'" title="重试" class="action-icon" @click="handleRetry(item)">
              <RefreshRight />
            </el-icon>
            <el-icon v-else-if="item.path" title="打开" class="action-icon" @click="openPreview(index)">
              <ZoomIn />
            </el-icon>
            <el-icon title="删除" class="action-icon danger" @click="handleRemove(item)">
              <Delete />
            </el-icon>
          </div>
        </div>
      </div>

      <!-- 上传入口 -->
      <el-upload
        v-if="hasSlot && !disabled"
        :action="action"
        :accept="accept"
        :show-file-list="false"
        :multiple="multiple"
        :drag="drag"
        :before-upload="handleBefore"
        :on-exceed="handleExceed"
        :http-request="() => Promise.resolve()"
        @change="handleChange"
      >
        <el-button v-if="!drag" type="primary">
          选择文件
        </el-button>
        <div v-else class="drag-area text">
          <el-icon><UploadFilled /></el-icon>
          <span>拖拽文件到此处，或<em>点击选择</em></span>
        </div>
      </el-upload>
    </template>

    <!-- 预览灯箱（picture-card 图片；text 附件打开 URL） -->
    <el-image-viewer
      v-if="viewerVisible && viewableList.length"
      :url-list="viewableList"
      :initial-index="viewerStartIndex"
      teleported
      @close="viewerVisible = false"
    />
  </div>
</template>

<style lang="scss" scoped>
// 样式独立维护于 file-upload.scss（控制 SFC 总行数以符合架构护栏 R2：组件 ≤ 400 行）
@use './file-upload.scss';
</style>
