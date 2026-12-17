<script setup lang="ts">
import type { DictDataDto, DictTypeDto } from '@/api/generated/system'
import { ElMessage, ElMessageBox } from 'element-plus'
import { onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { DictApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import { usePagination } from '@/composables/useListHelpers'
import DictDataDialog from './components/DictDataDialog.vue'
import DictTypeDialog from './components/DictTypeDialog.vue'

const { t } = useI18n()
const { p } = usePagination()

// ==================== 字典类型行（UI 形态：status 0|1） ====================
export interface DictTypeRow {
  id: number
  name: string
  code: string
  status: 0 | 1
  description?: string
  sortOrder: number
}

// ==================== 字典数据行（UI 形态：status 0|1） ====================
export interface DictDataRow {
  id: number
  typeCode: string
  label: string
  value: string
  sortOrder: number
  isDefault: boolean
  status: 0 | 1
  description?: string
  listClass: string
}

/** 后端 DTO → 页面行（isActive bool → status 0|1） */
function toTypeRow(dto: DictTypeDto): DictTypeRow {
  return {
    id: dto.id ?? 0,
    name: dto.name,
    code: dto.code,
    status: dto.isActive ? 1 : 0,
    description: dto.description || undefined,
    sortOrder: dto.sortOrder ?? 0,
  }
}

/** 后端 DTO → 页面行（isActive bool → status 0|1） */
function toDataRow(dto: DictDataDto): DictDataRow {
  return {
    id: dto.id ?? 0,
    typeCode: dto.typeCode,
    label: dto.label,
    value: dto.value,
    sortOrder: dto.sortOrder ?? 0,
    isDefault: dto.isDefault ?? false,
    status: dto.isActive ? 1 : 0,
    description: dto.description || undefined,
    listClass: dto.listClass || 'default',
  }
}

/** 解析 x-pagination 响应头的 totalCount */
function parseTotal(res: { headers?: Record<string, unknown> }): number {
  const raw = res.headers?.['x-pagination']
  if (!raw)
    return 0
  try {
    const obj = JSON.parse(String(raw)) as { totalCount?: number }
    return obj.totalCount ?? 0
  }
  catch {
    return 0
  }
}

const dictApi = createApi(DictApi)

// ==================== 状态 ====================
const datas = reactive<{
  typeLoading: boolean
  typeKeyword: string
  activeTypeCode: string
  dataLoading: boolean
  dataKeyword: string
  dataStatus: number | null
  typeDialogVisible: boolean
  typeEditId: number
  dataDialogVisible: boolean
  dataEditId: number
}>({
  typeLoading: false,
  typeKeyword: '',
  activeTypeCode: '',
  dataLoading: false,
  dataKeyword: '',
  dataStatus: null,
  typeDialogVisible: false,
  typeEditId: 0,
  dataDialogVisible: false,
  dataEditId: 0,
})

// ==================== 左侧类型列表（服务端搜索 + 分页） ====================
const typePageIndex = ref(1)
const typePageSize = 10
const typesList = ref<DictTypeRow[]>([])
const typeTotal = ref(0)
// 请求序号守卫：快速搜索/翻页时丢弃过期响应，避免旧数据覆盖新数据
let typesReqSeq = 0

const activeType = ref<DictTypeRow | null>(null)

async function loadTypes(): Promise<void> {
  const seq = ++typesReqSeq
  datas.typeLoading = true
  try {
    const res = await dictApi.apiAdminSystemDictsTypesGet(
      typePageIndex.value,
      typePageSize,
      datas.typeKeyword.trim() || undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
    )
    if (seq !== typesReqSeq)
      return
    typesList.value = (res.data ?? []).map(toTypeRow)
    typeTotal.value = parseTotal(res)
    // 同步激活类型：优先保持现有选中；选中行不在当前页（翻页/搜索过滤）时回退首个可见行；列表空则清空
    const prevCode = datas.activeTypeCode
    const found = typesList.value.find(r => r.code === datas.activeTypeCode)
    if (!datas.activeTypeCode)
      datas.activeTypeCode = typesList.value[0]?.code ?? ''
    else if (!found && typesList.value.length > 0)
      datas.activeTypeCode = typesList.value[0]!.code
    else if (typesList.value.length === 0)
      datas.activeTypeCode = ''
    activeType.value = typesList.value.find(r => r.code === datas.activeTypeCode) ?? null
    if (prevCode !== datas.activeTypeCode)
      await loadData()
  }
  catch {
    if (seq !== typesReqSeq)
      return
    typesList.value = []
    typeTotal.value = 0
  }
  finally {
    if (seq === typesReqSeq)
      datas.typeLoading = false
  }
}

function searchTypes() {
  typePageIndex.value = 1
  loadTypes()
}

function resetTypeFilter() {
  datas.typeKeyword = ''
  typePageIndex.value = 1
  loadTypes()
}

function selectType(code: string) {
  const found = typesList.value.find(r => r.code === code)
  if (!found)
    return
  datas.activeTypeCode = code
  activeType.value = found
  datas.dataKeyword = ''
  datas.dataStatus = null
  p.pageIndex = 1
  loadData()
}

/** 类型行状态切换（放入「更多」菜单，PATCH IsActive） */
async function toggleTypeStatus(row: DictTypeRow) {
  const next = row.status !== 1
  try {
    await dictApi.apiAdminSystemDictsTypesIdPatch(row.id, [{ op: 'replace', path: '/isActive', value: next }])
    ElMessage.success(next ? t('system.dict.statusEnable') : t('system.dict.statusDisable'))
    await loadTypes()
  }
  catch {
    // 失败提示由 http 拦截器统一弹出
  }
}

// ==================== 右侧字典数据（服务端搜索 + 分页） ====================
const dataList = ref<DictDataRow[]>([])
const dataTotal = ref(0)
// 请求序号守卫：快速切换类型/搜索时丢弃过期响应
let dataReqSeq = 0

async function loadData(): Promise<void> {
  const seq = ++dataReqSeq
  if (!datas.activeTypeCode) {
    // 空态：取消旧请求的过期赋值
    if (seq === dataReqSeq) {
      dataList.value = []
      dataTotal.value = 0
    }
    return
  }
  datas.dataLoading = true
  try {
    // Element Plus 清空 select 后值为 ''，需按 number 判定下发；非 number（null/undefined/''）一律不过滤
    const isActive = typeof datas.dataStatus === 'number' ? datas.dataStatus === 1 : undefined
    const res = await dictApi.apiAdminSystemDictsDataGet(
      p.pageIndex,
      p.pageSize,
      datas.activeTypeCode,
      datas.dataKeyword.trim() || undefined,
      isActive,
      undefined,
      undefined,
      undefined,
      undefined,
    )
    if (seq !== dataReqSeq)
      return
    dataList.value = (res.data ?? []).map(toDataRow)
    dataTotal.value = parseTotal(res)
  }
  catch {
    if (seq !== dataReqSeq)
      return
    dataList.value = []
    dataTotal.value = 0
  }
  finally {
    if (seq === dataReqSeq)
      datas.dataLoading = false
  }
}

function searchData() {
  p.pageIndex = 1
  loadData()
}

function resetDataSearch() {
  datas.dataKeyword = ''
  datas.dataStatus = null
  p.pageIndex = 1
  loadData()
}

// ==================== 类型增删改 ====================
function openTypeAdd() {
  datas.typeEditId = 0
  datas.typeDialogVisible = true
}

function openTypeEdit(row: DictTypeRow) {
  datas.typeEditId = row.id
  datas.typeDialogVisible = true
}

function handleTypeSaved(dto?: DictTypeDto) {
  // 新类型若落在当前页则自动选中；编辑保持当前选中
  loadTypes().then(() => {
    if (dto?.code) {
      const found = typesList.value.find(r => r.code === dto.code)
      if (found)
        selectType(found.code)
    }
  })
}

async function deleteType(row: DictTypeRow) {
  const ok = await ElMessageBox.confirm(t('system.dict.confirmDeleteType'), t('common.tips'), {
    confirmButtonText: t('common.confirm'),
    cancelButtonText: t('common.cancel'),
    type: 'warning',
  }).then(() => true).catch(() => false)
  if (!ok)
    return
  try {
    await dictApi.apiAdminSystemDictsTypesIdDelete(row.id)
    if (datas.activeTypeCode === row.code) {
      datas.activeTypeCode = ''
      activeType.value = null
    }
    ElMessage.success(t('system.dict.deleteSuccess'))
    await loadTypes()
  }
  catch {
    // 类型下有数据时后端返回 400，拦截提示由 http 拦截器统一弹出
  }
}

/** 类型行内「更多」菜单命令 */
function onMoreCommand(cmd: string, row: DictTypeRow) {
  if (cmd === 'edit')
    openTypeEdit(row)
  else if (cmd === 'status')
    toggleTypeStatus(row)
  else if (cmd === 'delete')
    deleteType(row)
}

// ==================== 数据增删改 ====================
function openDataAdd() {
  if (!activeType.value) {
    ElMessage.warning(t('system.dict.selectDeleteHint'))
    return
  }
  datas.dataEditId = 0
  datas.dataDialogVisible = true
}

function openDataEdit(row: DictDataRow) {
  datas.dataEditId = row.id
  datas.dataDialogVisible = true
}

function handleDataSaved() {
  const isAdd = datas.dataEditId === 0
  if (isAdd)
    p.pageIndex = 1
  loadData()
}

async function deleteData(row: DictDataRow) {
  const ok = await ElMessageBox.confirm(t('system.dict.confirmDeleteData'), t('common.tips'), {
    confirmButtonText: t('common.confirm'),
    cancelButtonText: t('common.cancel'),
    type: 'warning',
  }).then(() => true).catch(() => false)
  if (!ok)
    return
  try {
    await dictApi.apiAdminSystemDictsDataIdDelete(row.id)
    ElMessage.success(t('system.dict.deleteSuccess'))
    await loadData()
  }
  catch {
    // 失败提示由 http 拦截器统一弹出
  }
}

/** 状态标签（字典数据无 listClass 兜底 default） */
function statusTagType(status: 0 | 1): 'success' | 'info' {
  return status === 1 ? 'success' : 'info'
}

onMounted(() => {
  loadTypes()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: $t('menu.sys_root') }, { title: $t('system.dict.title') }]">
    <div class="dict-layout">
      <!-- 左侧：字典类型面板（400px，搜索 + 分页列表 + 选中高亮） -->
      <el-card shadow="never" class="dict-types">
        <div class="dict-types__head">
          <span class="dict-types__title">{{ $t('system.dict.typePanelTitle') }}</span>
          <el-button v-permission="'system:dict:add'" type="primary" icon="Plus" @click="openTypeAdd">
            {{ $t('system.dict.typeAdd') }}
          </el-button>
        </div>
        <div class="dict-types__search">
          <el-input
            v-model="datas.typeKeyword"
            :placeholder="$t('system.dict.typePlaceholderCode')"
            clearable
            @keyup.enter="searchTypes"
          />
          <el-button icon="Search" @click="searchTypes" />
          <el-button icon="RefreshLeft" @click="resetTypeFilter" />
        </div>
        <el-scrollbar class="dict-types__list">
          <div
            v-for="row in typesList"
            :key="row.id"
            class="dict-type-item"
            :class="{ 'is-active': activeType?.id === row.id }"
            role="button"
            tabindex="0"
            @click="selectType(row.code)"
            @keydown.enter="selectType(row.code)"
          >
            <div class="dict-type-item__main">
              <div class="dict-type-item__name">
                {{ row.name }}
              </div>
              <div class="dict-type-item__code">
                {{ row.code }}
              </div>
            </div>
            <el-dropdown trigger="click" class="dict-type-item__more" @command="(cmd: string) => onMoreCommand(cmd, row)">
              <el-icon class="dict-type-item__more-icon">
                <MoreFilled />
              </el-icon>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item v-permission="'system:dict:edit'" command="edit" icon="Edit">
                    {{ $t('system.dict.edit') }}
                  </el-dropdown-item>
                  <el-dropdown-item v-permission="'system:dict:delete'" command="delete" icon="Delete">
                    {{ $t('system.dict.delete') }}
                  </el-dropdown-item>
                  <el-dropdown-item v-permission="'system:dict:edit'" command="status" :icon="row.status === 1 ? 'CircleClose' : 'CircleCheck'" divided>
                    {{ row.status === 1 ? $t('system.dict.statusDisable') : $t('system.dict.statusEnable') }}
                  </el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </div>
          <div v-if="!typesList.length && !datas.typeLoading" class="dict-types__empty">
            {{ $t('system.dict.noTypes') }}
          </div>
        </el-scrollbar>
        <div class="dict-types__pagination">
          <el-pagination
            v-model:current-page="typePageIndex"
            :page-size="typePageSize"
            :total="typeTotal"
            layout="prev, pager, next, total"
            small
            @current-change="loadTypes"
          />
        </div>
      </el-card>

      <!-- 右侧：字典数据卡片 -->
      <el-card shadow="never" class="dict-data">
        <template #header>
          <div class="dict-data__head">
            <span class="card-title">
              {{ $t('system.dict.dataPanelTitle') }}
              <span v-if="activeType" class="dict-data__head-code">{{ activeType.name }}（{{ activeType.code }}）</span>
            </span>
            <el-button v-permission="'system:dict:add'" type="primary" icon="Plus" @click="openDataAdd">
              {{ $t('system.dict.dataAdd') }}
            </el-button>
          </div>
        </template>

        <!-- 搜索区 -->
        <div class="dict-data__search">
          <el-input
            v-model="datas.dataKeyword"
            :placeholder="$t('system.dict.dataPlaceholderLabel')"
            clearable
            class="dict-data__search-keyword"
            @keyup.enter="searchData"
          />
          <el-select
            v-model="datas.dataStatus"
            :placeholder="$t('system.dict.status')"
            clearable
            class="dict-data__search-status"
          >
            <el-option :label="$t('system.dict.statusEnable')" :value="1" />
            <el-option :label="$t('system.dict.statusDisable')" :value="0" />
          </el-select>
          <el-button type="primary" icon="Search" @click="searchData">
            {{ $t('system.dict.searchQuery') }}
          </el-button>
          <el-button icon="RefreshLeft" @click="resetDataSearch">
            {{ $t('system.dict.searchReset') }}
          </el-button>
        </div>

        <!-- 数据表格 -->
        <el-table v-loading="datas.dataLoading" :data="dataList" border stripe :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }">
          <el-table-column type="index" :label="$t('common.index')" width="70" align="center" :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1" />
          <el-table-column prop="label" :label="$t('system.dict.columnLabel')" min-width="120" show-overflow-tooltip />
          <el-table-column prop="value" :label="$t('system.dict.columnValue')" min-width="120" show-overflow-tooltip />
          <el-table-column prop="sortOrder" :label="$t('system.dict.columnSort')" width="90" align="center" />
          <el-table-column prop="isDefault" :label="$t('system.dict.columnIsDefault')" width="100" align="center">
            <template #default="scope">
              <el-tag v-if="scope.row.isDefault" size="small" type="success">
                {{ $t('system.dict.isDefaultYes') }}
              </el-tag>
              <span v-else class="muted">{{ $t('system.dict.isDefaultNo') }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="status" :label="$t('system.dict.columnStatus')" width="100" align="center">
            <template #default="scope">
              <el-tag :type="statusTagType(scope.row.status)" size="small">
                {{ scope.row.status === 1 ? $t('system.dict.statusEnable') : $t('system.dict.statusDisable') }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="description" :label="$t('system.dict.columnDescription')" min-width="140" show-overflow-tooltip />
          <el-table-column fixed="right" :label="$t('common.operator')" width="130" align="center">
            <template #default="scope">
              <el-button v-permission="'system:dict:edit'" size="small" icon="Edit" :title="$t('system.dict.edit')" @click="openDataEdit(scope.row)" />
              <el-button
                v-permission="'system:dict:delete'"
                size="small"
                type="danger"
                plain
                icon="Delete"
                :title="$t('system.dict.delete')"
                @click="deleteData(scope.row)"
              />
            </template>
          </el-table-column>
          <template #empty>
            <span class="muted">{{ $t('system.dict.empty') }}</span>
          </template>
        </el-table>

        <!-- 分页 -->
        <div class="dict-data__pagination">
          <el-pagination
            v-model:current-page="p.pageIndex"
            v-model:page-size="p.pageSize"
            :total="dataTotal"
            :page-sizes="[20, 30, 50]"
            layout="total, sizes, prev, pager, next, jumper"
            @current-change="loadData"
            @size-change="loadData"
          />
        </div>
      </el-card>
    </div>

    <!-- 类型弹窗 + 数据弹窗 -->
    <DictTypeDialog
      v-model="datas.typeDialogVisible"
      :edit-id="datas.typeEditId"
      :types="typesList"
      @saved="handleTypeSaved"
    />
    <DictDataDialog
      v-model="datas.dataDialogVisible"
      :edit-id="datas.dataEditId"
      :type-code="activeType?.code ?? ''"
      :data-rows="dataList"
      @saved="handleDataSaved"
    />
  </PageContainer>
</template>

<style scoped lang="scss">
.dict-layout {
  display: grid;
  grid-template-columns: 400px minmax(0, 1fr);
  gap: 16px;
  align-items: start;
}

// 左侧类型面板
.dict-types {
  position: sticky;
  top: 16px;

  :deep(.el-card__body) {
    padding: 12px;
    display: flex;
    flex-direction: column;
    gap: 10px;
  }

  &__head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 0 2px;
  }

  &__title {
    font-size: 15px;
    font-weight: 600;
    color: var(--el-text-color-primary);
  }

  &__search {
    display: grid;
    grid-template-columns: minmax(0, 1fr) auto auto;
    gap: 8px;
  }

  &__list {
    max-height: calc(100vh - 360px);
  }

  &__empty {
    padding: 24px 8px;
    text-align: center;
    font-size: 13px;
    color: var(--el-text-color-secondary);
  }

  &__pagination {
    display: flex;
    justify-content: center;
    border-top: 1px solid var(--el-border-color-lighter);
    padding-top: 10px;
  }
}

.dict-type-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px 10px;
  border-radius: 8px;
  cursor: pointer;
  transition: background-color .2s ease;

  &:hover {
    background: var(--el-fill-color-light);
  }

  &.is-active {
    background: var(--el-color-primary-light-9);
  }

  &__main {
    flex: 1;
    min-width: 0;
  }

  &__name {
    font-size: 14px;
    font-weight: 600;
    color: var(--el-text-color-primary);
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
  }

  &__code {
    margin-top: 2px;
    font-size: 12px;
    color: var(--el-text-color-secondary);
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
  }

  &__more {
    flex-shrink: 0;
  }

  &__more-icon {
    font-size: 16px;
    color: var(--el-text-color-secondary);
    cursor: pointer;
  }
}

// 右侧数据卡
.dict-data {
  min-width: 0;

  :deep(.el-card__header) {
    padding: 12px 16px;
  }

  &__head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
  }

  &__head-code {
    margin-left: 8px;
    font-size: 13px;
    font-weight: 400;
    color: var(--el-text-color-secondary);
  }

  &__search {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 10px;
    margin-bottom: 14px;

    &-keyword {
      width: 220px;
    }

    &-status {
      width: 140px;
    }
  }

  &__pagination {
    display: flex;
    justify-content: flex-end;
    margin-top: 14px;
  }
}

.card-title {
  font-weight: 600;
  font-size: 15px;
  color: var(--el-text-color-primary);
}

.muted {
  color: var(--el-text-color-secondary);
  font-size: 13px;
}

// 响应式：窄屏下左侧置顶
@media (max-width: 992px) {
  .dict-layout {
    grid-template-columns: 1fr;
  }

  .dict-types {
    position: static;
  }
}
</style>
