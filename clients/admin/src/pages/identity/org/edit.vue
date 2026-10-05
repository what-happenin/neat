<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance, PropType } from 'vue'
import type { OrgReqDto } from '@/api/generated/system'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import { computed, getCurrentInstance, nextTick, onMounted, reactive, ref, watch } from 'vue'
import { createApi } from '@/api/client-factory'
import { OrgApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageForm from '@/components/layout/PageForm.vue'
import { DIALOG_WIDTH } from '@/constants/layout'

/** 补上 element-plus 的全局属性 $message 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 组织编辑表单模型 */
interface OrgFormModel {
  id: number
  parentId: number | null // 0 表示无父级
  name: string
  code: string
  type: number // 默认部门
  leader: string
  phone: string
  address: string
  sortOrder: number
  isActive: boolean
  description: string
}

/*
  组件：组织编辑（弹窗）
  规范：与角色/菜单编辑一致——PageForm(pure) + el-form 直挂，弹窗宽度走 DIALOG_WIDTH。
*/
const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
  // 允许 null：父级为空时上层传 null，运行期默认值不变
  parentId: { type: [Number, String] as PropType<number | string | null>, default: null },
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
const proxy = getCurrentInstance()!.proxy as PageProxy
const editFormRef = ref<FormInstance>()
const orgApi = createApi(OrgApi)

const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const currentId = computed(() => props.id || 0)
const dialogTitle = computed(() => (currentId.value > 0 ? '编辑组织' : '新增组织'))

// 默认模型
function createDefaultModel(id = 0, parentId: number | null = null): OrgFormModel {
  return {
    id,
    parentId: parentId || 0, // 0 表示无父级
    name: '',
    code: '',
    type: 200, // 默认部门
    leader: '',
    phone: '',
    address: '',
    sortOrder: 99,
    isActive: true,
    description: '',
  }
}

const datas = reactive<{
  loading: boolean
  parentList: DropdownSelectNode[]
  model: OrgFormModel
  rules: Record<string, unknown>
}>({
  loading: false,
  parentList: [],
  model: createDefaultModel(),
  rules: {
    name: [{ required: true, message: '请输入组织名称', trigger: 'blur' }],
    type: [{ required: true, message: '请选择组织类型', trigger: 'change' }],
  },
})

// 加载上级组织树（仅启用项作为父级候选）
async function loadParentList() {
  // 生成客户端把返回体标注为 void，运行期实际为列表体，按运行期形状收窄（不改运行期值）
  const res = await orgApi.apiAdminIdentityOrgOptionsGet(undefined, undefined, true)
    .then(r => r.data as unknown as { items?: DropdownSelectNode[] })
  datas.parentList = res.items || []
}

// 初始化
async function initData() {
  await loadParentList()

  if (currentId.value > 0) {
    datas.loading = true
    try {
      const res = await orgApi.apiAdminIdentityOrgIdGet(currentId.value)
        .then(r => r.data as unknown as OrgFormModel)
      datas.model = res
      // 修正 null 为 0 以适配 DropdownSelect
      if (!datas.model.parentId)
        datas.model.parentId = 0
    }
    finally {
      datas.loading = false
    }
  }
  else {
    datas.model = createDefaultModel(0, props.parentId ? Number(props.parentId) : 0)
  }
}

watch(() => [props.id, props.modelValue], async ([_nid, vis]) => {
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
  // setup 阶段组件实例必然存在，断言仅为通过类型检查，运行期不变
  const valid = await editFormRef.value!.validate().catch(() => false)
  if (!valid)
    return

  datas.loading = true
  try {
    const payload = { ...datas.model }
    // 处理 DropdownSelect 可能返回数组的情况
    if (Array.isArray(payload.parentId)) {
      payload.parentId = payload.parentId.length > 0 ? payload.parentId.at(-1) : 0
    }
    if (payload.parentId === 0)
      payload.parentId = null // 后端用 null 表示根节点

    // 表单模型与生成 DTO 形状一致（type 为数字枚举），断言仅用于通过类型检查，发送内容不变
    if (currentId.value > 0) {
      await orgApi.apiAdminIdentityOrgIdPut(currentId.value, payload as unknown as OrgReqDto)
      proxy.$message.success('修改成功')
    }
    else {
      await orgApi.apiAdminIdentityOrgPost(payload as unknown as OrgReqDto)
      proxy.$message.success('新增成功')
    }
    emits('saved')

    nextTick(() => {
      closeDialog()
    })
  }
  catch (e) {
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
      :width="DIALOG_WIDTH.lg"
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
          label-width="100px"
          @submit.prevent
        >
          <div class="form-wrapper">
            <!-- 第一行：上级组织和组织类型 -->
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="parentId" label="上级组织">
                  <DropdownSelect
                    v-model="datas.model.parentId"
                    :data="datas.parentList"
                    :props-options="{ label: 'name' }"
                    :disabled-id="datas.model.id"
                    placeholder="无 (作为根组织)"
                    :clearable="true"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="type" label="组织类型">
                  <el-select v-model="datas.model.type" placeholder="请选择类型" style="width:100%">
                    <el-option label="公司" :value="10" />
                    <el-option label="学校" :value="100" />
                    <el-option label="部门" :value="200" />
                    <el-option label="班级" :value="300" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <!-- 第二行：名称和编码 -->
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="name" label="组织名称">
                  <el-input v-model="datas.model.name" placeholder="必填，50字符内" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="code" label="组织编码">
                  <el-input v-model="datas.model.code" placeholder="可选，唯一标识" />
                </el-form-item>
              </el-col>
            </el-row>

            <!-- 第三行：负责人和电话 -->
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="leader" label="负责人">
                  <el-input v-model="datas.model.leader" placeholder="负责人姓名" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="phone" label="联系电话">
                  <el-input v-model="datas.model.phone" placeholder="联系电话" />
                </el-form-item>
              </el-col>
            </el-row>

            <!-- 第四行：排序和启用 -->
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="sortOrder" label="排序数字">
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
              <el-col :span="12">
                <el-form-item label="是否启用">
                  <el-switch v-model="datas.model.isActive" />
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item prop="address" label="详细地址">
              <el-input v-model="datas.model.address" placeholder="地址" />
            </el-form-item>

            <el-form-item label="备注描述">
              <el-input v-model="datas.model.description" type="textarea" placeholder="500个字符内" :rows="3" />
            </el-form-item>
          </div>
        </el-form>
      </PageForm>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="closeDialog">
            取 消
          </el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            确 认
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
