<script setup>
import { computed, getCurrentInstance, reactive, ref, watch } from 'vue'

const props = defineProps({
  modelValue: { type: Object, default: () => ({}) },
  payload: { type: Object, default: () => ({}) },
  issues: { type: Array, default: () => [] },
})
const emits = defineEmits(['update:modelValue'])
const { proxy } = getCurrentInstance()
const formRef = ref(null)

const state = reactive({
  resultJson: '',
})

function formatJson(obj) {
  try {
    return JSON.stringify(obj, null, 2)
  }
  catch {
    return ''
  }
}

// 同步外部传入
function applyFromModel(v) {
  state.resultJson = formatJson(v || {})
}

watch(() => props.modelValue, v => applyFromModel(v), { immediate: true, deep: true })

const rules = computed(() => ({}))

// Exposed for parent (though we are readonly now)
async function validate() {
  return { valid: true, errors: [] }
}

function getData() {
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
      label-width="80px"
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
