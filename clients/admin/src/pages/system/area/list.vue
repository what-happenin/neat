<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { AreasImportEditDto } from '@/api/generated/system'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import type { ImportResult } from '@/components/import/ImportDialog.vue'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import { computed, getCurrentInstance, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { AreaApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ImportDialog from '@/components/import/ImportDialog.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTreeTable from '@/components/table/ProTreeTable.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { useConfirmDelete, usePatchField } from '@/composables/useListHelpers'
import { DIALOG_WIDTH } from '@/constants/layout'
import { formatDateTime } from '@/utils/format'
import EditPage from './edit.vue'

/** 补上 element-plus 的全局属性 $message / $confirm 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: typeof import('element-plus')['ElMessageBox']['confirm']
}

/** 地区树行（与后端 AreasDto 对齐，含 hasChildren/isMatched 供树表展开与搜索高亮） */
interface AreaRow {
  id: number
  code?: string
  name: string
  level?: number
  isActive?: boolean
  sortOrder?: number
  parentId?: number
  createdTime?: string
  modifiedTime?: string
  hasChildren?: boolean
  isMatched?: boolean
  children?: AreaRow[]
  [key: string]: unknown
}

/** 树表组件 ref 暴露的最小方法集 */
interface ProTreeTableExposed {
  clearSelection: () => void
}

/*
  页面：地区管理（树列表）
  规范：PageContainer + SearchForm（Inline，搜索与操作同行）+ ProTreeTable（树表，展开时按级拉取）
  搜索：组合条件（关键字/级别/状态/上级），后端返回化简树（命中节点+祖先链），同一张树表内高亮命中
  编辑：弹窗（edit.vue），支持改父级（后端级联重算）；行内可改排序/状态
  导入：文件上传走 ImportDialog（统一任务域 + 实时事件推送，进度与退订由组件内部收口）；复制粘贴仅限小量自定义区划
*/
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()
const tableRef = ref<ProTreeTableExposed>()
const importFormRef = ref<FormInstance | null>(null)
const areaApi = createApi(AreaApi)

const { confirmDelete } = useConfirmDelete(proxy)

const datas = reactive<{
  loading: boolean
  showImportDialog: boolean
  showFileImportDialog: boolean // 上传文件页签内 ImportDialog（异步作业）的开关
  importTab: string // 导入弹窗当前页签：file / text
  searchParam: { keyword: string, level: number | null, isActive: boolean | null, parentId: number | null }
  listData: AreaRow[] // 树数据（懒加载：仅顶级，展开时拉取子级；搜索态为化简树）
  searching: boolean
  multipleSelection: AreaRow[]
  importModel: AreasImportEditDto
  rules: FormRules
  dialogVisible: boolean // 编辑弹窗
  editId: number
  newParentId: number | null // 新增子级时传入的父级
  newParentLabel: string // 新增子级时父级名称回显
}>({
  loading: false,
  showImportDialog: false, // 导入窗口
  showFileImportDialog: false,
  importTab: 'file',
  searchParam: {
    keyword: '',
    level: null,
    isActive: null,
    parentId: null,
  },
  listData: [],
  searching: false,
  multipleSelection: [],
  importModel: {
    jsonData: '',
  },
  rules: {
    jsonData: [
      { required: true, message: t('system.area.validate.jsonData'), trigger: 'blur' },
    ],
  },
  dialogVisible: false,
  editId: 0,
  newParentId: null,
  newParentLabel: '',
})

/** 是否有搜索结果在展示（有则表格切换为化简树） */
const isSearchMode = ref(false)

// SearchForm 就地修改对象且不回传 update:modelValue，这里做一次类型收敛（避免模板内写 as 断言导致高亮异常）
const searchModel = computed<SearchFormModel>(() => datas.searchParam as SearchFormModel)

// 行内局部更新（PATCH），loading 联动表格加载态
const { patchField } = usePatchField(
  (id, patch) => areaApi.apiAdminSystemAreasAreaIdPatch(Number(id), patch),
  (val) => { datas.loading = val },
)

// 搜索栏配置（4 个条件 → Inline 单行）
const searchColumns: SearchFormColumn[] = [
  { prop: 'keyword', label: t('common.keyword'), placeholder: t('system.area.placeholder.keyword') },
  {
    prop: 'level',
    label: t('system.area.levelLabel'),
    type: 'select',
    placeholder: t('system.area.levelLabel'),
    options: [
      { label: t('system.area.level.province'), value: 1 },
      { label: t('system.area.level.city'), value: 2 },
      { label: t('system.area.level.district'), value: 3 },
      { label: t('system.area.level.township'), value: 4 },
    ],
  },
  {
    prop: 'isActive',
    label: t('system.area.status'),
    type: 'select',
    placeholder: t('system.area.status'),
    options: [
      { label: t('common.status.enable'), value: true },
      { label: t('system.area.decommissioned'), value: false },
    ],
  },
  { prop: 'parentId', label: t('system.area.parentArea'), slot: 'parentId', placeholder: t('system.area.parentArea'), width: 140 },
]

// 按级加载子级（无缓存管理端接口每次刷新）
async function loadAreaChildren(row: AreaRow, _node: unknown, resolve: (children: AreaRow[]) => void) {
  try {
    const res = await areaApi.apiAdminSystemAreasViewTopGet(row.id)
    resolve((res.data as unknown as AreaRow[]) || [])
  }
  catch {
    resolve([])
  }
}

// 按级懒加载搜索用的上级候选树（el-tree root 加载顶级；展开时按 node.data.id 拉取子级）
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

// 加载顶级数据（省份）
async function initData() {
  datas.loading = true
  try {
    const res = await areaApi.apiAdminSystemAreasViewTopGet(0)
    datas.listData = (res.data as unknown as AreaRow[]) || []
  }
  catch {
    datas.listData = []
  }
  finally {
    datas.loading = false
  }
}

// 组合条件搜索（后端返回化简树：命中节点 + 祖先链，命中节点标记 isMatched）
async function doSearch() {
  const { keyword, level, isActive, parentId } = datas.searchParam
  // 全部条件为空 → 视为取消搜索，回到树态
  if (!(keyword || '').trim() && level == null && isActive == null && parentId == null) {
    isSearchMode.value = false
    initData()
    return
  }
  datas.searching = true
  try {
    const res = await areaApi.apiAdminSystemAreasSearchGet(
      keyword || undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      level ?? undefined,
      isActive ?? undefined,
      parentId ?? undefined,
    )
    datas.listData = (res.data as unknown as AreaRow[]) || []
    isSearchMode.value = true
  }
  catch {
    datas.listData = []
  }
  finally {
    datas.searching = false
  }
}

// 重置搜索
function resetSearch() {
  datas.searchParam = { keyword: '', level: null, isActive: null, parentId: null }
  isSearchMode.value = false
  initData()
}

// 删除
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => areaApi.apiAdminSystemAreasAreaIdDelete(id),
    successMsg: t('system.area.deleteSuccess'),
    onSuccess: () => {
      tableRef.value?.clearSelection()
      resetSearch()
    },
  })
}

