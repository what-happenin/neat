<script setup>
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import FormBox from '@/components/layout/FormBox.vue'
import UploadImage from '@/components/upload/UploadImage.vue'
import {
  practiceTypeOptions,
  quizContentTypeOptions,
  quizStatusOptions,
  quizTypeOptions,
} from './data.js'

const props = defineProps({ modelValue: { type: Boolean, default: false }, asDialog: { type: Boolean, default: true }, id: { type: Number, default: 0 } })
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

const dialogVisible = computed({ get: () => props.modelValue, set: val => emits('update:modelValue', val) })
const currentId = computed(() => props.id || 0)

function createDefaultModel(id = 0) {
  return {
    id,
    name: '',
    code: '',
    description: '',
    type: 1, // QuizType
    practiceType: null, // PracticeType（仅当 type=2 时有效）
    contentType: 1, // QuizContentType
    status: 2, // QuizStatus，默认已发布
    isActive: true,
    sortOrder: 100,

    startTime: null,
    endTime: null,
    duration: 60,
    passScore: 60,
    maxAttempts: 1,

    shuffleQuestions: false,
    shuffleOptions: false,
    allowViewWrongAnswers: false,
    showScoreAfterSubmit: true,

    instructions: '',
    coverUrl: '',

    // 高级
    isFlexibleTime: false,
    onlyVisibleOnExamDay: false,
    monitorWindowBlur: false,
    showHelp: false,
    allowViewAnswer: true,
    allowViewExplanation: true,
    enableAutoOperationScore: false,
    includeAllTeachers: false,

    isJudgeTimeRestricted: false,
    judgeStartTime: null,
    judgeEndTime: null,

    hasHalftime: false,
    halftimeStartTime: null,
    halftimeEndTime: null,

    courseId: null,
    testPaperId: null,
  }
}

function diffMinutes(s, e) {
  const ms = Math.max(0, e.getTime() - s.getTime())
  return Math.floor(ms / 60000)
}

const datas = reactive({
  loading: false,
  paperOptions: [],
  model: createDefaultModel(props.id),
  // 时间范围 v-model（便于一次性选择起止）
  examRange: [null, null],
  judgeRange: [null, null],
  halftimeRange: [null, null],
  rules: {},
})

const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑' : '新增'))
const isPractice = computed(() => Number(datas.model.type) === 2)

const durationTip = computed(() => isPractice.value
  ? '练习模式可不设置起止时间，时长用于限制每次练习的答题时间。'
  : '非练习模式：时长不应大于“考试时间范围”的分钟差；当最大考试次数=1时将自动按范围计算。')

// Define rules after isPractice is available
datas.rules = {
  name: [{ required: true, message: '请输入测验名称', trigger: 'blur' }],
  testPaperId: [{ required: true, message: '请选择试卷', trigger: 'change' }],
  type: [{ required: true, message: '请选择测验类型', trigger: 'change' }],
  contentType: [{ required: true, message: '请选择内容类型', trigger: 'change' }],
  status: [{ required: true, message: '请选择测验状态', trigger: 'change' }],
  // 非练习：考试时间范围必填
  examRange: [{ validator: (_r, _v, cb) => {
    if (!isPractice.value) {
      const [s, e] = datas.examRange || []
      if (!s || !e)
        return cb(new Error('请设置考试时间范围'))
      if (new Date(s) >= new Date(e))
        return cb(new Error('结束时间必须晚于开始时间'))
    }
    cb()
  }, trigger: 'change' }],
  // 练习：无需起止时间；通用时长校验在 duration 上
  duration: [{ validator: (_r, v, cb) => {
    if (!v || v <= 0)
      return cb(new Error('请输入有效的时长(分钟)'))
    // 非练习：时长不得超过时间范围分钟差
    if (!isPractice.value) {
      const [s, e] = datas.examRange || []
      if (s && e) {
        const diff = diffMinutes(new Date(s), new Date(e))
        if (v > diff)
          return cb(new Error(`时长不能超过考试时间范围（最多 ${diff} 分钟）`))
      }
    }
    cb()
  }, trigger: 'blur' }],
  // 练习：当 type=练习 时，练习类型必选
  practiceType: [{ validator: (_rule, value, callback) => {
    if (isPractice.value && !value)
      return callback(new Error('请选择练习类型'))
    callback()
  }, trigger: 'change' }],
  // 及格分小数位（两位）由组件 precision=2 限制；如需正则可追加
}

