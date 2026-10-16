<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { AreasEditDto } from '@/api/generated/system'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import { getCurrentInstance, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { AreaApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'

/** 补上 element-plus 的全局属性 $message 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 地区表单模型：生成 DTO + id；parentId 允许 null（未选父级）；modelLabel 为父级名称回显 */
type AreaFormModel = Omit<AreasEditDto, 'parentId'> & {
  id: number
  parentId: number | null | undefined
  modelLabel: string
}

/*
  页面：编辑地区（独立页）
  规范：PageContainer + PageForm + el-form（字段栅格、校验、footer 保存/返回）
  父级选择：DropdownSelect 按级懒加载（大数据量地区不再一次拉全树），选中回显由 modelLabel 提供
*/
const props = withDefaults(defineProps<{
  id?: number
}>(), {
  id: 0,
})

const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const editFormRef = ref<FormInstance | null>(null)
const areaApi = createApi(AreaApi)

const datas = reactive<{
  loading: boolean
  listData: DropdownSelectNode[]
  model: AreaFormModel
  rules: FormRules
}>({
  loading: false,
  listData: [],
  model: {
    id: 0,
    parentId: 0,
    modelLabel: '',
    name: '',
    code: '',
    sortOrder: 99,
  },
  rules: {
    name: [
      { required: true, message: '请输入地区名称', trigger: 'blur' },
    ],
    code: [
      { pattern: /^(\d{2}|\d{4}|\d{6}|\d{9}|\d{12})$/, message: '行政区划代码须为 2/4/6/9/12 位数字（可留空）', trigger: 'blur' },
    ],
    sortOrder: [
      { required: true, message: '请输入排序数字', trigger: 'blur' },
      { pattern: /^\+?(\d+)$/, message: '只能为正整数', trigger: 'blur' },
    ],
  },
})

// 按级懒加载父级树：el-tree root 加载顶级（省份）；展开时按 node.data.id 拉取子级
// node 运行期为 el-tree 的 Node（含 level/data），组件 load 类型为 unknown，这里收窄使用
async function loadParentAreas(node: unknown, resolve: (children: DropdownSelectNode[]) => void) {
  const treeNode = node as { level: number, data?: DropdownSelectNode } | null
  try {
    const parentId = !treeNode || treeNode.level === 0 ? 0 : Number(treeNode.data?.id ?? 0)
    const res = await areaApi.apiAdminSystemAreasViewTopGet(parentId)
    const list = (res.data as unknown as DropdownSelectNode[]) || []
    resolve(list)
  }
  catch {
    resolve([])
  }
}

// 加载待编辑记录与父级名称
async function initData() {
  const parentId = proxy.$route.query.parentId
  datas.loading = true
  try {
    if (props.id) {
      // 生成客户端 returnRaw 模式返回原始 AxiosResponse，这里按响应体形状收窄（运行期不变）
      const res = await areaApi.apiAdminSystemAreasAreaIdGet(props.id).then(r => r.data as unknown as AreaFormModel)
      datas.model = { ...res, modelLabel: '' }
    }
    else if (parentId) {
      datas.model.parentId = Number.parseInt(parentId as string)
    }

    // 回显父级名称：编辑已有父级，或 query 指定了新子级的父级
    const pid = Number(datas.model.parentId ?? 0)
    if (pid > 0) {
      try {
        const parent = await areaApi.apiAdminSystemAreasAreaIdGet(pid).then(r => r.data as unknown as AreaFormModel)
        datas.model.modelLabel = parent?.name || ''
      }
      catch {
        datas.model.modelLabel = ''
      }
    }
  }
  finally {
    datas.loading = false
  }
}

// 级联选择器回传的是数组，提交前压平成单个父级 ID
function flattenParentId() {
  const { parentId } = datas.model
  // 级联选择器运行期可能回传数组，这里按未知形状判断（运行期不变）
  if (Array.isArray(parentId)) {
    datas.model.parentId = (parentId as number[]).at(-1)
  }
}

async function submitForm() {
  const valid = await editFormRef.value?.validate().catch(() => false)
  if (!valid)
    return

  flattenParentId()
  const isUpdate = datas.model.id > 0
  datas.loading = true
  try {
    const payload = { ...datas.model } as unknown as AreasEditDto
    delete (payload as unknown as { id?: number }).id
    delete (payload as unknown as { modelLabel?: string }).modelLabel
    if (isUpdate) {
      await areaApi.apiAdminSystemAreasAreaIdPut(datas.model.id, payload)
      proxy.$message.success('修改地区已成功')
      proxy.$nav.linkUrl('/system/area/list')
    }
    else {
      await areaApi.apiAdminSystemAreasPost(payload)
      proxy.$message.success('新增地区已成功')
      // 新增后留在当前页继续录入
      editFormRef.value?.resetFields()
      initData()
    }
  }
  catch {
    // 错误提示由 http.js 统一处理
  }
  finally {
    datas.loading = false
  }
}

initData()
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '系统功能' }, { title: '编辑地区' }]">
    <PageForm title="编辑地区">
      <el-form
        ref="editFormRef"
        v-loading="datas.loading"
        :model="datas.model"
        :rules="datas.rules"
        label-width="120px"
      >
        <el-row :gutter="24">
          <el-col :xs="24" :md="12">
            <el-form-item prop="parentId" label="所属地区">
              <DropdownSelect
                v-model="datas.model.parentId"
                :disabled="!!datas.model.id"
                :data="datas.listData"
                :props-options="{ label: 'name' }"
                :lazy="true"
                :load="loadParentAreas"
                :model-label="datas.model.modelLabel"
                placeholder="请选择"
              />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :md="12">
            <el-form-item prop="name" label="地区名称">
              <el-input v-model="datas.model.name" placeholder="必填，100字符内" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :md="12">
            <el-form-item prop="code" label="行政区划代码">
              <el-input v-model="datas.model.code" placeholder="2/4/6/9/12 位数字，自定义区划可留空" maxlength="12" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :md="12">
            <el-form-item prop="sortOrder" label="排序数字">
              <el-input v-model="datas.model.sortOrder" placeholder="数字越小越排前" />
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>

      <template #footer>
        <el-button type="primary" :loading="datas.loading" @click="submitForm">
          确认保存
        </el-button>
        <el-button plain @click="$nav.back()">
          返回上一页
        </el-button>
      </template>
    </PageForm>
  </PageContainer>
</template>
