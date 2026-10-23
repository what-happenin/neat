<script setup lang="ts">
import type { FileAssetItem } from '@/components/upload/FileUpload.vue'
import { ElMessage } from 'element-plus'
import { ref } from 'vue'
import FileUpload from '@/components/upload/FileUpload.vue'

/**
 * DialogUpload —— 「按钮 → 弹窗内拖拽/选择」上传形态（薄封装，组合复用 FileUpload）
 *
 * 定位：文件类附件（text + drag）的弹窗化交互。打开时从 v-model 拷贝快照到弹窗内
 * 独立编辑（临时列表），确定后一次性回显（emit update:modelValue），取消丢弃不污染外部值。
 * 不侵入 FileUpload 内部逻辑，仅做组合编排；图片图集仍用 picture-card 直出，不走弹窗。
 */
export interface DialogUploadProps {
  /** 回显的资产列表（与 FileUpload modelValue 同型） */
  modelValue?: FileAssetItem[]
  /** 上传接口地址 */
  action?: string
  /** 最大文件数，0 不限制 */
  limit?: number
  /** 允许的文件扩展名（逗号分隔，默认通用文件类型） */
  accept?: string
  /** 允许的最大大小（KB），默认 5MB */
  size?: number
  /** 是否多选 */
  multiple?: boolean
  /** 弹窗标题 */
  dialogTitle?: string
  /** 触发按钮文案 */
  buttonText?: string
}

const props = withDefaults(defineProps<DialogUploadProps>(), {
  modelValue: () => [],
  action: '/api/admin/system/uploads',
  limit: 0,
  accept: 'zip,rar,doc,pdf,jpg,png,mp4,mp3',
  size: 5120,
  multiple: true,
  dialogTitle: '上传附件',
  buttonText: '选择文件',
})

const emit = defineEmits<{
  'update:modelValue': [val: FileAssetItem[]]
}>()

const visible = ref(false)
// 弹窗内暂存列表：打开时快照拷贝，确定后回显，取消丢弃
const tempList = ref<FileAssetItem[]>([])

function open() {
  tempList.value = props.modelValue.map(item => ({ ...item }))
  visible.value = true
}

function confirm() {
  emit('update:modelValue', tempList.value.map(item => ({ ...item })))
  ElMessage.success(`已保存 ${tempList.value.length} 个文件`)
  visible.value = false
}
</script>

<template>
  <div class="dialog-upload">
    <el-button type="primary" @click="open">
      {{ buttonText }}
    </el-button>

    <el-dialog
      v-model="visible"
      :title="dialogTitle"
      width="560px"
      append-to-body
    >
      <!-- 弹窗内独立编辑：FileUpload text + drag，上传/重试/删除均为内置能力 -->
      <FileUpload
        v-model="tempList"
        list-type="text"
        :action="action"
        :limit="limit"
        :accept="accept"
        :size="size"
        :multiple="multiple"
        drag
      />
      <template #footer>
        <el-button @click="visible = false">
          取消
        </el-button>
        <el-button type="primary" @click="confirm">
          确定
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped lang="scss">
.dialog-upload {
  display: inline-block;
}
</style>
