<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { ConfirmDeleteProxy } from '@/composables/useListHelpers'
import { getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { OrgApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTreeTable from '@/components/table/ProTreeTable.vue'
import { useConfirmDelete, useListHelpers, usePatchField } from '@/composables/useListHelpers'
import EditPage from './edit.vue'

/** 补上 element-plus 的全局属性 $message/$confirm 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: ConfirmDeleteProxy['$confirm']
}

/** 组织树表行数据 */
interface OrgRow {
  id: number
  parentId?: number | null
  name: string
  code?: string | null
  type?: number
  leader?: string | null
  phone?: string | null
  sortOrder?: number
  isActive?: boolean
  children?: OrgRow[]
}

/*
  页面：组织架构（树列表）
  规范：PageContainer + SearchForm（Inline，搜索与操作同行）+ ProTreeTable（树表，默认全展开）
*/
const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const tableRef = ref<{ clearSelection: () => void }>()
const orgApi = createApi(OrgApi)

const { confirmDelete } = useConfirmDelete(proxy)
const { fetchApiList } = useListHelpers<OrgRow>(proxy.$api)

const datas = reactive<{
  loading: boolean
  searchParam: { keyword: string, parentId: number | null, isActive: boolean | null }
  listData: OrgRow[]
  multipleSelection: OrgRow[]
  parentList: DropdownSelectNode[] // 用于筛选下拉
  dialogVisible: boolean
  editId: number
  parentId: number | null
}>({
  loading: false,
  searchParam: {
    keyword: '',
    parentId: null,
    isActive: null,
  },
  listData: [],
  multipleSelection: [],
  parentList: [], // 用于筛选下拉
  dialogVisible: false,
  editId: 0,
  parentId: null,
})

const { patchField } = usePatchField(
  // PatchApiMethod 的 id 为 number | string，组织接口要求 number；运行期始终为 number
  (id, patch) => orgApi.apiAdminIdentityOrgIdPatch(id as number, patch),
  (val) => { datas.loading = val },
)

// 搜索栏配置（3 个条件 → Inline 单行）
const searchColumns: SearchFormColumn[] = [
  { prop: 'keyword', label: t('common.keyword'), placeholder: t('identity.org.placeholder.keyword') },
  { prop: 'parentId', label: t('identity.org.parentOrg'), slot: 'parentId', placeholder: t('identity.org.parentOrg'), width: 140 },
  {
    prop: 'isActive',
    label: t('identity.org.enableStatus'),
    type: 'select',
    placeholder: t('identity.org.enableStatus'),
    options: [
      { label: t('common.status.enable'), value: true },
      { label: t('common.status.disable'), value: false },
    ],
  },
]

// 加载筛选用的组织树
async function loadParentList() {
  // 生成客户端把返回体标注为 void，运行期实际为列表体，按运行期形状收窄（不改运行期值）
  const res = await orgApi.apiAdminIdentityOrgOptionsGet(undefined, undefined, true)
    .then(r => r.data as unknown as { items?: DropdownSelectNode[] })
  datas.parentList = res.items || []
}

// 初始化数据
async function initData() {
  // 处理 DropdownSelect 可能返回数组的情况
  let pId = datas.searchParam.parentId
  if (Array.isArray(pId))
    pId = pId.length > 0 ? pId.at(-1) : null
  if (pId === 0)
    pId = null

  await fetchApiList({
    apiMethod: params => orgApi.apiAdminIdentityOrgTreeGet(
      params.keyword as string | undefined,
      params.isActive as boolean | undefined,
      params.parentId as number | undefined,
    ),
    params: {
      keyword: datas.searchParam.keyword,
      isActive: datas.searchParam.isActive,
      parentId: pId,
    },
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items }) => { datas.listData = items || [] },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索
function resetSearch() {
  datas.searchParam = { keyword: '', parentId: null, isActive: null }
  initData()
}

// 局部更新
async function updateField(id: number, path: string, val: unknown) {
  await patchField(id, path, val)
  // 排序变更可能影响树结构，刷新
  if (path === '/sortOrder') {
    initData()
  }
}

// 单个删除
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => orgApi.apiAdminIdentityOrgIdDelete(id),
    successMsg: t('identity.org.tips.deleteSuccess'),
    onSuccess: () => {
      initData()
      loadParentList()
    },
  })
}

