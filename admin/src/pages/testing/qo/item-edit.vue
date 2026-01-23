<script setup>
import { computed, reactive, ref, watch } from 'vue'
import { difficultyOptions, questionTypeOptions } from './data.js'

const props = defineProps({
  modelValue: { type: Object, default: () => ({}) },
  issues: { type: Array, default: () => [] },
})
const emits = defineEmits(['update:modelValue'])
const minOptions = 2
const formRef = ref(null)

// 内部可编辑状态
const state = reactive({
  type: '单选',
  stem: '',
  options: ['选项A', '选项B', '选项C', '选项D'],
  answer: '', // 字符串，例如 "A" 或 "A,B"
  analysis: '',
  difficulty: '中等',
  knowledgePoints: '', // 用逗号拼接
  score: 5,
})

const knowledgePointsArr = ref([])
const issuesArr = ref([])
const issueInput = ref('')

// 单选/多选 UI 绑定
const answerSingle = computed({
  get: () => (state.answer ? state.answer.split(',')[0] : ''),
  set: (v) => { state.answer = v || '' },
})
const answerMulti = computed({
  get: () => (state.answer ? state.answer.split(',').filter(Boolean) : []),
  set: (arr) => { state.answer = (arr || []).filter(Boolean).join(',') },
})

const letter = idx => String.fromCharCode(65 + idx)

// 同步外部传入
function applyFromModel(v) {
  if (!v || typeof v !== 'object')
    return
  state.type = v.type || '单选'
  state.stem = v.stem || ''
  state.options = Array.isArray(v.options) && v.options.length ? [...v.options] : ['选项A', '选项B']
  state.answer = typeof v.answer === 'string' ? v.answer : ''
  state.analysis = v.analysis || ''
  state.difficulty = v.difficulty || '中等'
  state.knowledgePoints = v.knowledgePoints || ''
  knowledgePointsArr.value = state.knowledgePoints ? state.knowledgePoints.split(',').filter(Boolean) : []
  state.score = typeof v.score === 'number' ? v.score : 5
}

watch(() => props.modelValue, v => applyFromModel(v), { immediate: true, deep: true })
watch(knowledgePointsArr, (arr) => { state.knowledgePoints = (arr || []).join(',') }, { deep: true })
watch(state, () => { emits('update:modelValue', { ...state }) }, { deep: true })

watch(() => props.issues, (v) => { issuesArr.value = Array.isArray(v) ? [...v] : [] }, { immediate: true })

const rules = {
  type: [{ required: true, message: '请选择题型', trigger: 'change' }],
  stem: [{ required: true, message: '请输入题干', trigger: 'blur' }],
  answerSingle: [{ validator: (_, __, cb) => {
    if (state.type === '单选' && !answerSingle.value)
      return cb(new Error('请选择正确答案'))
    cb()
  }, trigger: 'change' }],
  answerMulti: [{ validator: (_, __, cb) => {
    if (state.type === '多选' && (!answerMulti.value || answerMulti.value.length === 0))
      return cb(new Error('请至少选择一个正确答案'))
    cb()
  }, trigger: 'change' }],
  difficulty: [{ required: true, message: '请选择难度', trigger: 'change' }],
  score: [{ required: true, message: '请输入分值', trigger: 'change' }, { type: 'number', min: 1, message: '分值需大于0', trigger: 'change' }],
}

// 选项操作
const addOption = () => state.options.push('')
function removeOption(idx) {
  if (state.options.length <= minOptions)
    return
  const removedLetter = letter(idx)
  state.options.splice(idx, 1)
  // 同步答案：移除已删除的选项字母
  if (state.answer) {
    const arr = state.answer.split(',').filter(Boolean)
    const mapped = arr.filter(ch => ch !== removedLetter)
    // 同时需要把后续索引的字母向前移动（A,B,C... 依据当前索引），为了简单，重算：
    // 找到现有选项对应的合法字母集合
    const validLetters = state.options.map((_, i) => letter(i))
    state.answer = mapped.filter(ch => validLetters.includes(ch)).join(',')
  }
}
function moveUp(idx) {
  if (idx === 0)
    return
  const tmp = state.options[idx - 1]
  state.options[idx - 1] = state.options[idx]
  state.options[idx] = tmp
  remapAnswer()
}
function moveDown(idx) {
  if (idx === state.options.length - 1)
    return
  const tmp = state.options[idx + 1]
  state.options[idx + 1] = state.options[idx]
  state.options[idx] = tmp
  remapAnswer()
}
function remapAnswer() {
  // 依据选项文本的位置重建答案字母
  if (!state.answer)
    return
  const currentLetters = state.options.map((_, i) => letter(i))
  const arr = state.answer.split(',').filter(Boolean)
  state.answer = arr.filter(ch => currentLetters.includes(ch)).join(',')
}

// Issues
function addIssue() {
  const v = (issueInput.value || '').trim()
  if (!v)
    return
  issuesArr.value.push(v)
  issueInput.value = ''
}
const removeIssue = i => issuesArr.value.splice(i, 1)