const closeDialog = () => emits('update:modelValue', false)
const handleClosed = () => emits('closed')

// 依赖的“试卷选项”
async function loadPaperOptions() {
  await proxy.$api.request({
    url: `/api/admin/testing/test-papers/options?limit=200`,
    success(res) {
      const items = res.data?.items || res.data || []
      datas.paperOptions = items.map(x => ({ id: x.id, name: x.name }))
    },
  })
}

// 初始化 & 回显
async function initData() {
  if (currentId.value) {
    await proxy.$api.request({
      url: `/api/admin/testing/quizzes/${currentId.value}`,
      loading: true,
      success(res) {
        const m = res.data || {}
        datas.model = { ...createDefaultModel(m.id || 0), ...m, sortOrder: Number(m.sortOrder ?? 100), duration: Number(m.duration ?? 60), passScore: m.passScore != null ? Number(m.passScore) : 60, maxAttempts: Number(m.maxAttempts ?? 1) }
        // 同步时间范围回显
        datas.examRange = [m.startTime || null, m.endTime || null]
        datas.judgeRange = [m.judgeStartTime || null, m.judgeEndTime || null]
        datas.halftimeRange = [m.halftimeStartTime || null, m.halftimeEndTime || null]
      },
    })
  }
  await loadPaperOptions()
}

// 双向同步：考试时间范围 -> model.startTime/endTime
watch(() => datas.examRange, (val) => {
  const [s, e] = val || []
  datas.model.startTime = s || null
  datas.model.endTime = e || null
  // 自动计算时长：仅当最大考试次数=1 & 非练习 & 均有时间
  if (!isPractice.value && datas.model.maxAttempts === 1 && s && e) {
    const d = diffMinutes(new Date(s), new Date(e))
    if (d > 0)
      datas.model.duration = d
  }
})

// 双向同步：评卷范围
watch(() => datas.judgeRange, (val) => {
  const [s, e] = val || []
  datas.model.judgeStartTime = s || null
  datas.model.judgeEndTime = e || null
})

// 双向同步：中场休息范围
watch(() => datas.halftimeRange, (val) => {
  const [s, e] = val || []
  datas.model.halftimeStartTime = s || null
  datas.model.halftimeEndTime = e || null
})

// 最大次数变化：需要时重新计算时长
watch(() => datas.model.maxAttempts, (nv) => {
  if (!isPractice.value && Number(nv) === 1) {
    const [s, e] = datas.examRange || []
    if (s && e) {
      const d = diffMinutes(new Date(s), new Date(e))
      if (d > 0)
        datas.model.duration = d
    }
  }
})

function submitForm() {
  editFormRef.value.form.validate((valid) => {
    if (!valid)
      return
    const payload = { ...datas.model }
    if (Number(payload.type) !== 2)
      payload.practiceType = null
    // 非练习：确保起止时间有效
    if (!isPractice.value) {
      const [s, e] = datas.examRange || []
      payload.startTime = s || null
      payload.endTime = e || null
    }
    else {
      payload.startTime = payload.startTime || null
      payload.endTime = payload.endTime || null
    }

    const isEdit = Boolean(currentId.value || (payload.id && payload.id > 0))
    const targetId = currentId.value || payload.id || 0
    const method = isEdit ? 'put' : 'post'
    const url = isEdit ? `/api/admin/testing/quizzes/${targetId}` : `/api/admin/testing/quizzes`
    const successMsg = isEdit ? '修改成功' : '新增成功'

    proxy.$api.request({
      method,
      url,
      data: payload,
      successMsg,
      beforeSend: () => datas.loading = true,
      success(res) {
        emits('saved', res.data)
        closeDialog()
      },
      complete: () => datas.loading = false,
    })
  })
}

watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    datas.model = createDefaultModel(nid || 0)
    datas.examRange = [null, null]
    datas.judgeRange = [null, null]
    datas.halftimeRange = [null, null]
    await initData()
  }
})

onMounted(async () => {
  if (!props.asDialog) {
    await initData()
  }
  else {
    await loadPaperOptions()
  }
})
</script>

