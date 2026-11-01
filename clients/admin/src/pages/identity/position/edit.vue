<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { PositionReqDto } from '@/api/generated/system'
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import { createApi } from '@/api/client-factory'
import { PositionApi } from '@/api/generated/system'
import PageForm from '@/components/layout/PageForm.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { DIALOG_WIDTH } from '@/constants/layout'

/** 补上 element-plus 全局属性类型（项目未引入 element-plus/global） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 岗位表表单模型：生成 DTO + 页面既有的 id 字段 */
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

const positionApi = createApi(PositionApi)

// ---------------------------------------------------------------------------
// ⚠️ 生成产物警告（必读）：
// 1. 本文件由 CodeGen 生成，属 CRUD 脚手架，复杂业务请手动补齐。
// 2. 下方所有 positionApi.xxx 调用均为【占位方法名】，需先运行
//    `pnpm gen:system`（刷新 generated 契约）后，对照实际方法名修正，否则编译报错/运行时报错。
// 3. 弹窗宽度、字段控件、校验规则按需调整。
// ---------------------------------------------------------------------------
// 岗位表 编辑弹窗（CodeGen 生成，对齐 openapi-client/edit.vue 形态）
// 替换规则：方法名形如 apiAdminIdentityPositionsIdGet / ...IdPut / ...Post。
// ---------------------------------------------------------------------------

const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const { formLabelWidth } = useFormLabelWidth()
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
    sortOrder: undefined,
    isActive: false,
  }
}

const datas = reactive<{
  loading: boolean
  model: PositionFormModel
  rules: FormRules
}>({
  loading: false,
  model: createDefaultModel(props.id),
  rules: {
    sortOrder: [
      { required: true, message: '显示排序不能为空', trigger: 'blur' },
    ],
    isActive: [
      { required: true, message: '状态不能为空', trigger: 'blur' },
    ],
  },
})

const dialogTitle = computed(() =>
  datas.model.id > 0 ? '编辑岗位表' : '新增岗位表',
)

const currentId = computed(() => props.id || 0)

// 加载详情
async function initData() {
  if (currentId.value) {
    datas.loading = true
    try {
      // 生成说明 >>> 对齐契约后改为：await positionApi.apiAdminIdentityPositionsIdGet(currentId.value)
      const res: any = await positionApi.apiAdminIdentityPositionsIdGet(currentId.value)
      datas.model = (res?.data ?? res) as unknown as PositionFormModel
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
      // 生成说明 >>> 对齐契约后改为：await positionApi.apiAdminIdentityPositionsIdPut(targetId, payload)
      await positionApi.apiAdminIdentityPositionsIdPut(targetId, payload)
    }
    else {
      // 生成说明 >>> 对齐契约后改为：await positionApi.apiAdminIdentityPositionsPost(payload)
      const res: any = await positionApi.apiAdminIdentityPositionsPost(payload)
      datas.model = (res?.data ?? res) as unknown as PositionFormModel
    }
    proxy.$message.success('保存成功')
    emits('saved', payload)
    closeDialog()
  }
  catch {
    // 错误处理由全局拦截器负责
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
        <el-form ref="formRef" :model="datas.model" :rules="datas.rules" :label-width="formLabelWidth" @submit.prevent>
          <div class="form-wrapper">
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item label="岗位名称" prop="name">
                  <el-input
                    v-model="datas.model.name"
                    placeholder="请输入岗位名称"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="岗位编码" prop="code">
                  <el-input
                    v-model="datas.model.code"
                    placeholder="请输入岗位编码"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="岗位描述" prop="description">
                  <el-input
                    v-model="datas.model.description"
                    type="textarea"
                    :rows="3"
                    placeholder="请输入岗位描述"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="显示排序" prop="sortOrder">
                  <el-input-number
                    v-model="datas.model.sortOrder"
                    :min="0"
                    :precision="0"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="状态" prop="isActive">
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
            取消
          </el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            确定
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