// 批量删除
function deleteCheckAll() {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  if (!ids.length) {
    proxy.$message.warning(t('system.area.selectDeleteHint'))
    return
  }
  confirmDelete({
    apiMethod: () => areaApi.apiAdminSystemAreasDelete(ids.join(',')),
    successMsg: t('system.area.deleteSuccess'),
    onSuccess: () => {
      tableRef.value?.clearSelection()
      resetSearch()
    },
  })
}

function handleSelectionChange(val: AreaRow[]) {
  datas.multipleSelection = val
}

// 行内更新（排序/状态），PATCH 局部更新
async function updateField(row: AreaRow, path: '/sortOrder' | '/isActive', val: unknown) {
  await patchField(row.id, path, val, () => {
    // PATCH 成功后回写本地行，保持开关/排序立即生效（后端 204 无返回体，行内 UI 依赖此回写）
    if (path === '/isActive')
      row.isActive = val as boolean
    else if (path === '/sortOrder')
      row.sortOrder = Number(val)
  })
  // 排序变更影响树序，若在搜索态保持不变，树态刷新后重新拉取
  if (path === '/sortOrder' && !isSearchMode.value) {
    initData()
  }
}

// 打开编辑弹窗
function openEdit(id: number) {
  datas.editId = id
  datas.newParentId = null
  datas.newParentLabel = ''
  datas.dialogVisible = true
}

// 打开新增（顶级或指定父级下）
function openAddChild(parentId: number | null, parentLabel = '') {
  datas.editId = 0
  datas.newParentId = parentId
  datas.newParentLabel = parentLabel
  datas.dialogVisible = true
}

// 弹窗保存后刷新列表
function handleSaved() {
  // 若正处于搜索态则重跑搜索（结构可能变化），否则重载顶层
  if (isSearchMode.value) {
    doSearch()
  }
  else {
    initData()
  }
}

// 搜索命中行高亮
function rowClassName({ row }: { row: AreaRow }): string {
  return row.isMatched ? 'area-matched-row' : ''
}

// ============ 导入：文件上传（复用 ImportDialog，实时事件等待由组件内部收口） ============

// 文件导入成功（ImportDialog 收到 job.completed 后触发）：自动收起内外两层弹窗 → 提示结果 → 刷新树数据
function handleImportSuccess(result: ImportResult) {
  datas.showFileImportDialog = false
  datas.showImportDialog = false
  proxy.$message.success(result?.message || t('system.area.importDone'))
  resetSearch()
}