// 对外暴露方法
async function validate() {
  // 基础表单校验
  try { await formRef.value.validate() }
  catch { return { valid: false, errors: ['请完善必填项'] } }
  // 选项校验
  const trimmed = state.options.map(s => (s || '').trim())
  if (trimmed.length < minOptions)
    return { valid: false, errors: ['至少需要两个选项'] }
  if (trimmed.some(s => !s))
    return { valid: false, errors: ['选项内容不能为空'] }
  const uniq = new Set(trimmed)
  if (uniq.size !== trimmed.length)
    return { valid: false, errors: ['选项内容不能重复'] }
  // 答案校验与一致性
  const letters = state.type === '单选' ? (answerSingle.value ? [answerSingle.value] : []) : answerMulti.value
  if (!letters || letters.length === 0)
    return { valid: false, errors: ['请设置答案'] }
  const validLetters = state.options.map((_, i) => letter(i))
  if (!letters.every(ch => validLetters.includes(ch)))
    return { valid: false, errors: ['答案与选项不一致'] }
  return { valid: true, errors: [] }
}

function getData() {
  const q = { ...state }
  q.options = [...state.options]
  q.knowledgePoints = (knowledgePointsArr.value || []).join(',')
  return {
    question: q,
    issues: [...issuesArr.value],
  }
}

defineExpose({ validate, getData })
</script>

<template>
  <div class="question-form">
    <el-form ref="formRef" :model="state" :rules="rules" label-width="100px" status-icon>
      <el-form-item label="题型" prop="type">
        <el-select v-model="state.type" placeholder="请选择题型" class="w-240">
          <el-option v-for="opt in questionTypeOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
        </el-select>
      </el-form-item>

      <el-form-item label="题干" prop="stem">
        <el-input v-model="state.stem" type="textarea" :rows="3" placeholder="请输入题目内容" />
      </el-form-item>

      <el-form-item v-if="state.type === '单选' || state.type === '多选'" label="选项" required>
        <div class="options-list">
          <div v-for="(opt, idx) in state.options" :key="idx" class="option-item">
            <span class="opt-label">{{ letter(idx) }}.</span>
            <el-input v-model="state.options[idx]" placeholder="请输入选项内容" class="opt-input" />
            <el-button text type="danger" :disabled="state.options.length <= minOptions" @click="removeOption(idx)">
              删除
            </el-button>
            <el-button text :disabled="idx === 0" @click="moveUp(idx)">
              上移
            </el-button>
            <el-button text :disabled="idx === state.options.length - 1" @click="moveDown(idx)">
              下移
            </el-button>
          </div>
          <el-button class="mt-6" type="primary" link @click="addOption">
            + 添加选项
          </el-button>
        </div>
      </el-form-item>

      <el-form-item v-if="state.type === '单选'" label="答案" prop="answerSingle">
        <el-radio-group v-model="answerSingle">
          <el-radio v-for="(opt, idx) in state.options" :key="idx" :label="letter(idx)">
            {{ letter(idx) }}
          </el-radio>
        </el-radio-group>
      </el-form-item>

      <el-form-item v-else-if="state.type === '多选'" label="答案" prop="answerMulti">
        <el-checkbox-group v-model="answerMulti">
          <el-checkbox v-for="(opt, idx) in state.options" :key="idx" :label="letter(idx)">
            {{ letter(idx) }}
          </el-checkbox>
        </el-checkbox-group>
      </el-form-item>

      <el-form-item v-else-if="state.type === '判断'" label="答案" prop="answerJudge">
        <el-radio-group v-model="answerJudge">
          <el-radio label="对">
            对
          </el-radio>
          <el-radio label="错">
            错
          </el-radio>
        </el-radio-group>
      </el-form-item>

      <el-form-item v-else label="答案" prop="answerText">
        <el-input v-model="answerText" type="textarea" :rows="2" placeholder="请输入答案" />
      </el-form-item>

      <el-form-item label="难度" prop="difficulty">
        <el-select v-model="state.difficulty" placeholder="请选择难度" class="w-240">
          <el-option v-for="opt in difficultyOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
        </el-select>
      </el-form-item>

      <el-form-item label="分值" prop="score">
        <el-input-number v-model="state.score" :min="1" :max="100" />
      </el-form-item>

      <el-form-item label="知识点">
        <el-select
          v-model="knowledgePointsArr"
          class="w-480"
          multiple
          allow-create
          filterable
          default-first-option
          placeholder="输入后回车添加"
        />
      </el-form-item>

      <el-form-item label="解析">
        <el-input v-model="state.analysis" type="textarea" :rows="4" placeholder="请输入解析（可选）" />
      </el-form-item>

      <el-form-item label="问题提示">
        <div class="issues-box">
          <el-tag
            v-for="(iss, i) in issuesArr"
            :key="i"
            class="mr-6 mb-6"
            type="warning"
            closable
            @close="removeIssue(i)"
          >
            {{ iss }}
          </el-tag>
          <el-input v-model="issueInput" class="w-240 mr-6" placeholder="输入后回车新增" @keyup.enter.native="addIssue" />
          <el-button @click="addIssue">
            添加
          </el-button>
        </div>
      </el-form-item>
    </el-form>
  </div>
</template>

<style scoped>
.w-240{width:240px}
.w-480{width:480px}
.mt-6{margin-top:6px}
.mr-6{margin-right:6px}
.mb-6{margin-bottom:6px}
.question-form{padding:4px 2px}
.options-list{display:flex;flex-direction:column;gap:6px}
.option-item{display:flex;align-items:center;gap:8px}
.opt-label{width:24px;color:#909399}
.opt-input{flex:1;min-width:600px}
.issues-box{display:flex;align-items:center;flex-wrap:wrap}
</style>
