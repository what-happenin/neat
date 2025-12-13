<template>
    <div class="dialog-box">
        <el-dialog :title="dialogTitle" class="dt-dialog--padded" top="5vh" width="1200px" v-model="dialogVisible" append-to-body destroy-on-close
            @closed="handleClosed">
            <dt-form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
                <el-tab-pane label="基本信息" name="info">
                    <div class="tab-content content-form">
                        <div class="form-wrapper" style="width:100%">

                            <!-- 所属章节 + 标题（同一行，章节在前，必填） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="chapterId" label="所属章节">
                                        <el-select v-model="datas.model.chapterId" clearable filterable placeholder="请选择">
                                            <el-option v-for="c in datas.chapterOptions" :key="c.id" :label="c.name" :value="c.id" />
                                        </el-select>
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="title" label="标题">
                                        <el-input v-model="datas.model.title" placeholder="必填，200字符内" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 内容类型 + 难度级别（同一行） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="contentType" label="内容类型">
                                        <el-select v-model="datas.model.contentType" placeholder="请选择">
                                            <el-option v-for="opt in contentTypeOptions" :key="opt.value"
                                                :label="opt.label" :value="opt.value" />
                                        </el-select>
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="difficultyLevel" label="难度级别">
                                        <el-select v-model="datas.model.difficultyLevel" clearable placeholder="请选择">
                                            <el-option v-for="opt in difficultyLevelOptions" :key="opt.value"
                                                :label="opt.label" :value="opt.value" />
                                        </el-select>
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 排序号 + 预计完成时长（同一行） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="sortOrder" label="排序号">
                                        <el-input-number v-model="datas.model.sortOrder" :min="0" :max="99999999"
                                            :step="1" :precision="0" placeholder="数字越小越前" />
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="estimatedMinutes" label="预计完成时长(分钟)">
                                        <el-input-number v-model="datas.model.estimatedMinutes" :min="0" :max="99999999"
                                            :step="5" :precision="0" placeholder="0表示不限" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 是否可选 + 启用开关（同一行） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="isOptional" label="是否可选">
                                        <el-switch v-model="datas.model.isOptional" />
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="isActive" label="是否启用">
                                        <el-switch v-model="datas.model.isActive" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 描述 -->
                            <el-form-item prop="description" label="描述">
                                <el-input v-model="datas.model.description" type="textarea" :rows="2" placeholder="请输入描述（1000字符内）" />
                            </el-form-item>

                            <!-- 视频资源（仅视频类型显示） -->
                            <el-row :gutter="20" v-if="datas.model.contentType === 1">
                                <el-col :span="24">
                                    <el-form-item prop="video" label="视频资源">
                                        <dt-upload-text v-model="datas.model.video" placeholder="支持URL或本地上传"
                                            :exts="datas.uploadConfig.videoExtension"
                                            :size="datas.uploadConfig.videoSize" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 附件上传（单独成行） -->
                            <el-row :gutter="20">
                                <el-col :span="24">
                                    <el-form-item prop="attachment" label="附件">
                                        <dt-upload-text v-model="datas.model.attachment" placeholder="支持URL或本地上传"
                                            :exts="datas.uploadConfig.attachExtension"
                                            :size="datas.uploadConfig.attachSize" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 外部资源URL -->
                            <el-row :gutter="20">
                                <el-col :span="24">
                                    <el-form-item prop="resourceUrl" label="资源链接">
                                        <el-input v-model="datas.model.resourceUrl" placeholder="https:// 或 /相对路径"></el-input>
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 内容（富文本） -->
                            <el-form-item class="editor-item" prop="contentData" label="内容">
                                <dt-editor v-model="datas.model.contentData" :enableSourceToggle="true" placeholder="请输入内容（支持富文本）" />
                            </el-form-item>

                        </div>
                    </div>
                </el-tab-pane>

                <!-- 评分相关（仅测验/作业/实训任务显示） -->
                <el-tab-pane label="评分配置" name="score" v-if="isScorableContent">
                    <div class="tab-content content-form">
                        <div class="form-wrapper" style="width:100%">

                            <!-- 总分 + 及格分数（同一行） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="totalScore" label="总分">
                                        <el-input-number v-model="datas.model.totalScore" :min="0" :max="999999" :step="1" :precision="2" placeholder="0表示无分数" />
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="passScore" label="及格分数">
                                        <el-input-number v-model="datas.model.passScore" :min="0" :max="999999" :step="1" :precision="2" placeholder="0表示无及格线" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 得分点配置 -->
                            <el-form-item prop="scorePoints" label="得分点配置">
                                <el-input v-model="datas.model.scorePoints" type="textarea" :rows="4" placeholder="JSON格式存储得分点详情" />
                            </el-form-item>

                        </div>
                    </div>
                </el-tab-pane>

                <!-- 实训任务配置（仅实训任务显示） -->
                <el-tab-pane label="实训配置" name="task" v-if="datas.model.contentType === 11">
                    <div class="tab-content content-form">
                        <div class="form-wrapper" style="width:100%">

                            <!-- 任务类型 + 关联内容ID（同一行） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="taskType" label="任务类型">
                                        <el-select v-model="datas.model.taskType" clearable placeholder="请选择">
                                            <el-option v-for="opt in taskTypeOptions" :key="opt.value"
                                                :label="opt.label" :value="opt.value" />
                                        </el-select>
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="contentId" label="关联内容ID">
                                        <el-input-number v-model="datas.model.contentId" :min="0" placeholder="关联的具体内容ID" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 完成条件 -->
                            <el-form-item prop="completionCriteria" label="完成条件">
                                <el-input v-model="datas.model.completionCriteria" type="textarea" :rows="4" placeholder="JSON格式存储完成规则" />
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
import DtEditor from '@/components/control/DtEditor.vue'
import DtUploadText from '@/components/upload/DtUploadText.vue'
// 内容模块内的枚举封装（仅本模块使用）
import { contentTypeMeta, getContentTypeMeta, contentTypeOptions, difficultyLevelOptions, taskTypeOptions } from './data.js'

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