// 取消/关闭导入弹窗（复制粘贴页签使用；上传页签由 ImportDialog 的 v-model 联动关闭）
function closeImportDialog() {
  datas.showImportDialog = false
}

// ============ 导入：复制粘贴（小量） ============

// 确认批量导入（复制粘贴）
async function submitPasteImport() {
  const valid = await importFormRef.value?.validate().catch(() => false)
  if (!valid)
    return

  try {
    await areaApi.apiAdminSystemAreasImportPost({ ...datas.importModel })
    proxy.$message.success(t('system.area.batchImportSuccess'))
    datas.showImportDialog = false
    datas.importModel.jsonData = ''
    resetSearch()
  }
  catch {
    // 错误提示由 http.js 统一处理
  }
}

// 级别文案与 tag 类型（四色区分）
function levelTag(level?: number): 'primary' | 'success' | 'warning' | 'danger' {
  return ({ 1: 'danger', 2: 'warning', 3: 'success', 4: 'primary' } as Record<number, 'primary' | 'success' | 'warning' | 'danger'>)[level ?? 0] || 'info'
}

function levelText(level?: number): string {
  return ({ 1: t('system.area.level.province'), 2: t('system.area.level.city'), 3: t('system.area.level.district'), 4: t('system.area.level.township') } as Record<number, string>)[level ?? 0] || '—'
}

// 执行初始化方法
initData()
</script>