<template>
  <div class="dialog-box">
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      top="5vh"
      width="1280px"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="basic">
        <!-- 基本信息（必填优先） -->
        <el-tab-pane label="基本信息" name="basic">
          <div class="tab-content content-form">
            <div class="form-wrapper" style="width:100%">
              <!-- 名称（必填） -->
              <el-row :gutter="20">
                <el-col :span="24">
                  <el-form-item prop="name" label="测验名称">
                    <el-input v-model="datas.model.name" placeholder="必填，200字符内" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 编码（只读） + 关联试卷（必选） -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="code" label="测验编码">
                    <el-input v-model="datas.model.code" placeholder="保存后自动生成" :disabled="true" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="testPaperId" label="关联试卷">
                    <el-select v-model="datas.model.testPaperId" placeholder="请选择试卷" filterable>
                      <el-option v-for="it in datas.paperOptions" :key="it.id" :label="it.name" :value="it.id" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 类型 + 练习类型(条件) + 内容类型（带提示） -->
              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item prop="type">
                    <template #label>
                      <span class="label-help">
                        <span>测验类型</span>
                        <el-tooltip placement="top" effect="dark" content="考试：有固定起止时间的正式测验；练习：随时练习（可不设置起止时间）；比赛：用于竞赛场景。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-select v-model="datas.model.type" placeholder="请选择">
                      <el-option v-for="opt in quizTypeOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
                    </el-select>
                  </el-form-item>
                </el-col>

                <el-col :span="8">
                  <el-form-item prop="contentType">
                    <template #label>
                      <span class="label-help">
                        <span>内容类型</span>
                        <el-tooltip placement="top" effect="dark" content="理论：单选/多选/判断等客观题；实操：技能操作评分；混合：理论+实操。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-select v-model="datas.model.contentType" placeholder="请选择">
                      <el-option v-for="opt in quizContentTypeOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col v-if="isPractice" :span="8">
                  <el-form-item prop="practiceType">
                    <template #label>
                      <span class="label-help">
                        <span>练习类型</span>
                        <el-tooltip placement="top" effect="dark" content="用于细分练习形态：通用练习、任务考试、强化训练、模拟考试。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-select v-model="datas.model.practiceType" placeholder="请选择">
                      <el-option v-for="opt in practiceTypeOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 考试时间范围 -->
              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item prop="duration">
                    <template #label>
                      <span class="label-help">
                        <span>时长(分钟)</span>
                        <el-tooltip placement="top" effect="dark" :content="durationTip">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-input-number v-model="datas.model.duration" :min="1" :max="100000" :step="1" :precision="0" />
                  </el-form-item>
                </el-col>
                <el-col v-if="!isPractice" :span="16">
                  <el-form-item prop="examRange">
                    <template #label>
                      <span class="label-help">
                        <span>考试时间范围</span>
                        <el-tooltip placement="top" effect="dark" content="仅非练习模式需要。若最大考试次数=1，将自动按时间范围计算时长。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-date-picker v-model="datas.examRange" type="datetimerange" start-placeholder="开始时间" end-placeholder="结束时间" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 状态 + （非练习）考试时间范围 + 时长 -->
              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item prop="status">
                    <template #label>
                      <span class="label-help">
                        <span>测验状态</span>
                        <el-tooltip placement="top" effect="dark" content="草稿：未发布；已发布：可被学员看到；进行中/已结束：用于运行态；暂停/取消：临时不可参与。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-select v-model="datas.model.status" placeholder="请选择">
                      <el-option v-for="opt in quizStatusOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
                    </el-select>
                  </el-form-item>
                </el-col>

                <el-row :gutter="20">
                  <el-col :span="8">
                    <el-form-item prop="isActive" label="是否启用">
                      <el-switch v-model="datas.model.isActive" />
                    </el-form-item>
                  </el-col>
                  <el-col :span="16">
                    <el-form-item prop="sortOrder" label="排序数字">
                      <el-input-number
                        v-model="datas.model.sortOrder"
                        :min="0"
                        :max="99999999"
                        :step="1"
                        :precision="0"
                        placeholder="数字越小越前"
                      />
                    </el-form-item>
                  </el-col>
                </el-row>
              </el-row>

              <el-divider content-position="left">
                评分与考试控制
              </el-divider>

              <!-- 及格分/最大次数/打乱/错题 -->
              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item prop="passScore">
                    <template #label>
                      <span class="label-help">
                        <span>及格分数</span>
                        <el-tooltip placement="top" effect="dark" content="支持两位小数，范围 0.00 ~ 100000.00；示例：60、60.50、99.99。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-input-number v-model="datas.model.passScore" :min="0" :max="100000" :step="0.01" :precision="2" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="maxAttempts">
                    <template #label>
                      <span class="label-help">
                        <span>最大考试次数</span>
                        <el-tooltip placement="top" effect="dark" content="设置为 1 时，将按时间范围自动计算时长；大于 1 时请手动设置时长。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-input-number v-model="datas.model.maxAttempts" :min="1" :max="1000" :step="1" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="6">
                  <el-form-item prop="showScoreAfterSubmit" label="提交后显示成绩">
                    <el-switch v-model="datas.model.showScoreAfterSubmit" />
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="shuffleQuestions" label="打乱题目顺序">
                    <el-switch v-model="datas.model.shuffleQuestions" />
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="shuffleOptions" label="打乱选项顺序">
                    <el-switch v-model="datas.model.shuffleOptions" />
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="allowViewWrongAnswers" label="允许查看错题">
                    <el-switch v-model="datas.model.allowViewWrongAnswers" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-divider content-position="left">
                展示与说明
              </el-divider>
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="coverUrl" label="封面">
                    <UploadImage v-model="datas.model.coverUrl" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-form-item label="考试说明">
                <el-input v-model="datas.model.instructions" type="textarea" placeholder="2000字符内" :rows="3" />
              </el-form-item>
            </div>
          </div>
        </el-tab-pane>

        <!-- 高级设置（可默认） -->
        <el-tab-pane label="高级设置" name="advanced">
          <div class="tab-content content-form">
            <div class="form-wrapper" style="width:100%">
              <el-divider content-position="left">
                可见性与行为
              </el-divider>
              <el-row :gutter="20">
                <el-col :span="6">
                  <el-form-item prop="isFlexibleTime" label="随到随考">
                    <el-switch v-model="datas.model.isFlexibleTime" />
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="onlyVisibleOnExamDay" label="仅考试当天可见">
                    <el-switch v-model="datas.model.onlyVisibleOnExamDay" />
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="monitorWindowBlur" label="监控切屏">
                    <el-switch v-model="datas.model.monitorWindowBlur" />
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="showHelp" label="显示帮助">
                    <el-switch v-model="datas.model.showHelp" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="6">
                  <el-form-item prop="allowViewAnswer" label="允许查看答案">
                    <el-switch v-model="datas.model.allowViewAnswer" />
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="allowViewExplanation" label="允许查看解析">
                    <el-switch v-model="datas.model.allowViewExplanation" />
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="enableAutoOperationScore" label="实操自动评分">
                    <el-switch v-model="datas.model.enableAutoOperationScore" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-divider content-position="left">
                评卷时间
              </el-divider>
              <el-row :gutter="20">
                <el-col :span="6">
                  <el-form-item prop="isJudgeTimeRestricted" label="限制评卷时间">
                    <el-switch v-model="datas.model.isJudgeTimeRestricted" />
                  </el-form-item>
                </el-col>
                <el-col v-if="datas.model.isJudgeTimeRestricted" :span="18">
                  <el-form-item prop="judgeRange">
                    <template #label>
                      <span class="label-help">
                        <span>评卷时间范围</span>
                        <el-tooltip placement="top" effect="dark" content="仅当限制评卷时间时设置评卷起止时间范围。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-date-picker v-model="datas.judgeRange" type="datetimerange" start-placeholder="开始时间" end-placeholder="结束时间" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-divider content-position="left">
                中场休息
              </el-divider>
              <el-row :gutter="20">
                <el-col :span="6">
                  <el-form-item prop="hasHalftime" label="允许中场休息">
                    <el-switch v-model="datas.model.hasHalftime" />
                  </el-form-item>
                </el-col>
                <el-col v-if="datas.model.hasHalftime" :span="18">
                  <el-form-item prop="halftimeRange">
                    <template #label>
                      <span class="label-help">
                        <span>休息时间范围</span>
                        <el-tooltip placement="top" effect="dark" content="设置中场休息的起止时间范围，建议小于考试总时长。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-date-picker v-model="datas.halftimeRange" type="datetimerange" start-placeholder="开始时间" end-placeholder="结束时间" />
                  </el-form-item>
                </el-col>
              </el-row>
            </div>
          </div>
        </el-tab-pane>
      </FormBox>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="closeDialog">
            取 消
          </el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            确 认
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.label-help { display: inline-flex; align-items: center; gap: 6px; }
.qtip { color: var(--el-color-info); cursor: help; }
</style>