// 判断是否为可评分内容（测验、作业、实训任务）
const isScorableContent = computed(() => {
    return [5, 6, 11].includes(datas.model.contentType)
})

// 默认模型工厂
const createDefaultModel = (id = 0) => ({
    id,
    chapterId: 0,
    title: '',
    description: '',
    contentType: 2, // 默认文档
    contentData: '',
    attachment: '',
    video: '',
    resourceUrl: '',
    sortOrder: 100,
    isOptional: false,
    isActive: true,
    estimatedMinutes: 0,
    difficultyLevel: null,
    completionCriteria: '',
    totalScore: null,
    passScore: null,
    scorePoints: '',
    contentId: null,
    taskType: null,
})

const datas = reactive({
    loading: false,
    uploadConfig: {
        // 视频允许的扩展名
        videoExtension: 'mp4,avi,mov,mkv,flv,wmv,webm',
        // 视频大小上限（KB），如：1048576=1GB
        videoSize: 1048576,
        // 附件允许的扩展名：压缩包、Office 文档、PDF、文本及常见视频
        attachExtension: 'zip,rar,7z,doc,docx,xls,xlsx,ppt,pptx,pdf,txt,md,csv,mp4,avi,mov',
        // 附件大小上限（KB），如：102400=100MB
        attachSize: 2024000
    },
    chapterOptions: [],
    model: createDefaultModel(props.id),
    rules: {
        chapterId: [
            { required: true, message: '请选择所属章节', trigger: 'change' },
        ],
        title: [
            { required: true, message: '请输入标题', trigger: 'blur' },
            { max: 200, message: '标题长度不能超过200个字符', trigger: 'blur' },
        ],
        contentType: [
            { required: true, message: '请选择内容类型', trigger: 'change' },
        ],
        sortOrder: [
            { required: true, message: '请输入排序号', trigger: 'blur' },
        ],
    },
})

// 计算当前 Id
const currentId = computed(() => props.id || 0)

// 章节选项（单选）
const loadChapterOptions = async () => {
    await proxy.$api.request({
        url: `/learning/chapter/options?limit=200`,
        success(res) {
            const items = (res.data?.items) || []
            datas.chapterOptions = items.map(x => ({ id: x.id, name: x.name }))
        }
    })
}

// 初始化
const initData = async () => {
    if (currentId.value) {
        await proxy.$api.request({
            url: `/learning/content/${currentId.value}`,
            loading: true,
            success (res) {
                const m = res.data || {}
                datas.model = {
                    id: m.id || 0,
                    chapterId: m.chapterId || 0,
                    title: m.title || '',
                    description: m.description || '',
                    contentType: m.contentType ?? 2,
                    contentData: m.contentData || '',
                    attachment: m.attachment || '',
                    video: m.video || '',
                    resourceUrl: m.resourceUrl || '',
                    sortOrder: Number(m.sortOrder ?? 100),
                    isOptional: typeof m.isOptional === 'boolean' ? m.isOptional : false,
                    isActive: typeof m.isActive === 'boolean' ? m.isActive : true,
                    estimatedMinutes: Number(m.estimatedMinutes || 0),
                    difficultyLevel: m.difficultyLevel || null,
                    completionCriteria: m.completionCriteria || '',
                    totalScore: m.totalScore ? Number(m.totalScore) : null,
                    passScore: m.passScore ? Number(m.passScore) : null,
                    scorePoints: m.scorePoints || '',
                    contentId: m.contentId ? Number(m.contentId) : null,
                    taskType: m.taskType || null,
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
        const url = isEdit ? `/learning/content/${targetId}` : `/learning/content`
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
    await loadChapterOptions()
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

