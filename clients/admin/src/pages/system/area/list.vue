<script setup lang="ts">
import type { FormInstance, FormRules, UploadFile } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { AreasImportEditDto } from '@/api/generated/system'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import { UploadFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { AreaApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTreeTable from '@/components/table/ProTreeTable.vue'
import { useConfirmDelete, usePatchField } from '@/composables/useListHelpers'
import { DIALOG_WIDTH } from '@/constants/layout'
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
  hasChildren?: boolean
  isMatched?: boolean
  children?: AreaRow[]
  [key: string]: unknown
}

/** 文件导入作业进度（后端 AreaImportStatusDto 未进 Swagger schema，页面本地声明对齐字段） */
interface AreaImportStatus {
  status?: string
  inserted?: number
  updated?: number
  message?: string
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
  导入：文件上传走异步作业（Hangfire），前端轮询 taskId 展示进度；复制粘贴仅限小量自定义区划
*/
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const tableRef = ref<ProTreeTableExposed>()
const importFormRef = ref<FormInstance | null>(null)
const areaApi = createApi(AreaApi)

const { confirmDelete } = useConfirmDelete(proxy)

const datas = reactive<{
  loading: boolean
  showImportDialog: boolean
  importTab: string // 导入弹窗当前页签：file / text
  importFile: File | null // 待上传文件
  importTaskId: string // 异步导入任务标识
  importStatus: AreaImportStatus | null // 异步导入进度
  importing: boolean // 轮询进行中
  pollTimer: number | null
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
  importTab: 'file',
  importFile: null,
  importTaskId: '',
  importStatus: null,
  importing: false,
  pollTimer: null,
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
      { required: true, message: '请输入标准的JSON地区数据', trigger: 'blur' },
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
  { prop: 'keyword', label: '关键字', placeholder: '地区名称或行政区划代码' },
  {
    prop: 'level',
    label: '级别',
    type: 'select',
    placeholder: '级别',
    options: [
      { label: '省级', value: 1 },
      { label: '市级', value: 2 },
      { label: '区/县级', value: 3 },
      { label: '乡镇级', value: 4 },
    ],
  },
  {
    prop: 'isActive',
    label: '状态',
    type: 'select',
    placeholder: '状态',
    options: [
      { label: '启用', value: true },
      { label: '已废止', value: false },
    ],
  },
  { prop: 'parentId', label: '上级地区', slot: 'parentId', placeholder: '上级地区', width: 140 },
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
    successMsg: '已删除成功',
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
    proxy.$message.warning('请选择要删除的记录')
    return
  }
  confirmDelete({
    apiMethod: () => areaApi.apiAdminSystemAreasDelete(ids.join(',')),
    successMsg: '已删除成功',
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

// ============ 导入：文件上传（异步作业 + 轮询） ============

// 选择文件（el-upload 拖拽/点选回调；限制 .json，大小 ≤ 20MB）
function handleFileSelect(uploadFile: UploadFile) {
  const raw = uploadFile.raw
  if (!raw)
    return
  if (!raw.name.toLowerCase().endsWith('.json')) {
    proxy.$message.warning('请选择 .json 格式的文件')
    datas.importFile = null
    return
  }
  if (raw.size > 20 * 1024 * 1024) {
    proxy.$message.warning('文件过大（>20MB），请使用服务端脚本导入')
    datas.importFile = null
    return
  }
  datas.importFile = raw
}

// 提交文件导入：上传 → 拿到 taskId → 轮询状态
async function submitFileImport() {
  if (!datas.importFile) {
    proxy.$message.warning('请先选择 JSON 文件')
    return
  }
  datas.importing = true
  try {
    // 生成 API 的 multipart 签名：uploadFile 参数即为待上传文件，内部自动构建 FormData（字段名与后端 IFormFile 一致）
    const res = await areaApi.apiAdminSystemAreasImportFilePost(datas.importFile)
    const body = res.data as unknown as { taskId?: string }
    if (!body?.taskId) {
      throw new Error('导入任务未创建成功')
    }
    datas.importTaskId = body.taskId
    datas.importStatus = { status: 'running', message: '文件已上传，正在导入…' }
    startPoll()
  }
  catch {
    datas.importing = false
  }
}

// 轮询导入状态（每 2 秒），直到 done/failed
function startPoll() {
  stopPoll()
  datas.pollTimer = window.setInterval(async () => {
    try {
      const res = await areaApi.apiAdminSystemAreasImportStatusGet(datas.importTaskId)
      const status = res.data as unknown as AreaImportStatus
      datas.importStatus = status
      if (status.status === 'done') {
        stopPoll()
        datas.importing = false
        proxy.$message.success(status.message || '导入完成')
        datas.showImportDialog = false
        resetSearch()
      }
      else if (status.status === 'failed') {
        stopPoll()
        datas.importing = false
        proxy.$message.error(status.message || '导入失败')
      }
    }
    catch {
      // 网络抖动：继续轮询，不中断
    }
  }, 2000)
}

function stopPoll() {
  if (datas.pollTimer) {
    window.clearInterval(datas.pollTimer)
    datas.pollTimer = null
  }
}

// 取消/关闭导入弹窗时停止轮询
function closeImportDialog() {
  stopPoll()
  datas.showImportDialog = false
  datas.importing = false
  datas.importFile = null
  datas.importTaskId = ''
  datas.importStatus = null
}

// ============ 导入：复制粘贴（小量） ============

// 确认批量导入（复制粘贴）
async function submitPasteImport() {
  const valid = await importFormRef.value?.validate().catch(() => false)
  if (!valid)
    return

  try {
    await areaApi.apiAdminSystemAreasImportPost({ ...datas.importModel })
    proxy.$message.success('批量导入已成功')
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
  return ({ 1: '省级', 2: '市级', 3: '区/县级', 4: '乡镇级' } as Record<number, string>)[level ?? 0] || '—'
}

// 执行初始化方法
initData()
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '系统功能' }, { title: '地区管理' }]">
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
            placeholder="上级地区"
            :clearable="true"
          />
        </template>
        <template #actions>
          <el-button type="primary" icon="Plus" @click="openAddChild(null)">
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

        <el-table-column prop="name" label="地区名称" min-width="220">
          <template #default="scope">
            <span :class="{ 'is-disabled': scope.row.isActive === false }">{{ scope.row.name }}</span>
          </template>
        </el-table-column>

        <el-table-column prop="code" label="行政区划代码" width="140" align="center" />

        <el-table-column label="级别" width="100" align="center">
          <template #default="scope">
            <el-tag :type="levelTag(scope.row.level)" size="small" effect="plain">
              {{ levelText(scope.row.level) }}
            </el-tag>
          </template>
        </el-table-column>

        <el-table-column label="状态" width="90" align="center">
          <template #default="scope">
            <el-switch
              :model-value="scope.row.isActive !== false"
              :active-value="true"
              :inactive-value="false"
              @change="(val: boolean | number | string) => updateField(scope.row, '/isActive', val)"
            />
          </template>
        </el-table-column>

        <el-table-column label="排序" width="160" align="center">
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

        <el-table-column fixed="right" label="操作" width="160" align="center">
          <template #default="scope">
            <el-button size="small" icon="Edit" title="编辑" @click="openEdit(scope.row.id)" />
            <el-button size="small" icon="Plus" title="新增子级" @click="openAddChild(scope.row.id, scope.row.name)" />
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
    <el-dialog v-model="datas.showImportDialog" title="批量导入" :width="DIALOG_WIDTH.lg" append-to-body @closed="stopPoll">
      <el-tabs v-model="datas.importTab">
        <!-- 页签1：文件上传（异步作业） -->
        <el-tab-pane label="上传文件" name="file">
          <PageForm pure>
            <el-form label-width="100px">
              <el-form-item label="导入说明">
                <p class="grey" style="line-height:24px;">
                  标准行政区划数据（省市区）推荐上传 slightlee/regions-data 导出的 JSON 文件（数据来源：国家地名信息库，网址 https://github.com/slightlee/regions-data）。
                  支持扁平结构（含 code/name/parent_code/level 字段）或树形结构（含 children 字段）。
                </p>
                <p class="grey" style="line-height:24px;">
                  导入在后台异步执行，不会卡住页面；按行政区划代码幂等合并（存在则更新、不存在则新增），无 code 的记录作为自定义区划新增，不会被标准数据覆盖。完成后会提示「新增/更新」条数。
                </p>
              </el-form-item>
              <el-form-item label="选择文件">
                <el-upload
                  class="area-import-upload"
                  drag
                  accept=".json"
                  :auto-upload="false"
                  :show-file-list="false"
                  :disabled="datas.importing"
                  :on-change="handleFileSelect"
                >
                  <el-icon class="el-icon--upload">
                    <UploadFilled />
                  </el-icon>
                  <div class="el-upload__text">
                    {{ datas.importFile ? datas.importFile.name : '点击或拖拽 JSON 文件到此处' }}
                  </div>
                  <template #tip>
                    <div class="el-upload__tip">
                      仅支持 .json 文件，大小不超过 20MB
                    </div>
                  </template>
                </el-upload>
              </el-form-item>
              <el-form-item v-if="datas.importing || datas.importStatus" label="导入进度">
                <div style="width:100%">
                  <el-progress
                    v-if="datas.importStatus?.status === 'running'"
                    :percentage="50"
                    :indeterminate="true"
                    :duration="2"
                    :show-text="false"
                  />
                  <el-alert
                    v-if="datas.importStatus?.status === 'running'"
                    type="info"
                    :closable="false"
                    show-icon
                    :title="datas.importStatus.message || '正在导入，请稍候…'"
                  />
                  <el-alert
                    v-else-if="datas.importStatus?.status === 'done'"
                    type="success"
                    :closable="false"
                    show-icon
                    :title="datas.importStatus.message || '导入完成'"
                  />
                  <el-alert
                    v-else-if="datas.importStatus?.status === 'failed'"
                    type="error"
                    :closable="false"
                    show-icon
                    :title="datas.importStatus.message || '导入失败'"
                  />
                </div>
              </el-form-item>
            </el-form>
          </PageForm>
          <div class="dialog-footer" style="margin-top:18px;">
            <el-button type="primary" :loading="datas.importing" :disabled="!datas.importFile" @click="submitFileImport">
              上传并导入
            </el-button>
            <el-button type="warning" @click="closeImportDialog">
              关 闭
            </el-button>
          </div>
        </el-tab-pane>

        <!-- 页签2：复制粘贴（小量） -->
        <el-tab-pane label="复制粘贴" name="text">
          <PageForm pure>
            <el-form
              ref="importFormRef"
              :model="datas.importModel"
              :rules="datas.rules"
              label-width="100px"
            >
              <el-form-item label="导入说明">
                <p class="grey" style="line-height:24px;">
                  仅适用于小量自定义区划（建议 ≤ 1000 条）。标准数据量大，请改用「上传文件」页签。支持两种格式：扁平结构 {"code":"110000","name":"北京市","parent_code":null,"level":1}，或树形结构 {"code":"110000","name":"北京市","children":[...]}。
                </p>
              </el-form-item>
              <el-form-item label="JSON数据" prop="jsonData">
                <el-input v-model="datas.importModel.jsonData" type="textarea" :rows="12" show-word-limit placeholder="JSON地区数据，不可为空" />
              </el-form-item>
            </el-form>
          </PageForm>
          <div class="dialog-footer" style="margin-top:18px;">
            <el-button type="primary" @click="submitPasteImport">
              确 定
            </el-button>
            <el-button type="warning" @click="closeImportDialog">
              取 消
            </el-button>
          </div>
        </el-tab-pane>
      </el-tabs>
    </el-dialog>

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
</style>
