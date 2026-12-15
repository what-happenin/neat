<script setup lang="ts">
import { ElMessage, ElMessageBox } from 'element-plus'
import { computed, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import PageContainer from '@/components/layout/PageContainer.vue'
import { usePagination } from '@/composables/useListHelpers'
import DictDataDialog from './components/DictDataDialog.vue'
import DictTypeDialog from './components/DictTypeDialog.vue'

const { t } = useI18n()
const { p } = usePagination()

// ==================== 字典类型行 ====================
export interface DictTypeRow {
  id: number
  name: string
  code: string
  status: 0 | 1
  description?: string
  sortOrder: number
}

// ==================== 字典数据行 ====================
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

/**
 * 原型阶段内置 mock 字典数据集（接口上线后替换为 API 调用）。
 * 说明：本次按用户确认「页面内置 mock 数据」交付，搜索/分页/增删改均在内存生效、刷新还原；
 * 数据层独立于视图，后续接真实接口只需替换本区读取与写入。
 */
const mockTypes = reactive<DictTypeRow[]>([
  { id: 1, name: '用户性别', code: 'sys_user_sex', status: 1, description: '用户性别字典', sortOrder: 1 },
  { id: 2, name: '通知类型', code: 'sys_notice_type', status: 1, description: '通知类型字典', sortOrder: 2 },
  { id: 3, name: '帐号状态', code: 'sys_user_status', status: 1, description: '用户账号状态', sortOrder: 3 },
  { id: 4, name: '岗位类型', code: 'sys_position_type', status: 1, description: '岗位类型字典', sortOrder: 4 },
  { id: 5, name: '学历', code: 'sys_education', status: 0, description: '学历字典（演示停用态）', sortOrder: 5 },
  { id: 6, name: '登录方式', code: 'sys_login_type', status: 1, description: '登录类型字典', sortOrder: 6 },
  { id: 7, name: '是否', code: 'sys_yes_no', status: 1, description: '通用是否字典', sortOrder: 7 },
  { id: 8, name: '通用状态', code: 'sys_common_status', status: 1, description: '通用状态字典', sortOrder: 8 },
  { id: 9, name: '菜单可见', code: 'sys_menu_visible', status: 1, description: '菜单显示/隐藏', sortOrder: 9 },
  { id: 10, name: '文件类型', code: 'sys_file_type', status: 1, description: '文件类型字典', sortOrder: 10 },
  { id: 11, name: '操作类型', code: 'sys_oper_type', status: 1, description: '操作日志类型', sortOrder: 11 },
])

const mockData = reactive<DictDataRow[]>([
  { id: 101, typeCode: 'sys_user_sex', label: '男', value: '0', sortOrder: 1, isDefault: true, status: 1, description: '男性', listClass: 'default' },
  { id: 102, typeCode: 'sys_user_sex', label: '女', value: '1', sortOrder: 2, isDefault: false, status: 1, description: '女性', listClass: 'primary' },
  { id: 103, typeCode: 'sys_user_sex', label: '未知', value: '2', sortOrder: 3, isDefault: false, status: 1, description: '未知性别', listClass: 'info' },
  { id: 111, typeCode: 'sys_notice_type', label: '通知', value: '0', sortOrder: 1, isDefault: true, status: 1, description: '普通通知', listClass: 'primary' },
  { id: 112, typeCode: 'sys_notice_type', label: '公告', value: '1', sortOrder: 2, isDefault: false, status: 1, description: '全站公告', listClass: 'warning' },
  { id: 113, typeCode: 'sys_notice_type', label: '紧急', value: '2', sortOrder: 3, isDefault: false, status: 1, description: '紧急通知', listClass: 'danger' },
  { id: 121, typeCode: 'sys_user_status', label: '正常', value: '0', sortOrder: 1, isDefault: true, status: 1, description: '正常状态', listClass: 'success' },
  { id: 122, typeCode: 'sys_user_status', label: '停用', value: '1', sortOrder: 2, isDefault: false, status: 1, description: '停用状态', listClass: 'info' },
  { id: 123, typeCode: 'sys_user_status', label: '锁定', value: '2', sortOrder: 3, isDefault: false, status: 1, description: '锁定状态', listClass: 'danger' },
  { id: 124, typeCode: 'sys_user_status', label: '注销', value: '3', sortOrder: 4, isDefault: false, status: 0, description: '已注销', listClass: 'danger' },
  { id: 131, typeCode: 'sys_position_type', label: '管理岗', value: '0', sortOrder: 1, isDefault: true, status: 1, description: '管理类岗位', listClass: 'warning' },
  { id: 132, typeCode: 'sys_position_type', label: '技术岗', value: '1', sortOrder: 2, isDefault: false, status: 1, description: '技术类岗位', listClass: 'primary' },
  { id: 133, typeCode: 'sys_position_type', label: '职能岗', value: '2', sortOrder: 3, isDefault: false, status: 1, description: '职能类岗位', listClass: 'info' },
  { id: 141, typeCode: 'sys_education', label: '本科', value: '1', sortOrder: 1, isDefault: true, status: 1, description: '本科学历', listClass: 'primary' },
])

// ==================== 状态 ====================
const datas = reactive<{
  typeKeyword: string
  activeTypeCode: string
  dataKeyword: string
  dataStatus: number | null
  typeDialogVisible: boolean
  typeEditId: number
  dataDialogVisible: boolean
  dataEditId: number
}>({
  typeKeyword: '',
  activeTypeCode: '',
  dataKeyword: '',
  dataStatus: null,
  typeDialogVisible: false,
  typeEditId: 0,
  dataDialogVisible: false,
  dataEditId: 0,
})

// ==================== 左侧类型列表（搜索 + 分页 + 选中） ====================
const typePageIndex = ref(1)
const typePageSize = 10

const filteredTypes = computed<DictTypeRow[]>(() => {
  const kw = datas.typeKeyword.trim().toLowerCase()
  return mockTypes
    .filter(x => !kw || x.name.toLowerCase().includes(kw) || x.code.toLowerCase().includes(kw))
    .slice()
    .sort((a, b) => a.sortOrder - b.sortOrder)
})

/** 当前页类型行（类型分页 10 条/页） */
const paginatedTypes = computed<DictTypeRow[]>(() => {
  const start = (typePageIndex.value - 1) * typePageSize
  return filteredTypes.value.slice(start, start + typePageSize)
})

const activeType = computed<DictTypeRow | null>(
  () => filteredTypes.value.find(x => x.code === datas.activeTypeCode) ?? filteredTypes.value[0] ?? null,
)

function selectType(code: string) {
  datas.activeTypeCode = code
  datas.dataKeyword = ''
  datas.dataStatus = null
  p.pageIndex = 1
}

function resetTypeFilter() {
  datas.typeKeyword = ''
  typePageIndex.value = 1
}

/** 类型行状态切换（放入「更多」菜单） */
function toggleTypeStatus(row: DictTypeRow) {
  row.status = row.status === 1 ? 0 : 1
  ElMessage.success(row.status === 1 ? t('system.dict.statusEnable') : t('system.dict.statusDisable'))
}

// ==================== 右侧字典数据（搜索 + 分页） ====================
const filteredData = computed<DictDataRow[]>(() => {
  const code = activeType.value?.code ?? ''
  const kw = datas.dataKeyword.trim().toLowerCase()
  return mockData.filter((x) => {
    if (x.typeCode !== code)
      return false
    if (kw && !x.label.toLowerCase().includes(kw))
      return false
    if (datas.dataStatus !== null && datas.dataStatus !== undefined && x.status !== datas.dataStatus)
      return false
    return true
  })
})

const paginatedData = computed<DictDataRow[]>(() => {
  const start = (p.pageIndex - 1) * p.pageSize
  return filteredData.value.slice(start, start + p.pageSize)
})

/** 切换左侧类型时重置右侧分页 */
function ensureDataPage() {
  const maxPage = Math.max(1, Math.ceil(filteredData.value.length / p.pageSize))
  if (p.pageIndex > maxPage)
    p.pageIndex = maxPage
}

// 初始加载：默认选中第一行
function initData() {
  datas.activeTypeCode = activeType.value?.code ?? ''
  ensureDataPage()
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

function handleTypeSaved() {
  // 新增后自动选中新类型；编辑后保持当前选中
  ensureDataPage()
}

async function deleteType(row: DictTypeRow) {
  const hasData = mockData.some(x => x.typeCode === row.code)
  if (hasData) {
    ElMessage.error(t('system.dict.deleteTypeWithData'))
    return
  }
  const ok = await ElMessageBox.confirm(t('system.dict.confirmDeleteType'), t('common.tips'), {
    confirmButtonText: t('common.confirm'),
    cancelButtonText: t('common.cancel'),
    type: 'warning',
  }).then(() => true).catch(() => false)
  if (!ok)
    return
  const idx = mockTypes.findIndex(x => x.id === row.id)
  if (idx >= 0)
    mockTypes.splice(idx, 1)
  ElMessage.success(t('system.dict.deleteSuccess'))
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
  p.pageIndex = 1
  ensureDataPage()
}

async function deleteData(row: DictDataRow) {
  const ok = await ElMessageBox.confirm(t('system.dict.confirmDeleteData'), t('common.tips'), {
    confirmButtonText: t('common.confirm'),
    cancelButtonText: t('common.cancel'),
    type: 'warning',
  }).then(() => true).catch(() => false)
  if (!ok)
    return
  const idx = mockData.findIndex(x => x.id === row.id)
  if (idx >= 0)
    mockData.splice(idx, 1)
  ElMessage.success(t('system.dict.deleteSuccess'))
}

/** 状态标签（字典数据无 listClass 兜底 default） */
function statusTagType(status: 0 | 1): 'success' | 'info' {
  return status === 1 ? 'success' : 'info'
}

onMounted(() => {
  initData()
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
            @input="typePageIndex = 1"
            @keyup.enter="typePageIndex = 1"
          />
          <el-button icon="Search" @click="typePageIndex = 1" />
          <el-button icon="RefreshLeft" @click="resetTypeFilter" />
        </div>
        <el-scrollbar class="dict-types__list">
          <div
            v-for="row in paginatedTypes"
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
          <div v-if="!filteredTypes.length" class="dict-types__empty">
            {{ $t('system.dict.noTypes') }}
          </div>
        </el-scrollbar>
        <div class="dict-types__pagination">
          <el-pagination
            v-model:current-page="typePageIndex"
            :page-size="typePageSize"
            :total="filteredTypes.length"
            layout="prev, pager, next, total"
            small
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
          <el-button type="primary" icon="Search" @click="p.pageIndex = 1">
            {{ $t('system.dict.searchQuery') }}
          </el-button>
          <el-button icon="RefreshLeft" @click="datas.dataKeyword = ''; datas.dataStatus = null; p.pageIndex = 1">
            {{ $t('system.dict.searchReset') }}
          </el-button>
        </div>

        <!-- 数据表格 -->
        <el-table v-loading="false" :data="paginatedData" border stripe :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }">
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
            :total="filteredData.length"
            :page-sizes="[20, 30, 50]"
            layout="total, sizes, prev, pager, next, jumper"
          />
        </div>
      </el-card>
    </div>

    <!-- 类型弹窗 + 数据弹窗 -->
    <DictTypeDialog
      v-model="datas.typeDialogVisible"
      :edit-id="datas.typeEditId"
      :types="mockTypes"
      @saved="handleTypeSaved"
    />
    <DictDataDialog
      v-model="datas.dataDialogVisible"
      :edit-id="datas.dataEditId"
      :type-code="activeType?.code ?? ''"
      :data-rows="mockData"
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