function handleSelectionChange(val: OrgRow[]) {
  datas.multipleSelection = val
}

function openEdit(id: number) {
  datas.editId = id
  datas.parentId = null
  datas.dialogVisible = true
}

function openAddChild(parentId: number | null) {
  datas.editId = 0
  datas.parentId = parentId
  datas.dialogVisible = true
}

function handleSaved() {
  initData()
  loadParentList()
}

onMounted(() => {
  loadParentList()
  initData()
})
</script>

<template>
  <PageContainer>
    <!-- 搜索区域（搜索与操作同行） -->
    <el-card shadow="never" class="search-card">
      <!-- SearchForm 仅在内部就地修改 modelValue 且不会 emit update:modelValue，
           这里用单向绑定 + 断言兼容含 boolean 的搜索模型（运行期行为与 v-model 一致） -->
      <SearchForm
        :model-value="datas.searchParam as unknown as SearchFormModel"
        :columns="searchColumns"
        @search="initData"
        @reset="resetSearch"
      >
        <template #parentId>
          <DropdownSelect
            v-model="datas.searchParam.parentId"
            :data="datas.parentList"
            :props-options="{ label: 'name' }"
            :placeholder="$t('identity.org.parentOrg')"
            :clearable="true"
          />
        </template>
        <template #actions>
          <el-button v-permission="'identity:org:add'" type="primary" icon="Plus" @click="openAddChild(null)">
            {{ $t('common.add') }}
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

        <el-table-column :label="$t('identity.org.name')" min-width="200">
          <template #default="scope">
            <span>{{ scope.row.name }}</span>
            <span v-if="scope.row.code" class="grey ml-10">({{ scope.row.code }})</span>
          </template>
        </el-table-column>

        <el-table-column :label="$t('identity.org.type')" width="100" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.type === 10" type="danger">
              {{ $t('identity.org.typeCompany') }}
            </el-tag>
            <el-tag v-else-if="scope.row.type === 100" type="success">
              {{ $t('identity.org.typeSchool') }}
            </el-tag>
            <el-tag v-else-if="scope.row.type === 200" type="primary">
              {{ $t('identity.org.typeDept') }}
            </el-tag>
            <el-tag v-else-if="scope.row.type === 300" type="warning">
              {{ $t('identity.org.typeClass') }}
            </el-tag>
            <el-tag v-else type="info">
              {{ $t('identity.org.typeOther') }}
            </el-tag>
          </template>
        </el-table-column>

        <el-table-column prop="leader" :label="$t('identity.org.leader')" width="120" />
        <el-table-column prop="phone" :label="$t('identity.org.phone')" width="120" />

        <el-table-column :label="$t('identity.org.sortOrder')" width="160" align="center">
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

        <el-table-column :label="$t('common.status.enable')" width="80" align="center">
          <template #default="scope">
            <el-switch
              v-model="scope.row.isActive"
              :active-value="true"
              :inactive-value="false"
              @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
            />
          </template>
        </el-table-column>

        <el-table-column fixed="right" :label="$t('common.operator')" width="160" align="center">
          <template #default="scope">
            <el-button v-permission="'identity:org:edit'" size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)" />
            <el-button v-permission="'identity:org:add'" size="small" icon="Plus" :title="$t('identity.org.action.addChild')" @click="openAddChild(scope.row.id)" />
            <el-button
              v-permission="'identity:org:delete'"
              size="small"
              type="danger"
              plain
              icon="Delete"
              :title="$t('common.delete')"
              @click="deleteItem(scope.row.id)"
            />
          </template>
        </el-table-column>
      </ProTreeTable>
    </el-card>

    <!-- 编辑弹框 -->
    <EditPage
      :id="datas.editId"
      v-model="datas.dialogVisible"
      :as-dialog="true"
      :parent-id="datas.parentId"
      @saved="handleSaved"
    />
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
