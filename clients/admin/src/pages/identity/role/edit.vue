<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, nextTick, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { RoleApi } from '@/api/generated/system'
import PageForm from '@/components/layout/PageForm.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { DIALOG_WIDTH } from '@/constants/layout'

/** 补上 element-plus 的全局属性 $message 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 角色编辑表单模型 */
interface RoleFormModel {
  id: number
  name: string
  title: string
  sortOrder: number
  isActive: boolean
  description: string
  isSystem: number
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
const roleApi = createApi(RoleApi)
const editFormRef = ref<FormInstance>()

// 工厂方法：创建默认实体模型
function createDefaultModel(id = 0): RoleFormModel {
  return {
    id,
    name: '',
    title: '',
    sortOrder: 100,
    isActive: true,
    description: '',
    isSystem: 0,
  }
}

// 定义页面属性
const datas = reactive({
  loading: false,
  model: createDefaultModel(props.id),
  rules: computed(() => ({
    name: [{ required: true, message: t('identity.role.tips.inputName'), trigger: 'blur' }],
    title: [{ required: true, message: t('identity.role.tips.inputDisplayName'), trigger: 'blur' }],
  })),
})

const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const dialogTitle = computed(() => datas.model.id > 0 ? t('identity.role.editTitle') : t('identity.role.addTitle'))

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
      // 生成客户端把返回体标注为 void，运行期实际为角色对象，按运行期形状收窄（不改运行期值）
      const res = await roleApi.apiAdminIdentityRolesIdGet(datas.model.id)
        .then(r => r.data as unknown as Partial<RoleFormModel>)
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
      await roleApi.apiAdminIdentityRolesIdPut(datas.model.id, datas.model)
      proxy.$message.success(t('identity.role.tips.saveSuccess'))
    }
    else {
      await roleApi.apiAdminIdentityRolesPost(datas.model)
      proxy.$message.success(t('identity.role.tips.addSuccess'))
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
                <el-form-item prop="name">
                  <template #label>
                    <span class="label-help">
                      <span>{{ $t('identity.role.name') }}</span>
                      <el-tooltip placement="top" effect="dark" :content="$t('identity.role.namePlaceholder')">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-input v-model="datas.model.name" :placeholder="$t('identity.role.namePlaceholder')" :disabled="datas.model.isSystem === 1" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="title" :label="$t('identity.role.displayName')">
                  <el-input v-model="datas.model.title" :placeholder="$t('identity.role.displayNamePlaceholder')" :disabled="datas.model.isSystem === 1" />
                </el-form-item>
              </el-col>
            </el-row>

            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="isActive" :label="$t('identity.role.isActive')">
                  <el-switch v-model="datas.model.isActive" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="sortOrder" :label="$t('identity.role.sortOrder')">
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
            </el-row>

            <el-form-item prop="description" :label="$t('identity.role.description')">
              <el-input v-model="datas.model.description" type="textarea" :rows="3" :placeholder="$t('identity.role.descriptionPlaceholder')" />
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
