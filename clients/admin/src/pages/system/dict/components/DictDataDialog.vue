<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { DictDataRow } from '../list.vue'
import type { DictDataDto, DictDataReqDto } from '@/api/generated/system'
import { ElMessage } from 'element-plus'
import { computed, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { DictApi } from '@/api/generated/system'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

/**
 * 字典数据新增/编辑弹窗（对接 DictApi；dataRows 仅用于编辑回显，保存走接口）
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
  'saved': [dto?: DictDataDto]
}>()

const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()
const formRef = ref<FormInstance | null>(null)
const submitting = ref(false)

const dictApi = createApi(DictApi)

const visible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const isEdit = computed(() => props.editId > 0)

/** 编辑时的源行（从当前页列表回显） */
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

/** 标签/值必填校验（同类型下唯一由后端兜底：重复时返回 400 提示） */
function validateRequired(tipKey: string) {
  return (_: unknown, val: string, callback: (err?: Error) => void) => {
    const kw = (val ?? '').trim()
    if (!kw) {
      callback(new Error(t(tipKey)))
      return
    }
    callback()
  }
}

const validateLabel = validateRequired('system.dict.validateDataLabel')
const validateValue = validateRequired('system.dict.validateDataValue')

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

function buildReq(): DictDataReqDto {
  return {
    typeCode: props.typeCode,
    label: model.label.trim(),
    value: model.value.trim(),
    sortOrder: model.sortOrder,
    isDefault: model.isDefault,
    isActive: model.status === 1,
    // 透传列表回显的 listClass（编辑时防止静默重置为 default，DictTag 颜色依赖该字段）
    listClass: model.listClass || 'default',
    description: model.description.trim() || undefined,
  }
}

async function submitForm() {
  if (submitting.value || !formRef.value)
    return
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid)
    return

  submitting.value = true
  try {
    const payload = buildReq()
    let saved: DictDataDto
    if (isEdit.value) {
      await dictApi.apiAdminSystemDictsDataIdPut(model.id, payload)
      saved = { ...payload, id: model.id }
    }
    else {
      const res = await dictApi.apiAdminSystemDictsDataPost(payload)
      saved = res.data
    }
    ElMessage.success(isEdit.value ? t('system.dict.saveSuccess') : t('system.dict.addSuccess'))
    visible.value = false
    emits('saved', saved)
  }
  catch {
    // 校验/重复等错误提示由 http 拦截器统一弹出
  }
  finally {
    submitting.value = false
  }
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
      <!-- 多语言边界提示：字典 label 存库即直显，不随语言切换 -->
      <el-alert :title="$t('system.dict.i18nTip')" type="info" :closable="false" show-icon class="dict-i18n-tip" />
    </el-form>
    <template #footer>
      <el-button @click="visible = false">
        {{ $t('common.cancel') }}
      </el-button>
      <el-button type="primary" :loading="submitting" @click="submitForm">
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

.dict-i18n-tip {
  margin-top: 2px;
}
</style>
