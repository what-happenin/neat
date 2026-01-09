<template>
    <el-dialog
        :model-value="visible"
        :title="mode === 'create' ? '新建模板' : '编辑模板'"
        :width="dialogWidth"
        :close-on-click-modal="false"
        :append-to-body="true"
        @update:model-value="handleUpdateVisible"
        @closed="handleClosed"
    >
        <el-form ref="formRef" :model="form" :rules="rules" label-width="80px" class="template-form">
            <el-form-item label="模板名称" prop="name">
                <el-input v-model="form.name" placeholder="请输入模板名称" maxlength="20" show-word-limit />
            </el-form-item>
            <el-form-item label="描述" prop="description">
                <el-input v-model="form.description" type="textarea" placeholder="请输入模板用途描述" rows="3" />
            </el-form-item>
            <el-form-item label="模板文件" prop="file" :required="mode === 'create'">
                <el-upload
                    class="upload-demo w-100"
                    drag
                    action="#"
                    :auto-upload="false"
                    :limit="1"
                    :on-change="handleFileChange"
                    :on-remove="handleFileRemove"
                    :file-list="fileList"
                    accept=".xlsx,.xls"
                >
                    <el-icon class="el-icon--upload"><Upload /></el-icon>
                    <div class="el-upload__text">
                         拖拽 Excel 文件到此处或 <em>点击上传</em>
                    </div>
                </el-upload>
                <div v-if="mode === 'edit' && !fileList.length" class="font-12 text-gray mart-5">
                    当前文件: {{ form.fileName }} (不上传则保持原文件)
                </div>
            </el-form-item>
        </el-form>
        <template #footer>
            <span class="dialog-footer">
                <el-button @click="close">取消</el-button>
                <el-button type="primary" :loading="submitting" @click="handleSubmit">
                    确定
                </el-button>
            </span>
        </template>
    </el-dialog>
</template>

<script setup>
import { ref, reactive, computed, watch, onMounted, onUnmounted } from 'vue'
import { Upload } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { useOssUpload } from '@/composables/useOssUpload'
import { createTemplate, updateTemplate } from '@/api/refine-template'

const props = defineProps({
    visible: Boolean,
    mode: {
        type: String,
        default: 'create' // 'create' | 'edit'
    },
    initialData: {
        type: Object,
        default: () => ({})
    }
})

const emit = defineEmits(['update:visible', 'success'])

// 响应式窗口大小，用于适配移动端 Dialog 宽度
const windowWidth = ref(1024)
const updateWidth = () => {
    windowWidth.value = window.innerWidth
}
const dialogWidth = computed(() => {
    return windowWidth.value < 768 ? '90%' : '500px'
})

onMounted(() => {
    windowWidth.value = window.innerWidth
    window.addEventListener('resize', updateWidth)
})

onUnmounted(() => {
    window.removeEventListener('resize', updateWidth)
})

const submitting = ref(false)
const formRef = ref(null)
const fileList = ref([])

// 表单数据
const form = reactive({
    id: null,
    name: '',
    description: '',
    fileName: '',
    templateFileId: null,
    file: null
})

// OSS Upload
const { uploadToOss } = useOssUpload()

// 校验规则
const rules = {
    name: [
        { required: true, message: '请输入模板名称', trigger: 'blur' },
        { min: 2, max: 20, message: '长度在 2 到 20 个字符', trigger: 'blur' }
    ],
    file: [
        { 
            validator: (rule, value, callback) => {
                if (props.mode === 'create' && fileList.value.length === 0) {
                    callback(new Error('请上传模板文件'))
                } else {
                    callback()
                }
            }, 
            trigger: 'change' 
        }
    ]
}

// 监听弹窗打开，初始化数据
watch(() => props.visible, (val) => {
    if (val) {
        if (props.mode === 'edit' && props.initialData) {
            form.id = props.initialData.id
            form.name = props.initialData.name
            form.description = props.initialData.description
            form.fileName = props.initialData.fileName
            form.templateFileId = props.initialData.templateFileId
        } else {
            // Reset for create
            form.id = null
            form.name = ''
            form.description = ''
            form.fileName = ''
            form.templateFileId = null
        }
        form.file = null
        fileList.value = []
        
        // Clear validation
        if (formRef.value) formRef.value.clearValidate()
    }
})

const handleUpdateVisible = (val) => {
    emit('update:visible', val)
}

const close = () => {
    emit('update:visible', false)
}

const handleClosed = () => {
    // Optional: cleanup
}

const handleFileChange = (uploadFile, uploadFiles) => {
    fileList.value = uploadFiles.slice(-1)
    form.file = fileList.value.length ? fileList.value[0] : null
    if (formRef.value) formRef.value.validateField('file')
}

const handleFileRemove = () => {
    fileList.value = []
    form.file = null
    if (formRef.value) formRef.value.validateField('file')
}

const handleSubmit = async () => {
    if (!formRef.value) return
    
    await formRef.value.validate(async (valid) => {
        if (valid) {
            submitting.value = true
            try {
                // 1. Upload if needed
                if (fileList.value.length > 0) {
                    const file = fileList.value[0].raw
                    const uploadRes = await uploadToOss(file, 'refine-templates')
                    form.templateFileId = uploadRes.assetId
                    form.fileName = uploadRes.fileName
                }

                // 2. Build Request Data
                const reqData = {
                    name: form.name,
                    description: form.description,
                    templateFileId: form.templateFileId
                }

                if (props.mode === 'create') {
                    await createTemplate(reqData)
                    ElMessage.success('创建成功')
                } else {
                    await updateTemplate(form.id, reqData)
                    ElMessage.success('更新成功')
                }
                
                emit('success')
                close()
            } catch (error) {
                console.error(error)
                ElMessage.error('操作失败: ' + (error.message || '未知错误'))
            } finally {
                submitting.value = false
            }
        }
    })
}
</script>

<style scoped>
.w-100 {
    width: 100%;
}
.mart-5 {
    margin-top: 5px;
}
.font-12 {
    font-size: 12px;
}
.text-gray {
    color: #909399;
}

/* Mobile Responsiveness */
@media (max-width: 768px) {
    .template-form :deep(.el-form-item) {
        flex-direction: column;
    }
    .template-form :deep(.el-form-item__label) {
        text-align: left;
        width: 100% !important;
        justify-content: flex-start;
    }
    .template-form :deep(.el-form-item__content) {
        margin-left: 0 !important;
        width: 100%;
    }
}
</style>
