<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { PositionReqDto } from '@/api/generated/system'
import { computed, getCurrentInstance, nextTick, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { PositionApi } from '@/api/generated/system'
import PageForm from '@/components/layout/PageForm.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { DIALOG_WIDTH } from '@/constants/layout'

/** 补上 element-plus 的全局属性 $message 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 岗位表单模型：生成 DTO + 页面既有的 id 字段 */
type PositionFormModel = PositionReqDto & {
  id: number
}

const props = withDefaults(defineProps<{
  modelValue?: boolean
  asDialog?: boolean
  id?: number
}>(), {
  modelValue: false,
  asDialog: true,
  id: 0,
})

const emits = defineEmits<{
  'update:modelValue': [val: boolean]
  'saved': [payload: PositionFormModel]
  'closed': []
}>()

const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()
const positionApi = createApi(PositionApi)
const formRef = ref<FormInstance | null>(null)
const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

function createDefaultModel(id = 0): PositionFormModel {
  return {
    id,
    name: '',
    code: '',
    description: '',
    sortOrder: 0,
    isActive: true,
  }
}

const datas = reactive<{
  loading: boolean
  model: PositionFormModel
}>({
  loading: false,
  model: createDefaultModel(props.id),
})

// 规则依赖 i18n，用 computed 保持语言切换时自动刷新（对齐 role/edit.vue 写法）
const rules = computed(() => ({
  name: [
    { required: true, message: t('identity.position.validate.inputName'), trigger: 'blur' },
  ],
  code: [
    { required: true, message: t('identity.position.validate.inputCode'), trigger: 'blur' },
  ],
  sortOrder: [
    { required: true, message: t('identity.position.validate.inputSortOrder'), trigger: 'blur' },
  ],
}))

const dialogTitle = computed(() =>
  datas.model.id > 0 ? t('identity.position.editTitle') : t('identity.position.addTitle'),
)

const currentId = computed(() => props.id || 0)

// 加载详情
async function initData() {
  if (currentId.value) {
    datas.loading = true
    try {
      const res = await positionApi.apiAdminIdentityPositionsIdGet(currentId.value)
        .then(r => r.data as unknown as Partial<PositionFormModel>)
      Object.assign(datas.model, res)
    }
    finally {
      datas.loading = false
    }
  }
}

// 提交
async function submitForm() {
  if (!formRef.value)
    return
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid)
    return

  const payload = { ...datas.model }
  const isEdit = Boolean(currentId.value || (datas.model.id && datas.model.id > 0))
  const targetId = currentId.value || datas.model.id || 0

  datas.loading = true
  try {
    if (isEdit) {
      await positionApi.apiAdminIdentityPositionsIdPut(targetId, payload)
      proxy.$message.success(t('identity.position.tips.saveSuccess'))
    }
    else {
      await positionApi.apiAdminIdentityPositionsPost(payload)
      proxy.$message.success(t('identity.position.tips.addSuccess'))
    }
    emits('saved', payload)
    nextTick(() => {
      closeDialog()
    })
  }
  catch {
    // 错误处理由全局拦截器负责（含重复编码提示）
  }
  finally {
    datas.loading = false
  }
}

function closeDialog() {
  emits('update:modelValue', false)
}

function handleClosed() {
  emits('closed')
}

watch(() => [props.id, props.modelValue] as [number, boolean], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    datas.model = createDefaultModel(nid || 0)
    await initData()
  }
})

onMounted(async () => {
  if (!props.asDialog) {
    await initData()
  }
})
</script>

<template>
  <div class="dialog-box">
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      top="15vh"
      :width="DIALOG_WIDTH.lg"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <PageForm pure>
        <el-form ref="formRef" :model="datas.model" :rules="rules" :label-width="formLabelWidth" @submit.prevent>
          <div class="form-wrapper">
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item :label="$t('identity.position.name')" prop="name">
                  <el-input
                    v-model="datas.model.name"
                    :placeholder="$t('identity.position.namePlaceholder')"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item :label="$t('identity.position.code')" prop="code">
                  <el-input
                    v-model="datas.model.code"
                    :placeholder="$t('identity.position.codePlaceholder')"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item :label="$t('identity.position.description')" prop="description">
                  <el-input
                    v-model="datas.model.description"
                    type="textarea"
                    :rows="3"
                    :placeholder="$t('identity.position.descriptionPlaceholder')"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item :label="$t('identity.position.sortOrder')" prop="sortOrder">
                  <el-input-number
                    v-model="datas.model.sortOrder"
                    :min="0"
                    :max="9999"
                    :step="1"
                    :precision="0"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item :label="$t('identity.position.isActive')" prop="isActive">
                  <el-switch v-model="datas.model.isActive" :active-value="true" :inactive-value="false" />
                </el-form-item>
              </el-col>
            </el-row>
          </div>
        </el-form>
      </PageForm>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="closeDialog">
            {{ $t('common.cancel') }}
          </el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            {{ $t('common.save') }}
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

/* 抵消 el-row gutter 的负外边距，避免弹窗内出现横向滚动条（弹窗 body 无内边距） */
.form-wrapper {
  padding: 0 10px;
  box-sizing: border-box;
}
</style>
