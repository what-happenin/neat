<script setup lang="ts">
import type { FormRules } from 'element-plus'
import { computed, reactive, ref, watch } from 'vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

/** 题目 JSON 模型 */
type QuestionModel = Record<string, unknown>

/** 提交数据 */
interface QuestionFormData {
  question: Record<string, unknown>
  issues: unknown[]
}

/** 校验结果 */
interface ValidateResult {
  valid: boolean
  errors: string[]
}

const props = withDefaults(defineProps<{
  modelValue?: QuestionModel
  payload?: Record<string, unknown>
  issues?: unknown[]
}>(), {
  modelValue: () => ({}),
  payload: () => ({}),
  issues: () => [],
})
defineEmits<{
  'update:modelValue': [val: QuestionModel]
}>()
const formRef = ref()
const { formLabelWidth } = useFormLabelWidth()

const state = reactive<{
  resultJson: string
}>({
  resultJson: '',
})

function formatJson(obj: unknown) {
  try {
    return JSON.stringify(obj, null, 2)
  }
  catch {
    return ''
  }
}

// 同步外部传入
function applyFromModel(v: QuestionModel) {
  state.resultJson = formatJson(v || {})
}

watch(() => props.modelValue, v => applyFromModel(v), { immediate: true, deep: true })

const rules = computed<FormRules>(() => ({}))

// Exposed for parent (though we are readonly now)
async function validate(): Promise<ValidateResult> {
  return { valid: true, errors: [] }
}

function getData(): QuestionFormData {
  return {
    question: {},
    issues: [],
  }
}

defineExpose({ validate, getData })
</script>

<template>
  <div class="question-form">
    <el-form
      ref="formRef"
      :model="state"
      :rules="rules"
      :label-width="formLabelWidth"
      status-icon
      class="form-grid"
    >
      <div class="form-col">
        <div class="form-label">
          {{ $t('jobs.item.payload') }}
        </div>
        <el-input
          type="textarea"
          :model-value="formatJson(props.payload)"
          :rows="20"
          disabled
          readonly
          resize="none"
        />
      </div>

      <div class="form-col">
        <div class="form-label">
          {{ $t('jobs.item.result') }}
        </div>
        <el-input
          type="textarea"
          :model-value="state.resultJson"
          :rows="20"
          disabled
          readonly
          resize="none"
        />
      </div>
    </el-form>
  </div>
</template>

<style scoped>
.question-form { padding: 0; }
.form-grid { display: flex; gap: 20px; }
.form-col { flex: 1; display: flex; flex-direction: column; }
.form-label { font-weight: bold; margin-bottom: 8px; color: var(--el-text-color-regular); }
</style>
