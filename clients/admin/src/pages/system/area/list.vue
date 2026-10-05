<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { AreasImportEditDto } from '@/api/generated/system'
import type { SearchFormColumn } from '@/components/search/SearchForm.vue'
import { getCurrentInstance, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { AreaApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTreeTable from '@/components/table/ProTreeTable.vue'
import { useConfirmDelete, useListHelpers, usePatchField } from '@/composables/useListHelpers'

/** 补上 element-plus 的全局属性 $message / $confirm 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: typeof import('element-plus')['ElMessageBox']['confirm']
}

/** 地区树行（后端返回 id/name/sortOrder 及树形 children） */
interface AreaRow {
  id: number
  name: string
  sortOrder?: number
  parentId?: number
  children?: AreaRow[]
  [key: string]: unknown
}

/** 树表组件 ref 暴露的最小方法集 */
interface ProTreeTableExposed {
  clearSelection: () => void
}

/*
  页面：地区管理（树列表）
  规范：PageContainer + SearchForm（Inline，搜索与操作同行）+ ProTreeTable（树表，默认全展开）
*/
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const tableRef = ref<ProTreeTableExposed>()
const importFormRef = ref<FormInstance | null>(null)
const areaApi = createApi(AreaApi)

const { confirmDelete } = useConfirmDelete(proxy)
const { fetchApiList } = useListHelpers<AreaRow>(proxy.$api)

const datas = reactive<{
  loading: boolean
  showImportDialog: boolean
  searchParam: { keyword: string }
  listData: AreaRow[]
  multipleSelection: AreaRow[]
  importModel: AreasImportEditDto
  rules: FormRules
}>({
  loading: false,
  showImportDialog: false, // 导入窗口
  searchParam: {
    keyword: '',
  },
  listData: [],
  multipleSelection: [],
  importModel: {
    jsonData: '',
  },
  rules: {
    jsonData: [
      { required: true, message: '请输入标准的JSON地区数据', trigger: 'blur' },
    ],
  },
})

const { patchField } = usePatchField(
  (id, patch) => areaApi.apiAdminSystemAreasAreaIdPatch(id as number, patch),
  (val) => { datas.loading = val },
)

// 搜索栏配置（1 个条件 → Inline 单行）
const searchColumns: SearchFormColumn[] = [
  { prop: 'keyword', label: '关键字', placeholder: '地区名称' },
]

// 加载数据
async function initData() {
  await fetchApiList({
    apiMethod: (params) => {
      const q = params as { keyword?: string }
      return areaApi.apiAdminSystemAreasGet(q.keyword || undefined)
    },
    params: {
      keyword: datas.searchParam.keyword,
    },
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items }) => { datas.listData = items || [] },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索
function resetSearch() {
  datas.searchParam = { keyword: '' }
  initData()
}

// 局部更新（排序号）
async function updateField(id: number, path: string, val: unknown) {
  await patchField(id, path, val)
  if (path === '/sortOrder') {
    initData()
  }
}

// 单个删除
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => areaApi.apiAdminSystemAreasAreaIdDelete(id),
    successMsg: '已删除成功',
    onSuccess: () => {
      tableRef.value?.clearSelection()
      initData()
    },
  })
}

// 批量删除
function deleteCheckAll() {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  if (!ids.length) {
    proxy.$message.warning('请选择要删除的记录')
    return
  }
  confirmDelete({
    apiMethod: () => areaApi.apiAdminSystemAreasDelete(ids.join(',')),
    successMsg: '已删除成功',
    onSuccess: () => {
      tableRef.value?.clearSelection()
      initData()
    },
  })
}

function handleSelectionChange(val: AreaRow[]) {
  datas.multipleSelection = val
}

// 确认批量导入
async function submitImport() {
  const valid = await importFormRef.value?.validate().catch(() => false)
  if (!valid)
    return

  try {
    await areaApi.apiAdminSystemAreasImportPost({ ...datas.importModel })
    proxy.$message.success('批量导入已成功')
    datas.showImportDialog = false
    datas.importModel.jsonData = ''
    initData()
  }
  catch (e) {
    // 错误提示由 http.js 统一处理
  }
}

// 执行初始化方法
initData()
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '系统功能' }, { title: '地区管理' }]">
    <!-- 搜索区域（搜索与操作同行） -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        v-model="datas.searchParam"
        :columns="searchColumns"
        @search="initData"
        @reset="resetSearch"
      >
        <template #actions>
          <el-button type="primary" icon="Plus" @click="$common.linkUrl('/system/area/edit')">
            新增
          </el-button>
          <el-button icon="CopyDocument" @click="datas.showImportDialog = true">
            导入
          </el-button>
          <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
            删除
          </el-button>
        </template>
      </SearchForm>
    </el-card>

    <!-- 表格区域（树列表） -->
    <el-card shadow="never" class="table-card">
      <ProTreeTable
        ref="tableRef"
        :data="datas.listData"
        :loading="datas.loading"
        :show-toolbar="false"
        :default-expand-all="true"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @selection-change="handleSelectionChange"
      >
        <el-table-column type="selection" width="50" />

        <el-table-column prop="name" label="地区名称" min-width="200" />

        <el-table-column label="排序" width="160" align="center">
          <template #default="scope">
            <el-input-number
              v-model="scope.row.sortOrder"
              size="small"
              :min="0"
              :max="99999999"
              controls-position="right"
              style="width: 120px"
              @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)"
            />
          </template>
        </el-table-column>

        <el-table-column fixed="right" label="操作" width="160" align="center">
          <template #default="scope">
            <el-button size="small" icon="Edit" title="编辑" @click="$common.linkUrl(`/system/area/edit/${scope.row.id}`)" />
            <el-button size="small" icon="Plus" title="新增子级" @click="$common.linkUrl('/system/area/edit', { parentId: scope.row.id })" />
            <el-button
              size="small"
              type="danger"
              plain
              icon="Delete"
              title="删除"
              @click="deleteItem(scope.row.id)"
            />
          </template>
        </el-table-column>
      </ProTreeTable>
    </el-card>

    <!-- 批量导入弹窗 -->
    <el-dialog v-model="datas.showImportDialog" title="批量导入" fullscreen>
      <PageForm pure>
        <el-form
          ref="importFormRef"
          :model="datas.importModel"
          :rules="datas.rules"
          label-width="100px"
        >
          <el-form-item label="导入说明">
            <p class="grey">
              批量导入功能非常耗时，请谨慎使用。
            </p>
            <p class="grey" style="line-height:24px;">
              请进入 https://github.com/modood/Administrative-divisions-of-China 下载带编码的JSON数据，例如三级联动的：pca-code.json，数据格式如：{"code":"1001","name":"北京"}，将JSON格式数据复制粘贴到以下编辑框内确认导入。
            </p>
          </el-form-item>
          <el-form-item label="JSON数据" prop="jsonData">
            <el-input v-model="datas.importModel.jsonData" type="textarea" :rows="18" show-word-limit placeholder="JSON地区数据，不可为空" />
          </el-form-item>
        </el-form>
      </PageForm>

      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" icon="Edit" @click="submitImport">
            确 定
          </el-button>
          <el-button type="warning" @click="datas.showImportDialog = false">
            取 消
          </el-button>
        </div>
      </template>
    </el-dialog>
  </PageContainer>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.search-card {
  margin-bottom: var(--app-margin);
}

.table-card {
  border: none;
}
</style>
