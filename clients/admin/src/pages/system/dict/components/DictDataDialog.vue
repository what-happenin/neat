<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { DictDataRow } from '../list.vue'
import { ElMessage } from 'element-plus'
import { computed, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

/**
 * 字典数据新增/编辑弹窗（原型阶段：直接写回父层传入的 mock data 数组）
 */
const props = withDefaults(defineProps<{
  modelValue?: boolean
  editId?: number
  typeCode?: string
  dataRows?: DictDataRow[]
}>(), {
  modelValue: false,
  editId: 0,
  typeCode: '',
  dataRows: () => [],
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

/** 编辑时的源行（原型：从 mock data 中取当前行数据回显） */
const editSource = computed<DictDataRow | undefined>(
  () => props.dataRows.find(x => x.id === props.editId),
)

const model = reactive<{
  id: number
  label: string
  value: string
  sortOrder: number
  isDefault: boolean
  status: 0 | 1
  description: string
  listClass: string
}>({
  id: 0,
  label: '',
  value: '',
  sortOrder: 0,
  isDefault: false,
  status: 1,
  description: '',
  listClass: 'default',
})

const dialogTitle = computed(() =>
  isEdit.value ? t('system.dict.dataDialogEdit') : t('system.dict.dataDialogAdd'),
)

/** 值唯一校验：同一类型下 label 与 value 各自唯一（编辑时排除自身） */
function validateLabel(_: unknown, val: string, callback: (err?: Error) => void) {
  const kw = (val ?? '').trim()
  if (!kw) {
    callback(new Error(t('system.dict.validateDataLabel')))
    return
  }
  const dup = props.dataRows.some(x => x.typeCode === props.typeCode && x.label === kw && x.id !== model.id)
  if (dup)
    callback(new Error(t('system.dict.typeCodeUniqueTip')))
  else
    callback()
}

function validateValue(_: unknown, val: string, callback: (err?: Error) => void) {
  const kw = (val ?? '').trim()
  if (!kw) {
    callback(new Error(t('system.dict.validateDataValue')))
    return
  }
  const dup = props.dataRows.some(x => x.typeCode === props.typeCode && x.value === kw && x.id !== model.id)
  if (dup)
    callback(new Error(t('system.dict.typeCodeUniqueTip')))
  else
    callback()
}

const rules = computed(() => ({
  label: [{ required: true, message: t('system.dict.validateDataLabel'), trigger: 'blur' }, { validator: validateLabel, trigger: 'blur' }],
  value: [{ required: true, message: t('system.dict.validateDataValue'), trigger: 'blur' }, { validator: validateValue, trigger: 'blur' }],
  sortOrder: [{ required: true, message: t('system.dict.validateSort'), trigger: 'change' }],
}))

function createDefault(): typeof model {
  return {
    id: 0,
    label: '',
    value: '',
    sortOrder: 0,
    isDefault: false,
    status: 1,
    description: '',
    listClass: 'default',
  }
}

// 打开时初始化：编辑回显 / 新增默认
watch(() => props.modelValue, (vis) => {
  if (!vis)
    return
  const src = editSource.value
  if (isEdit.value && src) {
    Object.assign(model, {
      id: src.id,
      label: src.label,
      value: src.value,
      sortOrder: src.sortOrder,
      isDefault: src.isDefault,
      status: src.status,
      description: src.description || '',
      listClass: src.listClass || 'default',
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
    : Math.max(0, ...props.dataRows.map(x => x.id)) + 1
  const payload: DictDataRow = {
    id: nextId,
    typeCode: props.typeCode,
    label: model.label.trim(),
    value: model.value.trim(),
    sortOrder: model.sortOrder,
    isDefault: model.isDefault,
    status: model.status,
    description: model.description.trim() || undefined,
    listClass: model.listClass,
  }

  // 原型写回：编辑替换 / 新增追加
  const idx = props.dataRows.findIndex(x => x.id === payload.id)
  if (idx >= 0)
    props.dataRows.splice(idx, 1, payload)
  else
    props.dataRows.push(payload)

  ElMessage.success(isEdit.value ? t('system.dict.saveSuccess') : t('system.dict.addSuccess'))
  visible.value = false
  emits('saved')
}
</script>

<template>
  <el-dialog
    v-model="visible"
    :title="dialogTitle"
    width="640px"
    append-to-body
    destroy-on-close
    top="18vh"
  >
    <el-form ref="formRef" :model="model" :rules="rules" :label-width="formLabelWidth" @submit.prevent>
      <el-form-item :label="$t('system.dict.fieldDataLabel')" prop="label">
        <el-input v-model="model.label" :placeholder="$t('system.dict.placeholderDataLabel')" maxlength="100" clearable />
      </el-form-item>
      <el-form-item :label="$t('system.dict.fieldDataValue')" prop="value">
        <el-input v-model="model.value" :placeholder="$t('system.dict.placeholderDataValue')" maxlength="100" clearable />
      </el-form-item>
      <el-row :gutter="16">
        <el-col :span="12">
          <el-form-item :label="$t('system.dict.fieldSort')" prop="sortOrder">
            <el-input-number v-model="model.sortOrder" :min="0" :max="9999" style="width: 100%" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item :label="$t('system.dict.fieldIsDefault')" prop="isDefault">
            <el-radio-group v-model="model.isDefault" class="dict-radio-inline">
              <el-radio :value="true">
                {{ $t('system.dict.isDefaultYes') }}
              </el-radio>
              <el-radio :value="false">
                {{ $t('system.dict.isDefaultNo') }}
              </el-radio>
            </el-radio-group>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item :label="$t('system.dict.fieldStatus')" prop="status">
        <el-radio-group v-model="model.status">
          <el-radio :value="1">
            {{ $t('system.dict.statusEnable') }}
          </el-radio>
          <el-radio :value="0">
            {{ $t('system.dict.statusDisable') }}
          </el-radio>
        </el-radio-group>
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
// 「是否默认」radio 组：列内防压缩换行，强制 single-line
.dict-radio-inline {
  display: inline-flex;
  flex-wrap: nowrap;
  white-space: nowrap;
  width: 100%;

  :deep(.el-radio) {
    margin-right: 16px;

    &:last-child {
      margin-right: 0;
    }
  }
}
</style>
