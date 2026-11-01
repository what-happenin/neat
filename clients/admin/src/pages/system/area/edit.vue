<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { ComponentPublicInstance, PropType } from 'vue'
import type { AreasEditDto } from '@/api/generated/system'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import { computed, getCurrentInstance, nextTick, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { AreaApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageForm from '@/components/layout/PageForm.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { DIALOG_WIDTH } from '@/constants/layout'

/** 补上 element-plus 的全局属性 $message 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 地区编辑表单模型：与后端 AreasEditDto 对齐，额外带 id 与父级名称回显 */
interface AreaFormModel {
  id: number
  parentId: number | null // 0/空 = 顶级
  name: string
  code: string
  sortOrder: number
  isActive: boolean
  description: string
  /** 祖先链名称（后端按 Path 返回，从顶级到直接父级），用于拼完整路径回显 */
  parentNames?: string[]
}

/*
  组件：地区编辑（弹窗）
  规范：与组织/角色编辑一致——PageForm(pure) 直挂、DIALOG_WIDTH.md（720px，父级下拉回显完整路径可考虑 lg）。
  改隶：父级可修改（去掉 disabled），后端级联重算后代 Level/Path，前端仅用 disabled-id 拦自环。
*/
const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
  // 新增子级时由父页传入；null 表示顶级/未指定
  parentId: { type: [Number, String] as PropType<number | string | null>, default: null },
  // 父级名称回显（lazy 模式数据未全量加载，由父页提供文案；编辑时父页可能拿不到，会走接口补偿）
  parentLabel: { type: String, default: '' },
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()
const editFormRef = ref<FormInstance>()
const areaApi = createApi(AreaApi)

const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const currentId = computed(() => props.id || 0)
const dialogTitle = computed(() => (currentId.value > 0 ? t('system.area.dialog.edit') : t('system.area.dialog.add')))

// 默认模型
function createDefaultModel(id = 0, parentId: number | null = null): AreaFormModel {
  return {
    id,
    parentId: parentId || 0,
    name: '',
    code: '',
    sortOrder: 99,
    isActive: true,
    description: '',
  }
}

const datas = reactive<{
  loading: boolean
  model: AreaFormModel
  parentPath: string // 编辑时父级全路径回显（如 浙江省 / 杭州市）
  rules: FormRules
}>({
  loading: false,
  model: createDefaultModel(),
  parentPath: '',
  rules: {
    name: [{ required: true, message: t('system.area.validate.nameRequired'), trigger: 'blur' }],
    code: [
      { pattern: /^(\d{2}|\d{4}|\d{6}|\d{9}|\d{12})$/, message: t('system.area.validate.codePattern'), trigger: 'blur' },
    ],
  },
})

// 按级懒加载父级候选树：el-tree root 加载顶级（省份）；展开时按 node.data.id 拉取子级
async function loadParentAreas(node: unknown, resolve: (children: DropdownSelectNode[]) => void) {
  const treeNode = node as { level: number, data?: DropdownSelectNode } | null
  try {
    const parentId = !treeNode || treeNode.level === 0 ? 0 : Number(treeNode.data?.id ?? 0)
    const res = await areaApi.apiAdminSystemAreasViewTopGet(parentId)
    resolve((res.data as unknown as DropdownSelectNode[]) || [])
  }
  catch {
    resolve([])
  }
}

// 祖先链拼完整路径：后端 parentNames 为「从顶级到直接父级」，拿不到时退回调用方给的文案
function buildParentPath(names?: string[], fallback = ''): string {
  return names && names.length > 0 ? names.join(' / ') : fallback
}

// 新增子级时父级已确定：取一次父级详情，用「父级的祖先链 + 父级自身」拼出完整路径
async function resolveParentPathAsync(parentId: number, fallback = ''): Promise<string> {
  if (parentId <= 0) {
    return fallback
  }
  try {
    const parent = await areaApi.apiAdminSystemAreasAreaIdGet(parentId)
      .then(r => r.data as unknown as { name?: string, parentNames?: string[] })
    const chain = [...(parent?.parentNames || []), parent?.name || ''].filter(Boolean)
    return chain.length > 0 ? chain.join(' / ') : fallback
  }
  catch {
    return fallback
  }
}

// 初始化弹窗内容
async function initData() {
  if (currentId.value > 0) {
    datas.loading = true
    try {
      const res = await areaApi.apiAdminSystemAreasAreaIdGet(currentId.value)
        .then(r => r.data as unknown as AreaFormModel)
      datas.model = { ...res, parentId: res.parentId || 0 }
      // 父级回显：直接用后端返回的祖先链拼「省 / 市 / 区」完整路径，不再逐级反查父级
      datas.parentPath = buildParentPath(res.parentNames, props.parentLabel)
    }
    finally {
      datas.loading = false
    }
  }
  else {
    const pid = props.parentId ? Number(props.parentId) : 0
    datas.model = createDefaultModel(0, pid)
    // 新增子级：父页只拿得到父级名称，这里补一次详情以拼出完整路径
    datas.parentPath = await resolveParentPathAsync(pid, props.parentLabel)
  }
}

watch(() => [props.id, props.modelValue], async ([, vis]) => {
  if (props.asDialog && vis) {
    await initData()
  }
})

onMounted(async () => {
  if (!props.asDialog) {
    await initData()
  }
})

function closeDialog() {
  dialogVisible.value = false
  emits('closed')
}

function handleClosed() {
  emits('closed')
}

async function submitForm() {
  const valid = await editFormRef.value!.validate().catch(() => false)
  if (!valid)
    return

  datas.loading = true
  try {
    // 表单模型与生成 DTO 形状一致（isActive/description 为后端新增字段，生成产物更新后对齐，断言仅用于通过类型检查）
    const payload = {
      parentId: datas.model.parentId || 0,
      name: datas.model.name,
      code: datas.model.code || undefined,
      sortOrder: datas.model.sortOrder,
      isActive: datas.model.isActive,
      description: datas.model.description || undefined,
    } as unknown as AreasEditDto
    if (currentId.value > 0) {
      await areaApi.apiAdminSystemAreasAreaIdPut(currentId.value, payload)
      proxy.$message.success(t('system.area.updateSuccess'))
    }
    else {
      await areaApi.apiAdminSystemAreasPost(payload)
      proxy.$message.success(t('system.area.addSuccess'))
    }
    emits('saved')

    nextTick(() => {
      closeDialog()
    })
  }
  catch {
    // 错误提示由 http.js 统一处理
  }
  finally {
    datas.loading = false
  }
}
</script>

<template>
  <div class="dialog-box">
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      :width="DIALOG_WIDTH.md"
      top="15vh"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <PageForm pure>
        <el-form
          ref="editFormRef"
          v-loading="datas.loading"
          :model="datas.model"
          :rules="datas.rules"
          :label-width="formLabelWidth"
          @submit.prevent
        >
          <div class="form-wrapper">
            <!-- 第一行：所属地区和地区名称 -->
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="parentId" :label="$t('system.area.belongsTo')">
                  <DropdownSelect
                    v-model="datas.model.parentId"
                    :props-options="{ label: 'name' }"
                    :lazy="true"
                    :load="loadParentAreas"
                    :model-label="datas.parentPath"
                    :disabled-id="currentId"
                    :placeholder="$t('system.area.placeholder.topLevel')"
                    :clearable="true"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="name" :label="$t('system.area.name')">
                  <el-input v-model="datas.model.name" :placeholder="$t('system.area.placeholder.name')" />
                </el-form-item>
              </el-col>
            </el-row>

            <!-- 第二行：行政区划代码和排序 -->
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="code" :label="$t('system.area.code')">
                  <el-input v-model="datas.model.code" :placeholder="$t('system.area.placeholder.code')" maxlength="12" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="sortOrder" :label="$t('system.area.sortNumber')">
                  <el-input-number
                    v-model="datas.model.sortOrder"
                    :min="0"
                    :max="99999999"
                    :step="1"
                    :precision="0"
                    style="width: 100%"
                    controls-position="right"
                  />
                </el-form-item>
              </el-col>
            </el-row>

            <!-- 第三行：状态 -->
            <el-form-item :label="$t('system.area.isActive')">
              <el-switch v-model="datas.model.isActive" :active-text="$t('common.status.enable')" :inactive-text="$t('system.area.decommissioned')" />
            </el-form-item>

            <el-form-item prop="description" :label="$t('system.area.description')">
              <el-input v-model="datas.model.description" type="textarea" :placeholder="$t('system.area.placeholder.description')" :rows="3" />
            </el-form-item>
          </div>
        </el-form>
      </PageForm>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="closeDialog">
            {{ $t('system.area.cancel') }}
          </el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            {{ $t('system.area.confirmEdit') }}
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
/* 抵消 el-row gutter 的负外边距，避免弹窗内出现横向滚动条 */
.form-wrapper {
  padding: 0 10px;
  box-sizing: border-box;
}
</style>
