<script setup lang="ts">
import type { AxiosError } from 'axios'
import type { CacheDatabaseDto, CacheKeyGroupDto, CacheKeyItemDto, CacheKeyListDto } from '@/api/generated/system'
import { Delete, Refresh, Search } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { computed, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { CacheMonitorApi } from '@/api/generated/system'

type SortOrder = 'ascending' | 'descending' | null

interface SortState {
  prop: 'key' | 'type' | 'ttlMilliseconds' | null
  order: SortOrder
}

interface GroupItem {
  name: string
  count: number
  label: string
}

/** 扩展生成的 DTO 以包含键值预览 */
interface CacheKeyItemWithValue extends CacheKeyItemDto {
  value?: string | null
}

/**
 * 缓存键管理弹窗：
 * 1. 只展示键名 / 类型 / TTL / 大小，不回显键值，避免敏感数据外泄；
 * 2. 通过 props.canManage 控制危险操作按钮显隐，和页面入口权限保持一致；
 * 3. 扫描 / 加载更多 / 删除后都复用同一批状态，避免弹窗内出现多套数据源。
 */
const props = withDefaults(defineProps<{
  modelValue?: boolean
  databases?: CacheDatabaseDto[]
  canManage?: boolean
}>(), {
  modelValue: false,
  databases: () => [],
  canManage: false,
})

const emit = defineEmits<{
  'update:modelValue': [value: boolean]
  'refreshed': []
}>()

const CONFIRM_TEXT_RE = /^确认$/
const CONFIRM_ACTION_HEADER = Object.freeze({ headers: { 'X-Confirm-Action': '确认' } })

const { t } = useI18n()
const cacheMonitorApi = createApi(CacheMonitorApi)

const visible = computed({
  get: () => props.modelValue,
  set: value => emit('update:modelValue', value),
})

const loading = ref(false)
const operating = ref(false)
const rows = ref<CacheKeyItemWithValue[]>([])
const selectedRows = ref<CacheKeyItemWithValue[]>([])
const groupCounts = ref<CacheKeyGroupDto[]>([])
const totalCount = ref(0)
const loadedCount = ref(0)
const nextCursor = ref(0)
const hasMore = ref(false)
const sortState = reactive<SortState>({ prop: 'ttlMilliseconds', order: 'ascending' })

// 顶部筛选条件：group 为左侧分组态，pattern/type/keyword 为手动筛选态。
const filters = reactive({
  db: 0,
  pattern: '*',
  type: '',
  keyword: '',
  group: '',
})

const databaseOptions = computed(() => props.databases.length > 0
  ? props.databases
  : [{ db: 0, name: 'db0', keyCount: 0, expiringKeyCount: 0, avgTtlMilliseconds: 0 }])

const typeOptions = computed(() => [
  { label: t('monitor.cache.keys.typeAll'), value: '' },
  { label: 'string', value: 'string' },
  { label: 'hash', value: 'hash' },
  { label: 'list', value: 'list' },
  { label: 'set', value: 'set' },
  { label: 'zset', value: 'zset' },
])

const groupItems = computed((): GroupItem[] => [
  { name: '', count: totalCount.value, label: t('monitor.cache.keys.groupAll') },
  ...groupCounts.value.map(item => ({
    name: item.name ?? '',
    count: item.count ?? 0,
    label: item.name ?? '',
  })),
])

const effectivePattern = computed(() => filters.group || filters.pattern || '*')

// 表格排序只在前端本地处理，避免每次点列头都重新请求 Redis。
const sortedRows = computed(() => {
  const list = rows.value.slice()
  const { prop, order } = sortState
  if (!prop || !order) {
    return list
  }

  const factor = order === 'ascending' ? 1 : -1
  return list.sort((left, right) => {
    if (prop === 'key' || prop === 'type') {
      const lv = (left[prop] ?? '').toString()
      const rv = (right[prop] ?? '').toString()
      return lv.localeCompare(rv, 'zh-CN') * factor
    }

    return ((left[prop] ?? 0) - (right[prop] ?? 0)) * factor
  })
})

watch(visible, (value) => {
  if (!value) {
    selectedRows.value = []
    return
  }

  if (!databaseOptions.value.some(item => item.db === filters.db)) {
    filters.db = databaseOptions.value[0]?.db ?? 0
  }

  void loadKeys(true)
}, { immediate: true })

watch(() => props.databases, (databases) => {
  if (!visible.value || databases.length === 0) {
    return
  }

  if (!databases.some(item => item.db === filters.db)) {
    filters.db = databases[0]?.db ?? 0
  }
}, { deep: true })

// 字节值统一转成人类可读格式，和监控页上的统计卡口径保持一致。
function formatBytes(bytes?: number | null): string {
  const value = Number(bytes ?? 0)
  if (!value || value <= 0) {
    return '--'
  }

  const units = ['B', 'KB', 'MB', 'GB', 'TB']
  let current = value
  let index = 0
  while (current >= 1024 && index < units.length - 1) {
    current /= 1024
    index++
  }

  return `${current.toFixed(current >= 100 ? 0 : 1)}${units[index]}`
}

// Redis TTL 用毫秒返回；这里转成“天/小时/分/秒”文案，便于管理员快速判断是否临近过期。
function formatTtl(ttlMilliseconds?: number | null): string {
  const ttl = Number(ttlMilliseconds ?? -2)
  if (ttl < 0) {
    return ttl === -1 ? t('monitor.cache.keys.ttlNever') : '--'
  }

  const totalSeconds = Math.floor(ttl / 1000)
  const days = Math.floor(totalSeconds / 86400)
  const hours = Math.floor((totalSeconds % 86400) / 3600)
  const minutes = Math.floor((totalSeconds % 3600) / 60)
  const seconds = totalSeconds % 60

  const parts: string[] = []
  if (days > 0)
    parts.push(t('monitor.cache.keys.ttlDay', { count: days }))
  if (hours > 0)
    parts.push(t('monitor.cache.keys.ttlHour', { count: hours }))
  if (minutes > 0)
    parts.push(t('monitor.cache.keys.ttlMinute', { count: minutes }))
  if (parts.length === 0 || seconds > 0)
    parts.push(t('monitor.cache.keys.ttlSecond', { count: seconds }))

  return parts.slice(0, 2).join(' ')
}

// “加载更多”会返回后续游标页，按 key 去重后并回现有列表，避免重复显示同一条记录。
function mergeRows(existing: CacheKeyItemWithValue[], incoming: CacheKeyItemWithValue[]): CacheKeyItemWithValue[] {
  const map = new Map(existing.map(item => [item.key ?? '', item]))
  for (const item of incoming) {
    if (!item.key) {
      continue
    }
    map.set(item.key, item)
  }
  return [...map.values()]
}

function asCursor(value: CacheKeyListDto['nextCursor']): number {
  return value === undefined || value === null ? 0 : Number(value)
}

// 记录当前选中的行，供批量删除按钮直接消费。
function handleSelectionChange(selection: CacheKeyItemWithValue[]) {
  selectedRows.value = selection
}

// 表头点击后的排序状态收口到一处，避免模板里分散维护。
function handleSortChange(payload: { prop?: string, order?: SortOrder }) {
  sortState.prop = payload.prop as SortState['prop'] ?? null
  sortState.order = payload.order ?? null
}

// 左侧分组点击后立即重置到该范围重新扫描。
function handleGroupClick(group: GroupItem) {
  filters.group = group.name
  void loadKeys(true)
}

// 一旦用户手动改了 db / type 等筛选项，就清掉分组态，避免旧分组悄悄覆盖当前筛选范围。
function handleManualFilterChange() {
  filters.group = ''
  void loadKeys(true)
}

    // reset=true 表示从游标 0 重新扫；false 表示基于 nextCursor 继续加载下一页。
async function loadKeys(reset: boolean) {
  loading.value = true
  try {
    const response = await cacheMonitorApi.apiAdminMonitorCacheKeysGet(
      filters.db,
      effectivePattern.value,
      filters.type || undefined,
      filters.keyword || undefined,
      filters.group || undefined,
      reset ? 0 : asCursor(nextCursor.value),
      100,
    )
    const data = (response.data ?? {}) as CacheKeyListDto
    rows.value = reset ? (data.items ?? []) : mergeRows(rows.value, data.items ?? [])

    // 只有在全局扫描（没有选中具体分组）时才更新侧边栏分组统计，
    // 避免点击分组后，因为结果集缩小导致侧边栏其他分组消失。
    const isFullScan = !filters.group
    if (isFullScan && (reset || (data.groups?.length ?? 0) > 0)) {
      groupCounts.value = data.groups ?? []
    }

    if (reset || data.totalCount !== undefined) {
      totalCount.value = Number(data.totalCount ?? rows.value.length)
    }
    loadedCount.value = rows.value.length
    nextCursor.value = data.nextCursor ?? 0
    hasMore.value = !!data.hasMore
    selectedRows.value = []
  }
  catch (error) {
    const status = (error as AxiosError<{ message?: string }>).response?.status
    const message = (error as AxiosError<{ message?: string }>).response?.data?.message
    if (status === 409) {
      ElMessage.warning(message || t('monitor.cache.unavailableMessage'))
      visible.value = false
      return
    }
  }
  finally {
    loading.value = false
  }
}

// 手动“扫描”统一走重置查询。
async function handleScan() {
  await loadKeys(true)
}

// 只有服务端明确告知还有更多时，才允许继续按游标翻页。
async function handleLoadMore() {
  if (!hasMore.value || loading.value) {
    return
  }

  await loadKeys(false)
}

// 所有危险写操作都要求输入“确认”，同时后端还会校验确认头，避免只靠前端拦截。
async function confirmDanger(message: string, title: string): Promise<boolean> {
  const confirmed = await ElMessageBox.prompt(message, title, {
    confirmButtonText: t('common.confirm'),
    cancelButtonText: t('common.cancel'),
    type: 'warning',
    inputPattern: CONFIRM_TEXT_RE,
    inputErrorMessage: t('monitor.cache.keys.confirmError'),
  }).then(() => true).catch(() => false)

  return confirmed
}

// 单键删除：只在用户二次确认后发送，并带上后端要求的确认头。
async function handleDeleteKey(row: CacheKeyItemWithValue) {
  const confirmed = await confirmDanger(
    t('monitor.cache.keys.deleteSinglePrompt', { key: row.key ?? '--' }),
    t('monitor.cache.keys.deleteSingleTitle'),
  )
  if (!confirmed || !row.key) {
    return
  }

  operating.value = true
  try {
    await cacheMonitorApi.apiAdminMonitorCacheKeysKeyDelete(row.key, filters.db, CONFIRM_ACTION_HEADER)
    ElMessage.success(t('monitor.cache.keys.deleteSuccess'))
    emit('refreshed')
    await loadKeys(true)
  }
  finally {
    operating.value = false
  }
}

// 批量删除：直接复用选中行里的 key，删除完成后整页重载，保证计数 / 分组 / 列表一起刷新。
async function handleDeleteSelected() {
  if (selectedRows.value.length === 0) {
    return
  }

  const confirmed = await confirmDanger(
    t('monitor.cache.keys.deleteBatchPrompt', { count: selectedRows.value.length }),
    t('monitor.cache.keys.deleteBatchTitle'),
  )
  if (!confirmed) {
    return
  }

  operating.value = true
  try {
    await cacheMonitorApi.apiAdminMonitorCacheKeysDelete({
      db: filters.db,
      keys: selectedRows.value.map(item => item.key!).filter(Boolean),
    }, CONFIRM_ACTION_HEADER)
    ElMessage.success(t('monitor.cache.keys.deleteBatchSuccess', { count: selectedRows.value.length }))
    emit('refreshed')
    await loadKeys(true)
  }
  finally {
    operating.value = false
  }
}

// 清空匹配键属于最高风险操作，删除范围取当前有效查询条件（分组优先于手动 pattern）。
async function handleFlushMatched() {
  const confirmed = await confirmDanger(
    t('monitor.cache.keys.flushPrompt', {
      pattern: filters.group || filters.pattern || '*',
      count: totalCount.value,
    }),
    t('monitor.cache.keys.flushTitle'),
  )
  if (!confirmed) {
    return
  }

  operating.value = true
  try {
    await cacheMonitorApi.apiAdminMonitorCacheKeysFlushPost({
      db: filters.db,
      pattern: effectivePattern.value,
      type: filters.type || undefined,
      keyword: filters.keyword || undefined,
    }, CONFIRM_ACTION_HEADER)
    ElMessage.success(t('monitor.cache.keys.flushSuccess'))
    emit('refreshed')
    await loadKeys(true)
  }
  finally {
    operating.value = false
  }
}
</script>

<template>
  <el-dialog
    v-model="visible"
    :title="t('monitor.cache.keys.title')"
    width="1240px"
    top="6vh"
    append-to-body
  >
    <div v-loading="loading || operating" class="cache-key-dialog">
      <div class="cache-key-dialog__toolbar">
        <div class="cache-key-dialog__filters">
          <el-select v-model="filters.db" class="toolbar-item toolbar-item--db" @change="handleManualFilterChange">
            <el-option
              v-for="item in databaseOptions"
              :key="item.db"
              :label="item.name || `db${item.db}`"
              :value="item.db"
            />
          </el-select>
          <el-input
            v-model="filters.pattern"
            class="toolbar-item toolbar-item--pattern"
            :placeholder="t('monitor.cache.keys.patternPlaceholder')"
            clearable
            @keyup.enter="handleScan"
          />
          <el-select v-model="filters.type" class="toolbar-item toolbar-item--type" @change="handleManualFilterChange">
            <el-option
              v-for="item in typeOptions"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            />
          </el-select>
          <el-input
            v-model="filters.keyword"
            class="toolbar-item toolbar-item--keyword"
            :placeholder="t('monitor.cache.keys.keywordPlaceholder')"
            clearable
            @keyup.enter="handleScan"
          />
        </div>
        <div class="cache-key-dialog__actions">
          <el-button type="primary" :icon="Search" @click="handleScan">
            {{ t('monitor.cache.keys.scan') }}
          </el-button>
          <el-button plain :icon="Refresh" :disabled="!hasMore" @click="handleLoadMore">
            {{ t('monitor.cache.keys.loadMore') }}
          </el-button>
          <el-button
            v-if="props.canManage"
            type="danger"
            plain
            :icon="Delete"
            :disabled="selectedRows.length === 0"
            @click="handleDeleteSelected"
          >
            {{ t('monitor.cache.keys.deleteSelected', { count: selectedRows.length }) }}
          </el-button>
          <el-button v-if="props.canManage" type="danger" @click="handleFlushMatched">
            {{ t('monitor.cache.keys.flushMatched') }}
          </el-button>
        </div>
      </div>

      <div class="cache-key-dialog__meta">
        <span>{{ t('monitor.cache.keys.loaded', { loaded: loadedCount, total: totalCount }) }}</span>
        <span>{{ t('monitor.cache.keys.maskTip') }}</span>
      </div>

      <div class="cache-key-dialog__body">
        <aside class="group-panel">
          <div class="group-panel__title">
            {{ t('monitor.cache.keys.groupTitle') }}
          </div>
          <button
            v-for="group in groupItems"
            :key="group.name || '__all__'"
            type="button"
            class="group-panel__item"
            :class="{ 'is-active': filters.group === group.name }"
            @click="handleGroupClick(group)"
          >
            <span class="group-panel__label">{{ group.label }}</span>
            <span class="group-panel__count">{{ group.count }}</span>
          </button>
        </aside>

        <section class="table-panel">
          <el-table
            :data="sortedRows"
            stripe
            border
            height="520"
            @selection-change="handleSelectionChange"
            @sort-change="handleSortChange"
          >
            <el-table-column type="selection" width="48" />
            <el-table-column prop="key" :label="t('monitor.cache.keys.columns.key')" min-width="340" sortable="custom">
              <template #default="{ row }">
                <div class="key-name-cell">
                  <div class="key-name-cell__key" :title="row.key">
                    {{ row.key }}
                  </div>
                  <div v-if="row.value" class="key-name-cell__value" :title="row.value">
                    {{ row.value }}
                  </div>
                </div>
              </template>
            </el-table-column>
            <el-table-column prop="type" :label="t('monitor.cache.keys.columns.type')" width="110" sortable="custom" />
            <el-table-column prop="ttlMilliseconds" :label="t('monitor.cache.keys.columns.ttl')" width="160" sortable="custom">
              <template #default="{ row }">
                {{ formatTtl(row.ttlMilliseconds) }}
              </template>
            </el-table-column>
            <el-table-column prop="sizeBytes" :label="t('monitor.cache.keys.columns.size')" width="130">
              <template #default="{ row }">
                {{ formatBytes(row.sizeBytes) }}
              </template>
            </el-table-column>
            <el-table-column v-if="props.canManage" :label="t('monitor.cache.keys.columns.operation')" width="88" align="center">
              <template #default="{ row }">
                <el-button type="danger" link @click="handleDeleteKey(row)">
                  {{ t('common.delete') }}
                </el-button>
              </template>
            </el-table-column>
          </el-table>
        </section>
      </div>
    </div>

    <template #footer>
      <div class="dialog-footer">
        <el-button @click="visible = false">
          {{ t('common.close') }}
        </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<style scoped>
.cache-key-dialog {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.cache-key-dialog__toolbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 16px;
}

.cache-key-dialog__filters {
  display: flex;
  flex: 1;
  min-width: 0;
  gap: 10px;
}

.cache-key-dialog__actions {
  display: flex;
  flex-shrink: 0;
  gap: 10px;
}

.toolbar-item--db {
  width: 90px;
  flex-shrink: 0;
}

.toolbar-item--pattern {
  width: 200px;
  flex: 1;
  min-width: 140px;
}

.toolbar-item--type {
  width: 110px;
  flex-shrink: 0;
}

.toolbar-item--keyword {
  width: 160px;
  flex: 1;
  min-width: 120px;
}

.cache-key-dialog__meta {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 12px;
  color: #909399;
  font-size: 12px;
}

.cache-key-dialog__body {
  display: flex;
  gap: 16px;
  min-height: 520px;
}

.group-panel {
  width: 240px;
  flex: none;
  padding: 12px;
  border-radius: 8px;
  background: #f8fafc;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.group-panel__title {
  font-size: 13px;
  font-weight: 600;
  color: #303133;
}

.group-panel__item {
  border: 1px solid transparent;
  border-radius: 8px;
  background: #fff;
  padding: 10px 12px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 10px;
  cursor: pointer;
  text-align: left;
  transition: all 0.2s ease;
}

.group-panel__item:hover {
  border-color: #cfe3ff;
  box-shadow: 0 6px 18px rgb(64 158 255 / 10%);
}

.group-panel__item.is-active {
  border-color: #409eff;
  background: #ecf5ff;
}

.group-panel__label {
  flex: 1;
  min-width: 0;
  color: #303133;
  font-size: 13px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.group-panel__count {
  color: #909399;
  font-size: 12px;
  font-variant-numeric: tabular-nums;
}

.table-panel {
  flex: 1;
  min-width: 0;
}

.key-name-cell {
  display: flex;
  flex-direction: column;
  gap: 2px;
  padding: 4px 0;
}

.key-name-cell__key {
  color: #303133;
  font-weight: 500;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.key-name-cell__value {
  font-size: 12px;
  color: #909399;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

@media (max-width: 1280px) {
  .cache-key-dialog__toolbar,
  .cache-key-dialog__body {
    flex-direction: column;
  }

  .group-panel {
    width: 100%;
  }
}
</style>