<template>
  <PageContainer>
    <!-- 搜索区域（搜索与操作同行） -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        :model-value="searchModel"
        :columns="searchColumns"
        @search="doSearch"
        @reset="resetSearch"
      >
        <template #parentId>
          <DropdownSelect
            v-model="datas.searchParam.parentId"
            :props-options="{ label: 'name' }"
            :lazy="true"
            :load="loadParentAreas"
            :placeholder="$t('system.area.parentArea')"
            :clearable="true"
          />
        </template>
        <template #actions>
          <el-button v-permission="'system:area:add'" type="primary" icon="Plus" @click="openAddChild(null)">
            {{ $t('common.add') }}
          </el-button>
          <el-button v-permission="'system:area:add'" icon="Upload" @click="datas.showImportDialog = true">
            {{ $t('system.area.import') }}
          </el-button>
          <el-button v-permission="'system:area:delete'" type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
        </template>
      </SearchForm>
    </el-card>

    <!-- 表格区域：单一树表（树态懒加载 / 搜索态化简树 + 命中高亮） -->
    <el-card shadow="never" class="table-card">
      <ProTreeTable
        ref="tableRef"
        :key="isSearchMode ? 'search' : 'tree'"
        :data="datas.listData"
        :loading="datas.searching || datas.loading"
        :show-toolbar="false"
        :lazy="!isSearchMode"
        :load="!isSearchMode ? loadAreaChildren : undefined"
        :auto-expand-max-depth="0"
        :default-expand-all="isSearchMode"
        :row-class-name="rowClassName"
        :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
        row-key="id"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @selection-change="handleSelectionChange"
      >
        <el-table-column type="selection" width="50" />

        <el-table-column prop="name" :label="$t('system.area.name')" min-width="220">
          <template #default="scope">
            <span :class="{ 'is-disabled': scope.row.isActive === false }">{{ scope.row.name }}</span>
          </template>
        </el-table-column>

        <el-table-column prop="code" :label="$t('system.area.code')" width="140" align="center" />

        <el-table-column :label="$t('system.area.levelLabel')" width="100" align="center">
          <template #default="scope">
            <el-tag :type="levelTag(scope.row.level)" size="small" effect="plain">
              {{ levelText(scope.row.level) }}
            </el-tag>
          </template>
        </el-table-column>

        <el-table-column :label="$t('system.area.status')" width="90" align="center">
          <template #default="scope">
            <el-switch
              :model-value="scope.row.isActive !== false"
              :active-value="true"
              :inactive-value="false"
              @change="(val: boolean | number | string) => updateField(scope.row, '/isActive', val)"
            />
          </template>
        </el-table-column>

        <el-table-column :label="$t('system.area.sort')" width="160" align="center">
          <template #default="scope">
            <el-input-number
              :model-value="scope.row.sortOrder ?? 99"
              size="small"
              :min="0"
              :max="99999999"
              controls-position="right"
              style="width: 120px"
              @change="(val: number | undefined) => updateField(scope.row, '/sortOrder', val)"
            />
          </template>
        </el-table-column>

        <el-table-column :label="$t('system.area.createdTime')" width="170">
          <template #default="scope">
            {{ formatDateTime(scope.row.createdTime) }}
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.area.modifiedTime')" width="170">
          <template #default="scope">
            {{ formatDateTime(scope.row.modifiedTime) }}
          </template>
        </el-table-column>

        <el-table-column fixed="right" :label="$t('common.operator')" width="160" align="center">
          <template #default="scope">
            <el-button v-permission="'system:area:edit'" size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)" />
            <el-button v-permission="'system:area:add'" size="small" icon="Plus" :title="$t('system.area.addChild')" @click="openAddChild(scope.row.id, scope.row.name)" />
            <el-button
              v-permission="'system:area:delete'"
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

    <!-- 批量导入弹窗：上传文件 → ImportDialog（统一任务域 + 实时事件），复制粘贴仅小量自定义区划 -->
    <el-dialog v-model="datas.showImportDialog" :title="$t('system.area.importTitle')" :width="DIALOG_WIDTH.lg">
      <el-tabs v-model="datas.importTab">
        <!-- 页签1：文件上传（点击按钮唤起 ImportDialog，选择/进度/退订均由组件内部管理） -->
        <el-tab-pane :label="$t('system.area.tab.uploadFile')" name="file">
          <div style="padding: 8px 4px;">
            <el-alert type="info" :closable="false" show-icon style="margin-bottom: 16px;">
              <template #title>
                <div class="import-tips">
                  <p>{{ $t('system.area.importTips.rec1Before') }}<a href="https://github.com/slightlee/regions-data" target="_blank" rel="noopener">slightlee/regions-data</a>{{ $t('system.area.importTips.rec1After') }}</p>
                  <p>{{ $t('system.area.importTips.rec2') }}</p>
                  <p>{{ $t('system.area.importTips.rec3') }}</p>
                </div>
              </template>
            </el-alert>
            <el-button type="primary" icon="UploadFilled" @click="datas.showFileImportDialog = true">
              {{ $t('system.area.startImportJson') }}
            </el-button>
          </div>
        </el-tab-pane>

        <!-- 页签2：复制粘贴（小量） -->
        <el-tab-pane :label="$t('system.area.tab.paste')" name="text">
          <PageForm pure>
            <el-form
              ref="importFormRef"
              :model="datas.importModel"
              :rules="datas.rules"
              :label-width="formLabelWidth"
            >
              <el-form-item :label="$t('system.area.importDesc')">
                <p class="grey" style="line-height:24px;">
                  {{ $t('system.area.pasteTip') }}
                </p>
              </el-form-item>
              <el-form-item :label="$t('system.area.jsonData')" prop="jsonData">
                <el-input v-model="datas.importModel.jsonData" type="textarea" :rows="12" show-word-limit :placeholder="$t('system.area.placeholder.jsonData')" />
              </el-form-item>
            </el-form>
          </PageForm>
          <div class="dialog-footer" style="margin-top:18px;">
            <el-button type="primary" @click="submitPasteImport">
              {{ $t('system.area.confirm') }}
            </el-button>
            <el-button type="warning" @click="closeImportDialog">
              {{ $t('system.area.cancel') }}
            </el-button>
          </div>
        </el-tab-pane>
      </el-tabs>
    </el-dialog>

    <!-- 文件导入向导（统一任务域：上传 → 订阅 job.* 实时事件 → 结果/错误明细；关闭自动退订） -->
    <ImportDialog
      v-model="datas.showFileImportDialog"
      :title="$t('system.area.fileImportTitle')"
      import-url="/api/admin/system/areas/import/file"
      realtime-done-event="job.completed"
      realtime-failed-event="job.failed"
      realtime-progress-event="job.progress"
      job-id-field="jobId"
      file-field-name="uploadFile"
      accept=".json"
      :max-size="20 * 1024 * 1024"
      @success="handleImportSuccess"
    />

    <!-- 编辑弹窗 -->
    <EditPage
      :id="datas.editId"
      v-model="datas.dialogVisible"
      :as-dialog="true"
      :parent-id="datas.newParentId"
      :parent-label="datas.newParentLabel"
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

/* 停用/已废止行灰化 */
.is-disabled {
  color: var(--el-text-color-disabled);
  text-decoration: line-through;
}

/* 搜索命中行高亮 */
:deep(.area-matched-row) {
  background-color: var(--el-color-primary-light-9);
}

/* 导入提示条目：清除 el-alert 标题默认加粗，行内链接可点击 */
.import-tips {
  font-weight: normal;
  line-height: 24px;
  text-align: left;

  a {
    color: var(--el-color-primary);
    text-decoration: none;

    &:hover {
      text-decoration: underline;
    }
  }

  p {
    margin: 0;

    & + p {
      margin-top: 4px;
    }
  }
}
</style>
