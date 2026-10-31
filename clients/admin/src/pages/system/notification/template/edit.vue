<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { NotifyTemplateType } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, nextTick, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { NotifyTemplateApi } from '@/api/generated/system'
import PageForm from '@/components/layout/PageForm.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { DIALOG_WIDTH } from '@/constants/layout'

/** 补上 element-plus 的全局属性 $message 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 模板编辑表单模型（对齐 NotifyTemplateReqDto，id 为页面内部字段） */
interface TemplateFormModel {
  id: number
  type: NotifyTemplateType
  callIndex: string
  title: string
  content: string
  isSystem: number
  remark: string
}

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
// 获取全局属性
const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()
const notifyTemplateApi = createApi(NotifyTemplateApi)
const editFormRef = ref<FormInstance>()

// 工厂方法：创建默认实体模型
function createDefaultModel(id = 0): TemplateFormModel {
  return {
    id,
    type: 1 as NotifyTemplateType,
    callIndex: '',
    title: '',
    content: '',
    isSystem: 0,
    remark: '',
  }
}

// 定义页面属性
const datas = reactive({
  loading: false,
  model: createDefaultModel(props.id),
  rules: computed(() => ({
    type: [{ required: true, message: t('notification.template.tips.selectType'), trigger: 'change' }],
    callIndex: [{ required: true, message: t('notification.template.tips.inputCallIndex'), trigger: 'blur' }],
    title: [{ required: true, message: t('notification.template.tips.inputTitle'), trigger: 'blur' }],
    content: [{ required: true, message: t('notification.template.tips.inputContent'), trigger: 'blur' }],
  })),
})

const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const dialogTitle = computed(() => datas.model.id > 0 ? t('notification.template.editTitle') : t('notification.template.addTitle'))

// Watch for dialog open to init data
watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    datas.model = createDefaultModel((nid as number) || 0)
    await initData()
  }
})

// 初始化
async function initData() {
  if (datas.model.id > 0) {
    datas.loading = true
    try {
      // 生成客户端把返回体标注为 void，运行期实际为模板对象，按运行期形状收窄（不改运行期值）
      const res = await notifyTemplateApi.apiAdminNotificationTemplatesIdGet(datas.model.id)
        .then(r => r.data as unknown as Partial<TemplateFormModel>)
      Object.assign(datas.model, res)
    }
    finally {
      datas.loading = false
    }
  }
}

function closeDialog() {
  dialogVisible.value = false
  emits('closed')
}

function handleClosed() {
  emits('closed')
}

// 提交表单
async function submitForm() {
  if (!editFormRef.value)
    return

  const valid = await editFormRef.value.validate().catch(() => false)
  if (!valid)
    return

  datas.loading = true
  try {
    if (datas.model.id > 0) {
      // 表单模型含 id 额外字段，与生成 DTO 形状兼容（多余字段不影响发送内容）
      await notifyTemplateApi.apiAdminNotificationTemplatesIdPut(datas.model.id, datas.model)
      proxy.$message.success(t('common.saveSuccess'))
    }
    else {
      await notifyTemplateApi.apiAdminNotificationTemplatesPost(datas.model)
      proxy.$message.success(t('common.saveSuccess'))
    }
    emits('saved')
    nextTick(() => {
      closeDialog()
    })
  }
  catch {
    // Error handled by global interceptor
  }
  finally {
    datas.loading = false
  }
}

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
      :width="DIALOG_WIDTH.lg"
      top="15vh"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <PageForm pure>
        <el-form ref="editFormRef" :model="datas.model" :rules="datas.rules" :label-width="formLabelWidth" @submit.prevent>
          <div class="form-wrapper">
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="type" :label="$t('notification.template.type')">
                  <template #label>
                    <span class="label-help">
                      <span>{{ $t('notification.template.type') }}</span>
                      <el-tooltip placement="top" effect="dark" :content="$t('notification.template.help.type')">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-select v-model="datas.model.type" :disabled="datas.model.id > 0" style="width: 100%">
                    <el-option :label="$t('notification.template.typeEmail')" :value="1" />
                    <el-option :label="$t('notification.template.typeSms')" :value="2" />
                    <el-option :label="$t('notification.template.typeWeChat')" :value="3" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="callIndex" :label="$t('notification.template.callIndex')">
                  <template #label>
                    <span class="label-help">
                      <span>{{ $t('notification.template.callIndex') }}</span>
                      <el-tooltip placement="top" effect="dark" :content="$t('notification.template.help.callIndex')">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-input v-model="datas.model.callIndex" maxlength="128" :placeholder="$t('notification.template.tips.inputCallIndex')" />
                </el-form-item>
              </el-col>
            </el-row>

            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="title" :label="$t('notification.template.titleLabel')">
                  <el-input v-model="datas.model.title" maxlength="256" :placeholder="$t('notification.template.tips.inputTitle')" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="isSystem" :label="$t('notification.template.isSystem')">
                  <!-- 系统模板由后端内置，编辑时锁定避免改坏 -->
                  <el-switch v-model="datas.model.isSystem" :active-value="1" :inactive-value="0" :disabled="datas.model.id > 0" />
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item prop="content" :label="$t('notification.template.content')">
              <template #label>
                <span class="label-help">
                  <span>{{ $t('notification.template.content') }}</span>
                  <el-tooltip placement="top" effect="dark" :content="$t('notification.template.help.content')">
                    <el-icon class="qtip"><QuestionFilled /></el-icon>
                  </el-tooltip>
                </span>
              </template>
              <el-input v-model="datas.model.content" type="textarea" :rows="6" :placeholder="$t('notification.template.tips.inputContent')" />
            </el-form-item>

            <el-form-item prop="remark" :label="$t('notification.template.remark')">
              <el-input v-model="datas.model.remark" type="textarea" :rows="2" maxlength="512" :placeholder="$t('notification.template.tips.inputRemark')" />
            </el-form-item>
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
