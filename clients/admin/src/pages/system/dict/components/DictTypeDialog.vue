<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { DictTypeRow } from '../list.vue'
import type { DictTypeDto, DictTypeReqDto } from '@/api/generated/system'
import { ElMessage } from 'element-plus'
import { computed, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { DictApi } from '@/api/generated/system'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

/**
 * 字典类型新增/编辑弹窗（对接 DictApi；types 仅用于编辑回显，保存走接口）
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
  'saved': [dto?: DictTypeDto]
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

/** 编码格式校验（唯一性由后端兜底：重复时返回 400 提示） */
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

function buildReq(): DictTypeReqDto {
  return {
    name: model.name.trim(),
    code: model.code.trim(),
    isActive: model.status === 1,
    sortOrder: model.sortOrder,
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
    let saved: DictTypeDto
    if (isEdit.value) {
      await dictApi.apiAdminSystemDictsTypesIdPut(model.id, payload)
      saved = { ...payload, id: model.id }
    }
    else {
      const res = await dictApi.apiAdminSystemDictsTypesPost(payload)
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
      <el-button type="primary" :loading="submitting" @click="submitForm">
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
