<template>
    <div class="dialog-box">
        <el-dialog :title="dialogTitle" class="dt-dialog--padded" top="5vh" width="1200px" v-model="dialogVisible" append-to-body destroy-on-close
            @closed="handleClosed">
            <dt-form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
                <el-tab-pane label="基本信息" name="info">
                    <div class="tab-content content-form">
                        <div class="form-wrapper" style="width:100%">

                            <!-- 关联课程 + 资源名称（同一行，课程在前，多选非必填） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="courseIds" label="关联课程">
                                        <el-select v-model="datas.model.courseIds" multiple collapse-tags clearable filterable placeholder="可多选，非必填">
                                            <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
                                        </el-select>
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="name" label="资源名称">
                                        <el-input v-model="datas.model.name" placeholder="必填，200字符内" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 资源类型 -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="resourceType" label="资源类型">
                                        <el-select v-model="datas.model.resourceType" placeholder="请选择">
                                            <el-option v-for="opt in resourceTypeOptions" :key="opt.value"
                                                :label="opt.label" :value="opt.value" />
                                        </el-select>
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="sortOrder" label="排序号">
                                        <el-input-number v-model="datas.model.sortOrder" :min="0" :max="99999999"
                                            :step="1" :precision="0" placeholder="数字越小越前" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 资源URL（仅链接类型显示） -->
                            <el-row :gutter="20" v-if="datas.model.resourceType === 5">
                                <el-col :span="24">
                                    <el-form-item prop="url" label="外链">
                                        <el-input v-model="datas.model.url" placeholder="https:// 或 /相对路径"></el-input>
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 浏览量与启用开关（新增，位于附件上方） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="pageView" label="浏览量">
                                        <el-input-number v-model="datas.model.pageView" :min="0" :max="999999999" :step="500" :precision="0" />
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="isActive" label="是否启用">
                                        <el-switch v-model="datas.model.isActive" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 附件上传（单独成行） -->
                            <el-row :gutter="20">
                                <el-col :span="24">
                                    <el-form-item prop="filePath" label="附件">
                                        <dt-upload-text v-model="datas.model.filePath" placeholder="支持URL或本地上传"
                                            :exts="datas.uploadConfig.attachExtension"
                                            :size="datas.uploadConfig.attachSize" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 资源内容（富文本） -->
                            <el-form-item class="editor-item" prop="content" label="资源内容">
                                <dt-editor v-model="datas.model.content" :enableSourceToggle="true" placeholder="请输入资源内容/描述（支持富文本）" />
                            </el-form-item>

                        </div>
                    </div>
                </el-tab-pane>
            </dt-form-box>

            <template #footer>
                <div class="dialog-footer">
                    <el-button @click="closeDialog">取 消</el-button>
                    <el-button type="primary" :loading="datas.loading" @click="submitForm">确 认</el-button>
                </div>
            </template>
        </el-dialog>
    </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance, computed, watch, onMounted } from 'vue'
import DtFormBox from '@/components/layout/DtFormBox.vue'
import DtDropdownSelect from '@/components/control/DtDropdownSelect.vue'
import DtEditor from '@/components/control/DtEditor.vue'
import DtUploadText from '@/components/upload/DtUploadText.vue'
import DtUploadAttach from '@/components/upload/DtUploadAttach.vue'
// 资源模块内的枚举封装（仅本模块使用）
import { resourceTypeMeta, getResourceTypeMeta, resourceTypeOptions } from './data.js'

const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

const props = defineProps({
    modelValue: { type: Boolean, default: false },
    asDialog: { type: Boolean, default: true },
    id: { type: Number, default: 0 }
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])

const dialogVisible = computed({
    get: () => props.modelValue,
    set: (val) => emits('update:modelValue', val),
})
const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑' : '新增'))

// 默认模型工厂
const createDefaultModel = (id = 0) => ({
    id,
    name: '',
    content: '',
    resourceType: 1,
    url: '',
    filePath: '',
    fileSize: 0,
    pageView: 0,
    isActive: true,
    sortOrder: 100,
    courseIds: [],
})

const datas = reactive({
    loading: false,
    uploadConfig: {
        // 附件允许的扩展名：压缩包、Office 文档、PDF、文本及常见视频
        attachExtension: 'zip,rar,7z,doc,docx,xls,xlsx,ppt,pptx,pdf,txt,md,csv,mp4,avi,mov',
        // 附件大小上限（KB），如：102400=100MB
        attachSize: 2024000
    },
    courseOptions: [],
    model: createDefaultModel(props.id),
    rules: {
        name: [
            { required: true, message: '请输入资源名称', trigger: 'blur' },
            { max: 200, message: '资源名称长度不能超过200个字符', trigger: 'blur' },
        ],
        resourceType: [
            { required: true, message: '请选择资源类型', trigger: 'change' },
        ],
        sortOrder: [
            { required: true, message: '请输入排序号', trigger: 'blur' },
        ],
    },
})

// 计算当前 Id
const currentId = computed(() => props.id || 0)

// 课程选项（多选）
const loadCourseOptions = async () => {
    await proxy.$api.request({
        url: `/learning/course/options?limit=200`,
        success(res) {
            const items = (res.data?.items) || []
            datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
        }
    })
}

// 初始化
const initData = async () => {
    if (currentId.value) {
        await proxy.$api.request({
            url: `/learning/resource/${currentId.value}`,
            loading: true,
            success (res) {
                const m = res.data || {}
                datas.model = {
                    id: m.id || 0,
                    name: m.name || '',
                    content: m.content || '',
                    resourceType: m.resourceType ?? 1,
                    url: m.url || '',
                    filePath: m.filePath || '',
                    fileSize: Number(m.fileSize || 0),
                    pageView: Number(m.pageView || 0),
                    isActive: typeof m.isActive === 'boolean' ? m.isActive : true,
                    sortOrder: Number(m.sortOrder ?? 100),
                    courseIds: Array.isArray(m.courseIds) ? m.courseIds : [],
                }
            }
        })
    }
}

// 提交
const submitForm = () => {
    editFormRef.value.form.validate((valid) => {
        if (!valid) return

        const payload = { ...datas.model }
        const isEdit = Boolean(currentId.value || (datas.model.id && datas.model.id > 0))
        const targetId = currentId.value || datas.model.id || 0
        const method = isEdit ? 'put' : 'post'
        const url = isEdit ? `/learning/resource/${targetId}` : `/learning/resource`
        const successMsg = isEdit ? '修改成功' : '新增成功'

        proxy.$api.request({
            method,
            url,
            data: payload,
            successMsg,
            beforeSend () { datas.loading = true },
            success (res) {
                emits('saved', res.data)
                closeDialog()
            },
            complete () { datas.loading = false }
        })
    })
}

const closeDialog = () => {
    emits('update:modelValue', false)
}

const handleClosed = () => {
    emits('closed')
}

// 打开时刷新数据（用工厂函数重置默认值）
watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
    if (props.asDialog && vis) {
        datas.model = createDefaultModel(nid || 0)
        await initData()
    }
})

onMounted(async () => {
    await loadCourseOptions()
    if (!props.asDialog) {
        await initData()
    }
})
</script>

<style scoped>
/* 编辑器高度增加一倍（仅当前页面） */
:deep(.editor-container) {
    min-height: 450px;
}
</style>