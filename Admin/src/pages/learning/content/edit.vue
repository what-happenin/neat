<template>
    <div class="dialog-box">
        <el-dialog :title="dialogTitle" class="dt-dialog--padded" top="5vh" width="1200px" v-model="dialogVisible" append-to-body destroy-on-close
            @closed="handleClosed">
            <dt-form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info" >
                <el-tab-pane label="基本信息" name="info">
                    <div class="tab-content content-form">
                        <div class="form-wrapper" style="width:100%">

                            <!-- 所属课程 + 所属章节（同一行，课程在前，必填） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="courseId" label="所属课程">
                                        <el-select v-model="datas.courseId" clearable filterable placeholder="请选择" @change="onCourseChanged">
                                            <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
                                        </el-select>
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="chapterId" label="所属章节">
                                        <dt-dropdown-select v-model="datas.model.chapterId" :data="datas.chapterTree" :props-options="{label:'name'}"
                                            :disabled="!datas.courseId" :clearable="false" placeholder="请选择" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 标题（单独成行） -->
                            <el-row :gutter="20">
                                <el-col :span="24">
                                    <el-form-item prop="title" label="标题">
                                        <el-input v-model="datas.model.title" placeholder="必填，200字符内" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 内容类型（仅保留 文档/实训任务） + 排序号（同一行） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="contentType" label="内容类型">
                                        <template #label>
                                            <span class="label-help">
                                              <span>内容类型</span>
                                              <el-tooltip placement="top" effect="dark"
                                                content="文档类型可在内容中插入图片/视频/超链接。">
                                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                                              </el-tooltip>
                                            </span>
                                        </template>
                                        <el-select v-model="datas.model.contentType" placeholder="请选择">
                                            <el-option v-for="opt in contentTypeOptions" :key="opt.value"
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

                            <!-- 预计完成时长（单独） + 启用开关（同一行） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="estimatedMinutes" label="预计时长(分)">
                                        <el-input-number v-model="datas.model.estimatedMinutes" :min="0" :max="99999999"
                                            :step="5" :precision="0" placeholder="0表示不限" />
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="isActive" label="是否启用">
                                        <el-switch v-model="datas.model.isActive" />
                                    </el-form-item>
                                </el-col>
                            </el-row>

                            <!-- 视频资源（仅当需要时可保留；当前不移除，只是可选） -->
                            <el-row :gutter="20">
                                <el-col :span="24">
                                    <el-form-item prop="attachment" label="附件">
                                        <dt-upload-text v-model="datas.model.attachment" placeholder="支持URL或本地上传"
                                            :exts="datas.uploadConfig.attachExtension"
                                            :size="datas.uploadConfig.attachSize" />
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

                <!-- 任务配置（包含评分）仅实训任务显示 -->
                <el-tab-pane label="任务配置" name="task" v-if="datas.model.contentType === 11">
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

                            <!-- 评分配置（合并到本页） -->
                            <el-divider content-position="left">评分配置</el-divider>

                            <!-- 总分 + 及格分数（同一行） -->
                            <el-row :gutter="20">
                                <el-col :span="12">
                                    <el-form-item prop="totalScore" label="总分">
                                        <el-input-number v-model="datas.model.totalScore" :min="0" :max="999999" :step="1" :precision="2" placeholder="0" />
                                    </el-form-item>
                                </el-col>
                                <el-col :span="12">
                                    <el-form-item prop="passScore" label="及格分数">
                                        <el-input-number v-model="datas.model.passScore" :min="0" :max="999999" :step="1" :precision="2" placeholder="0" />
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
import { ref, reactive, getCurrentInstance, computed, watch, onMounted, nextTick } from 'vue'
import DtFormBox from '@/components/layout/DtFormBox.vue'
import DtEditor from '@/components/control/DtEditor.vue'
import DtUploadText from '@/components/upload/DtUploadText.vue'
import DtDropdownSelect from '@/components/control/DtDropdownSelect.vue'
// 内容模块内的枚举封装（仅本模块使用）
import { contentTypeOptions, taskTypeOptions } from './data.js'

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

// 仅当为“实训任务”时展示评分与任务配置
const isScorableContent = computed(() => datas.model.contentType === 11)

