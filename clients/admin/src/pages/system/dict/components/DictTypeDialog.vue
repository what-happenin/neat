<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { DictTypeRow } from '../list.vue'
import { ElMessage } from 'element-plus'
import { computed, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

/**
 * 字典类型新增/编辑弹窗（原型阶段：直接写回父层传入的 mock roles 数组）
 */
const props = withDefaults(defineProps<{
  modelValue?: boolean
  editId?: number
  types?: DictTypeRow[]
}>(), {
  modelValue: false,
  editId: 0,
  types: () => [],
})

const emits = defineEmits<{
  'update:modelValue': [val: boolean]
  'saved': []
}>()

const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()
const formRef = ref<FormInstance | null>(null)

const visible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const isEdit = computed(() => props.editId > 0)

/** 编辑时的源行（原型：从 mock roles 中取当前行数据回显） */
const editSource = computed<DictTypeRow | undefined>(
  () => props.types.find(x => x.id === props.editId),
)

const model = reactive<{ id: number, name: string, code: string, status: 0 | 1, description: string, sortOrder: number }>({
  id: 0,
  name: '',
  code: '',
  status: 1,
  description: '',
  sortOrder: 0,
})

const dialogTitle = computed(() =>
  isEdit.value ? t('system.dict.typeDialogEdit') : t('system.dict.typeDialogAdd'),
)

/** 编码唯一校验（新增时全局唯一；编辑时排除自身） */
function validateCode(_: unknown, value: string, callback: (err?: Error) => void) {
  const kw = (value ?? '').trim()
  if (!kw) {
    callback(new Error(t('system.dict.validateCode')))
    return
  }
  if (kw.length > 50) {
    callback(new Error(t('system.dict.typeCodeUniqueTip')))
    return
  }
  const dup = props.types.some(x => x.code === kw && x.id !== model.id)
  if (dup)
    callback(new Error(t('system.dict.typeCodeUniqueTip')))
  else
    callback()
}

const rules = computed(() => ({
  name: [{ required: true, message: t('system.dict.validateName'), trigger: 'blur' }],
  code: [{ required: true, message: t('system.dict.validateCode'), trigger: 'blur' }, { validator: validateCode, trigger: 'blur' }],
  sortOrder: [{ required: true, message: t('system.dict.validateSort'), trigger: 'change' }],
}))

function createDefault(): typeof model {
  return { id: 0, name: '', code: '', status: 1, description: '', sortOrder: 0 }
}

// 打开时初始化：编辑回显 / 新增默认
watch(() => props.modelValue, (vis) => {
  if (!vis)
    return
  const src = editSource.value
  if (isEdit.value && src) {
    Object.assign(model, {
      id: src.id,
      name: src.name,
      code: src.code,
      status: src.status,
      description: src.description || '',
      sortOrder: src.sortOrder,
    })
  }
  else {
    Object.assign(model, createDefault())
  }
})

async function submitForm() {
  if (!formRef.value)
    return
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid)
    return

  const nextId = isEdit.value
    ? model.id
    : Math.max(0, ...props.types.map(x => x.id)) + 1
  const payload: DictTypeRow = {
    id: nextId,
    name: model.name.trim(),
    code: model.code.trim(),
    status: model.status,
    description: model.description.trim() || undefined,
    sortOrder: model.sortOrder,
  }

  // 原型写回：编辑替换 / 新增追加
  const idx = props.types.findIndex(x => x.id === payload.id)
  if (idx >= 0)
    props.types.splice(idx, 1, payload)
  else
    props.types.push(payload)

  ElMessage.success(isEdit.value ? t('system.dict.saveSuccess') : t('system.dict.addSuccess'))
  visible.value = false
  emits('saved')
}
</script>

<template>
  <el-dialog
    v-model="visible"
    :title="dialogTitle"
    width="600px"
    append-to-body
    destroy-on-close
    top="18vh"
  >
    <el-form ref="formRef" :model="model" :rules="rules" :label-width="formLabelWidth" @submit.prevent>
      <el-form-item :label="$t('system.dict.fieldName')" prop="name">
        <el-input v-model="model.name" :placeholder="$t('system.dict.placeholderName')" maxlength="100" clearable />
      </el-form-item>
      <el-form-item :label="$t('system.dict.fieldCode')" prop="code">
        <el-input v-model="model.code" :placeholder="$t('system.dict.placeholderCode')" maxlength="50" clearable />
      </el-form-item>
      <el-form-item :label="$t('system.dict.fieldStatus')" prop="status">
        <el-radio-group v-model="model.status" class="dict-radio-inline">
          <el-radio :value="1">
            {{ $t('system.dict.statusEnable') }}
          </el-radio>
          <el-radio :value="0">
            {{ $t('system.dict.statusDisable') }}
          </el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item :label="$t('system.dict.fieldSort')" prop="sortOrder">
        <el-input-number v-model="model.sortOrder" :min="0" :max="9999" style="width: 100%" />
      </el-form-item>
      <el-form-item :label="$t('system.dict.fieldDescription')" prop="description">
        <el-input v-model="model.description" type="textarea" :rows="3" maxlength="200" :placeholder="$t('system.dict.placeholderDescription')" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="visible = false">
        {{ $t('common.cancel') }}
      </el-button>
      <el-button type="primary" @click="submitForm">
        {{ $t('common.save') }}
      </el-button>
    </template>
  </el-dialog>
</template>

<style scoped lang="scss">
// radio 组防压缩换行
.dict-radio-inline {
  display: inline-flex;
  flex-wrap: nowrap;
  white-space: nowrap;

  :deep(.el-radio) {
    margin-right: 16px;

    &:last-child {
      margin-right: 0;
    }
  }
}
</style>
