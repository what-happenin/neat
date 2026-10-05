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

/** 地区表单模型：生成 DTO + id；parentId 允许 null（未选父级） */
type AreaFormModel = Omit<AreasEditDto, 'parentId'> & {
  id: number
  parentId: number | null | undefined
}

/*
  页面：编辑地区（独立页）
  规范：PageContainer + PageForm + el-form（字段栅格、校验、footer 保存/返回）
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
    name: '',
    sortOrder: 99,
  },
  rules: {
    name: [
      { required: true, message: '请输入地区名称', trigger: 'blur' },
    ],
    sortOrder: [
      { required: true, message: '请输入排序数字', trigger: 'blur' },
      { pattern: /^\+?(\d+)$/, message: '只能为正整数', trigger: 'blur' },
    ],
  },
})

// 加载待编辑记录与可选父级地区
async function initData() {
  const parentId = proxy.$route.query.parentId
  datas.loading = true
  try {
    if (props.id) {
      // 生成客户端 returnRaw 模式返回原始 AxiosResponse，这里按响应体形状收窄（运行期不变）
      const res = await areaApi.apiAdminSystemAreasAreaIdGet(props.id).then(r => r.data as unknown as AreaFormModel)
      datas.model = res
    }
    else if (parentId) {
      datas.model.parentId = Number.parseInt(parentId as string)
    }

    const listRes = await areaApi.apiAdminSystemAreasGet().then(r => r.data as unknown as DropdownSelectNode[])
    datas.listData = listRes || []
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
    if (isUpdate) {
      await areaApi.apiAdminSystemAreasAreaIdPut(datas.model.id, datas.model as unknown as AreasEditDto)
      proxy.$message.success('修改地区已成功')
      proxy.$common.linkUrl('/system/area/list')
    }
    else {
      await areaApi.apiAdminSystemAreasPost(datas.model as unknown as AreasEditDto)
      proxy.$message.success('新增地区已成功')
      // 新增后留在当前页继续录入
      editFormRef.value?.resetFields()
      initData()
    }
  }
  catch (e) {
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
        <el-button plain @click="$common.back()">
          返回上一页
        </el-button>
      </template>
    </PageForm>
  </PageContainer>
</template>