// 默认模型工厂
const createDefaultModel = (id = 0) => ({
    id,
    courseId:null,
    chapterId: null,
    title: '',
    // 类型仅文档(2)与实训任务(11)
    contentType: 2,
    contentData: '',
    attachment: '',
    // 已隐藏：resourceUrl/description/difficultyLevel/isOptional
    sortOrder: 100,
    isActive: true,
    estimatedMinutes: 15,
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
        // 附件允许的扩展名：压缩包、Office 文档、PDF、文本及常见视频
        attachExtension: 'zip,rar,7z,doc,docx,xls,xlsx,ppt,pptx,pdf,txt,md,csv,mp4,avi,mov',
        // 附件大小上限（KB），如：102400=100MB
        attachSize: 2024000
    },
    // 课程与章节树
    courseOptions: [],
    courseId: null,
    chapterTree: [],
    model: createDefaultModel(props.id),
    rules: {
        // courseId: [ { required: true, message: '请选择所属课程', trigger: 'change' } ],
        chapterId: [ { required: true, message: '请选择所属章节', trigger: 'change' } ],
        title: [ { required: true, message: '请输入标题', trigger: 'blur' }, { max: 200, message: '标题长度不能超过200个字符', trigger: 'blur' } ],
        contentType: [ { required: true, message: '请选择内容类型', trigger: 'change' } ],
        sortOrder: [ { required: true, message: '请输入排序号', trigger: 'blur' } ],
    },
})

// 计算当前 Id
const currentId = computed(() => props.id || 0)

// 课程选项（供章节树联动）
const loadCourseOptions = async () => {
    await proxy.$api.request({
        url: `/learning/course/options?limit=200`,
        success(res) {
            const items = (res.data?.items) || []
            datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
        }
    })
}

// 章节树（需先选课程）
const loadChapterTree = async () => {
    if (!datas.courseId) { datas.chapterTree = []; return }
    await proxy.$api.request({
        url: `/learning/chapter/options?courseId=${encodeURIComponent(datas.courseId)}&includeNone=false`,
        method: 'get',
        success(res) {
            datas.chapterTree = (res.data?.items) || []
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
                    chapterId: m.chapterId ?? null,
                    title: m.title || '',
                    contentType: m.contentType ?? 2,
                    contentData: m.contentData || '',
                    attachment: m.attachment || '',
                    sortOrder: Number(m.sortOrder ?? 100),
                    isActive: typeof m.isActive === 'boolean' ? m.isActive : true,
                    estimatedMinutes: Number(m.estimatedMinutes || 0),
                    completionCriteria: m.completionCriteria || '',
                    totalScore: m.totalScore ? Number(m.totalScore) : null,
                    passScore: m.passScore ? Number(m.passScore) : null,
                    scorePoints: m.scorePoints || '',
                    contentId: m.contentId ? Number(m.contentId) : null,
                    taskType: m.taskType || null,
                }
                // 预填课程并加载章节树
                datas.courseId = m.courseId ?? null
            }
        })
        await loadChapterTree()
    }
}

// 课程改变：清空章节并重新加载章节树
const onCourseChanged = async () => {
    datas.model.chapterId = null
    await loadChapterTree()
}

// 提交
const submitForm = () => {
    // 课程必选校验（章节受课程约束）
    if (!datas.courseId) {
        proxy.$message.error('请先选择所属课程')
        // 聚焦到基本信息页签
        editFormRef.value?.switchTab?.('info')
        return
    }

    editFormRef.value.form.validate((valid, fields) => {
        if (!valid) {
            // 自动切换到包含第一个错误字段的页签
            const firstKey = fields ? Object.keys(fields)[0] : null
            const infoFields = new Set(['chapterId','title','contentType','sortOrder','estimatedMinutes','isActive','contentData','attachment'])
            const targetTab = firstKey && !infoFields.has(firstKey) ? 'task' : 'info'
            editFormRef.value?.switchTab?.(targetTab)
            // 辅助提示
            const firstMsg = firstKey ? (fields[firstKey]?.[0]?.message || '请完善表单信息') : '请完善表单信息'
            proxy.$message.error(firstMsg)
            nextTick(() => {
                // 简单滚动到顶部，避免看不到错误
                const root = document.querySelector('.dt-formbox__scroll .el-scrollbar__wrap')
                root && (root.scrollTop = 0)
            })
            return
        }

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
        datas.courseId = null
        datas.chapterTree = []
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
