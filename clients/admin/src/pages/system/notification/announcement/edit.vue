<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { AnnouncementScope, AnnouncementStatus } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, nextTick, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { AnnouncementApi } from '@/api/generated/system'
import ScopeSelector from '@/components/control/ScopeSelector.vue'
import PageForm from '@/components/layout/PageForm.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { DIALOG_WIDTH } from '@/constants/layout'

/** 补上 element-plus 的全局属性 $message 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 公告编辑表单模型（对齐 AnnouncementReqDto，id/status 为页面内部字段） */
interface AnnouncementFormModel {
  id: number
  title: string
  content: string
  scope: AnnouncementScope
  scopeValue: string
  status: AnnouncementStatus
  expireTime: string | null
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
const announcementApi = createApi(AnnouncementApi)
const editFormRef = ref<FormInstance>()

// 工厂方法：创建默认实体模型（新增默认草稿，是否发布由列表页"发布"按钮控制）
function createDefaultModel(id = 0): AnnouncementFormModel {
  return {
    id,
    title: '',
    content: '',
    scope: 0 as AnnouncementScope,
    scopeValue: '',
    status: 0 as AnnouncementStatus,
    expireTime: null,
  }
}

// 定义页面属性
const datas = reactive({
  loading: false,
  model: createDefaultModel(props.id),
  rules: computed(() => ({
    title: [{ required: true, message: t('notification.announcement.tips.inputTitle'), trigger: 'blur' }],
    content: [{ required: true, message: t('notification.announcement.tips.inputContent'), trigger: 'blur' }],
    scope: [{ required: true, message: t('notification.announcement.tips.selectScope'), trigger: 'change' }],
  })),
})

/** 是否展示范围值输入：仅"指定部门/指定角色"时需要 */
const showScopeValue = computed(() => datas.model.scope === 1 || datas.model.scope === 2)

/** 范围选择器模式：1 指定部门 → 部门树；2 指定角色 → 角色列表 */
const scopeMode = computed<'department' | 'role'>(() => (datas.model.scope === 2 ? 'role' : 'department'))

const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const dialogTitle = computed(() => datas.model.id > 0 ? t('notification.announcement.editTitle') : t('notification.announcement.addTitle'))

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
      // 生成客户端把返回体标注为 void，运行期实际为公告对象，按运行期形状收窄（不改运行期值）
      const res = await announcementApi.apiAdminNotificationAnnouncementsIdGet(datas.model.id)
        .then(r => r.data as unknown as Partial<AnnouncementFormModel>)
      Object.assign(datas.model, res)
      datas.model.scopeValue = (res.scopeValue as string | null | undefined) ?? ''
      datas.model.expireTime = (res.expireTime as string | null | undefined) ?? null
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
      await announcementApi.apiAdminNotificationAnnouncementsIdPut(datas.model.id, datas.model)
      proxy.$message.success(t('common.saveSuccess'))
    }
    else {
      await announcementApi.apiAdminNotificationAnnouncementsPost(datas.model)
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
                <el-form-item prop="title" :label="$t('notification.announcement.titleLabel')">
                  <el-input v-model="datas.model.title" maxlength="200" :placeholder="$t('notification.announcement.tips.inputTitle')" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="scope">
                  <template #label>
                    <span class="label-help">
                      <span>{{ $t('notification.announcement.scope') }}</span>
                      <el-tooltip placement="top" effect="dark" :content="$t('notification.announcement.help.scope')">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-select v-model="datas.model.scope" style="width: 100%">
                    <el-option :label="$t('notification.announcement.scopeAll')" :value="0" />
                    <el-option :label="$t('notification.announcement.scopeDepartment')" :value="1" />
                    <el-option :label="$t('notification.announcement.scopeRole')" :value="2" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item v-if="showScopeValue" prop="scopeValue">
              <template #label>
                <span class="label-help">
                  <span>{{ $t('notification.announcement.scopeValue') }}</span>
                  <el-tooltip placement="top" effect="dark" :content="$t('notification.announcement.help.scopeValue')">
                    <el-icon class="qtip"><QuestionFilled /></el-icon>
                  </el-tooltip>
                </span>
              </template>
              <ScopeSelector v-model="datas.model.scopeValue" :mode="scopeMode" />
            </el-form-item>

            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="expireTime">
                  <template #label>
                    <span class="label-help">
                      <span>{{ $t('notification.announcement.expireTime') }}</span>
                      <el-tooltip placement="top" effect="dark" :content="$t('notification.announcement.help.expireTime')">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-date-picker
                    v-model="datas.model.expireTime"
                    type="datetime"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    :placeholder="$t('notification.announcement.tips.selectTime')"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item prop="content" :label="$t('notification.announcement.content')">
              <el-input v-model="datas.model.content" type="textarea" :rows="6" :placeholder="$t('notification.announcement.tips.inputContent')" />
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
