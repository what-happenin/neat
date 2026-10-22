<script setup lang="ts">
import type { UploadRawFile } from 'element-plus'
import { CircleCloseFilled } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { computed, getCurrentInstance, ref } from 'vue'
import { requestUpload, validateBeforeUpload } from '@/composables/useUpload'
import service from '@/request/http'

/*
  ImageUpload —— 单图直传组件（替代旧 UploadImage，去掉裁剪/远程 URL/双按钮语义）
  点击选择图片 → 预览 → 上传（进度圈）→ hover 删除（调用后端删文件接口）。
  校验与请求统一复用 useUpload，不在此处手写 service.post。
*/
export interface ImageUploadResult {
  filePath: string
}

/** ImageUpload 属性 */
export interface ImageUploadProps {
  /** 绑定值（后端相对路径，如 /upload/20261022/xxx.png） */
  modelValue?: string | null
  /** 上传接口地址 */
  action?: string
  /** 允许的最大大小（KB），默认 5MB */
  size?: number
  /** 预览框边长（px），默认 98 */
  boxwh?: number
  /** 是否禁用上传/删除 */
  disabled?: boolean
  /** 是否显示 hover 删除按钮（默认显示；页面自带"移除"按钮时置 false 避免重复调删除接口） */
  deletable?: boolean
}

/** ImageUpload 事件 */
export interface ImageUploadEmits {
  'update:modelValue': [val: string]
  /** 上传中的状态（供父组件禁用保存等联动） */
  'uploading': [val: boolean]
}

const props = withDefaults(defineProps<ImageUploadProps>(), {
  modelValue: null,
  action: '/api/admin/system/uploads',
  size: 5120,
  boxwh: 98,
  disabled: false,
  deletable: true,
})

const emit = defineEmits<ImageUploadEmits>()

// 静态正则提到模块作用域，避免每次校验重复编译
const IMAGE_TYPE_RE = /^image\/\w+$/i

// 经运行时全局属性拿到 $api.loadFile（与旧组件一致），setup 阶段代理必然存在
const proxy = getCurrentInstance()!.proxy as unknown as { $api: { loadFile: (path: string) => string } }

const previewUrl = computed(() => (props.modelValue ? proxy.$api.loadFile(props.modelValue) : ''))
const uploadingFlag = ref(false)
const uploadPercent = ref(0)

/** 选择前校验：仅图片 + 大小，统一走 useUpload */
function handleBefore(file: UploadRawFile) {
  const isImage = IMAGE_TYPE_RE.test(file.type)
  if (!isImage) {
    ElMessage.error('只能上传图片文件')
    return false
  }
  return validateBeforeUpload(file, { exts: 'jpg,jpeg,png,gif,bmp,webp', sizeLimitKB: props.size })
}

/** 自定义上传：复用 useUpload.requestUpload，带进度与状态联动 */
async function handleUpload(file: UploadRawFile) {
  uploadingFlag.value = true
  uploadPercent.value = 0
  emit('uploading', true)
  try {
    const res = await requestUpload<ImageUploadResult[]>({
      file,
      url: props.action,
      onProgress: (percent) => {
        uploadPercent.value = percent
      },
    })
    const filePath = res?.[0]?.filePath
    if (!filePath)
      throw new Error('上传响应缺少 filePath')
    emit('update:modelValue', filePath)
    ElMessage.success('上传成功')
  }
  catch (error) {
    ElMessage.error((error as Error)?.message || '上传失败，请重试')
    throw error // 交给 el-upload on-error 继续处理（不吞）
  }
  finally {
    uploadingFlag.value = false
    uploadPercent.value = 0
    emit('uploading', false)
  }
}

/** 删除：调用后端删文件接口，成功后清空绑定值 */
async function handleDelete() {
  if (!props.modelValue)
    return
  try {
    await service({ method: 'delete', url: `${props.action}?fileUri=${encodeURIComponent(props.modelValue)}` })
  }
  catch {
    // 删除接口失败不阻断本地清空（错误提示由 http 拦截器统一处理）
  }
  emit('update:modelValue', '')
  ElMessage.success('已删除')
}
</script>

<template>
  <div class="image-upload">
    <el-upload
      :action="action"
      accept="image/*"
      :show-file-list="false"
      :disabled="disabled || uploadingFlag"
      :before-upload="handleBefore"
      :http-request="async (opt: { file: File }) => handleUpload(opt.file as UploadRawFile)"
    >
      <div class="image-box" :style="`width:${boxwh}px;height:${boxwh}px;`">
        <img v-if="previewUrl" :src="previewUrl" alt="预览图">
        <el-progress v-if="uploadingFlag" type="circle" :percentage="uploadPercent" :width="boxwh - 22" />
        <el-icon v-else-if="!previewUrl" class="plus-icon">
          <Plus />
        </el-icon>
      </div>
    </el-upload>
    <el-icon
      v-if="previewUrl && !uploadingFlag && !disabled && deletable"
      class="delete-icon"
      @click.stop="handleDelete"
    >
      <CircleCloseFilled />
    </el-icon>
  </div>
</template>

<style lang="scss" scoped>
.image-upload {
  position: relative;
  display: inline-block;

  .image-box {
    position: relative;
    display: flex;
    justify-content: center;
    align-items: center;
    border: 1px dashed #d9d9d9;
    border-radius: 6px;
    box-sizing: border-box;
    cursor: pointer;
    overflow: hidden;

    &:hover {
      border-color: var(--el-color-primary);
    }

    img {
      max-width: 100%;
      max-height: 100%;
      object-fit: cover;
    }

    .plus-icon {
      color: #888;
      font-size: 24px;
    }

    .el-progress {
      position: absolute;
      inset: 0;
      margin: auto;
      width: calc(100% - 12px);
      height: calc(100% - 12px);
    }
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

    &:hover {
      display: block;
    }
  }

  &:hover .delete-icon {
    display: block;
  }
}
</style>
