<script setup lang="ts">
import type { BasicInfo } from './codegen/components/BasicStep.vue'
import type { EditableField } from './codegen/components/FieldStep.vue'
import type { PreviewFile } from './codegen/components/PreviewPanel.vue'
import type { CodeGenConfigDto } from '@/api/generated/system'
import { Document, Edit, List, MagicStick } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { computed, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { CodeGenApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import service from '@/request/http'
import BasicStep from './codegen/components/BasicStep.vue'
import FieldStep from './codegen/components/FieldStep.vue'
import PreviewPanel from './codegen/components/PreviewPanel.vue'

/** 生成客户端把响应体标注为 void，运行时 http 拦截器返回完整 AxiosResponse；此处按实际形状收窄 */
interface ApiResponse<T> { data?: T }

interface CodeGenEntity {
  name: string
  description?: string | null
  fullName?: string | null
}

/** 实体配置记录（后端 CodeGenConfig 持久化） */
interface EntityConfig {
  entityName: string
  chineseName: string
  moduleName: string
  featureName: string
  generateService: boolean
  generateController: boolean
  generateVueApi: boolean
  generateVuePages: boolean
  uniqueFields: string[]
  updatedAt: string
  generateCount: number
  lastGeneratedAt: string | null
  fieldOverrides: Record<string, Partial<EditableField>>
}

/** 列表行 = 配置记录 + 实体信息 */
interface ConfigRow extends EntityConfig {
  description?: string | null
  fullName?: string | null
}

defineOptions({ name: 'DevToolCodegen' })

/** 下载文件名 / 路径精简用正则（提为模块级，避免每次调用重复编译） */
const FILENAME_STAR_RE = /filename\*=UTF-8''([^;]+)/i
const FILENAME_PLAIN_RE = /filename="?([^";]+)"?/i
const BACKSLASH_RE = /\\/g
const SERVER_SRC_RE = /^server\/src\//
const CLIENT_SRC_RE = /^clients\/admin\/src\//
const DATABASE_SCRIPTS_RE = /^database\/scripts\//
const BLANK_SPLIT_RE = /[ \t]/

const { t } = useI18n()
const codeGenApi = createApi(CodeGenApi)

const entities = ref<CodeGenEntity[]>([])
const entitiesLoading = ref(false)
const keyword = ref('')
const moduleFilter = ref('')
/** 已提交的搜索条件（点「搜索」才生效；与输入框解耦，避免输入即过滤） */
const appliedKeyword = ref('')
const appliedModule = ref('')

/** 已保存的实体生成配置（后端 CodeGenConfig 全量，作为列表数据源与抽屉回填来源） */
const configs = ref<EntityConfig[]>([])
const configsLoading = ref(false)

// ---- 抽屉状态 ----
const drawerVisible = ref(false)
const drawerEntityName = ref('')
/** 新建模式（未选实体，Step1 显示实体选择）；false=已配置实体进来，实体锁定 */
const drawerNew = ref(false)
const drawerStep = ref(0)
const drawing = ref(false)

const basic = reactive<BasicInfo>({
  entityName: '',
  moduleName: '',
  featureName: '',
  chineseName: '',
  generateService: true,
  generateController: true,
  generateVueApi: true,
  generateVuePages: true,
})

const fields = ref<EditableField[]>([])
const fieldLoading = ref(false)
const uniqueFields = ref<string[]>([])
const fieldOverrides = ref<Record<string, Partial<EditableField>>>({})

const previewFiles = ref<PreviewFile[]>([])
const previewLoading = ref(false)
const generating = ref(false)

onMounted(() => {
  loadEntities()
  loadConfigs()
})

// ---------------------------------------------------------------- 实体
async function loadEntities() {
  entitiesLoading.value = true
  try {
    const res = await codeGenApi.apiAdminSystemCodeGenEntitiesGet()
    const payload = res as unknown as ApiResponse<CodeGenEntity[]>
    entities.value = payload.data || (res as unknown as CodeGenEntity[])
  }
  catch {
    ElMessage.error(t('system.devTool.codegen.loadEntitiesFailed'))
  }
  finally {
    entitiesLoading.value = false
  }
}

function guessModule(fullName?: string | null): string {
  if (!fullName) 
return ''
  const parts = fullName.split('.')
  return parts.length >= 4 ? parts[parts.length - 2] : ''
}

function guessFeature(name: string): string {
  return name.startsWith('Sys') ? name.substring(3) : name
}

// ---------------------------------------------------------------- 配置持久化（后端接口）
/** 响应体收窄：后端实际返回完整 AxiosResponse，此处按业务形状取值 */
function pickData<T>(res: unknown, fallback?: T): T | undefined {
  return (res as ApiResponse<T>)?.data ?? fallback
}

/** 从后端列表装载配置（每次进入页面加载一次，列表即配置记录） */
async function loadConfigs() {
  configsLoading.value = true
  try {
    const res = await codeGenApi.apiAdminSystemCodeGenConfigsGet()
    const list = pickData<EntityConfig[]>(res) ?? []
    configs.value = list
  }
  catch {
    ElMessage.error(t('system.devTool.codegen.loadConfigsFailed'))
    configs.value = []
  }
  finally {
    configsLoading.value = false
  }
}

/** 提交当前抽屉配置（PUT upsert） */
async function saveConfig(entityName: string, patch?: Partial<EntityConfig>) {
  const dto: CodeGenConfigDto = {
    entityName,
    moduleName: basic.moduleName,
    featureName: basic.featureName,
    chineseName: basic.chineseName,
    generateService: basic.generateService,
    generateController: basic.generateController,
    generateVueApi: basic.generateVueApi,
    generateVuePages: basic.generateVuePages,
    uniqueFields: [...uniqueFields.value],
    fieldOverrides: { ...fieldOverrides.value },
  }
  const res = await codeGenApi.apiAdminSystemCodeGenConfigPut(dto)
  const saved = pickData<EntityConfig>(res)
  if (saved)
    Object.assign(saved, patch)
  await loadConfigs()
  return saved
}

/** 按实体名取配置：内存已拉取列表优先，miss 时回源 GET config/{entityName}（404 视为无配置） */
async function loadEntityConfig(entityName: string): Promise<EntityConfig | null> {
  const hit = configs.value.find(c => c.entityName === entityName)
  if (hit)
    return hit
  try {
    const res = await codeGenApi.apiAdminSystemCodeGenConfigEntityNameGet(entityName)
    return pickData<EntityConfig>(res) ?? null
  }
  catch {
    return null // NotFound 等视为无配置，按默认新建
  }
}

/** 删除配置（成功后刷新列表） */
async function removeConfig(entityName: string) {
  await codeGenApi.apiAdminSystemCodeGenConfigEntityNameDelete(entityName)
  configs.value = configs.value.filter(c => c.entityName !== entityName)
}

/** 已配置模块名下拉选项（去重，用于列表筛选） */
const moduleOptions = computed<string[]>(() => {
  const list = configs.value
  return list
    .map(c => c.moduleName)
    .filter((m, i, arr) => m && arr.indexOf(m) === i)
})

/** 列表排序状态：默认按配置时间倒序；列头 sortable="custom" 触发后按 prop/order 排序 */
const sortState = ref<{ prop: string, order: 'ascending' | 'descending' | null }>({
  prop: 'updatedAt',
  order: 'descending',
})

function onSortChange(payload: { prop: string, order: 'ascending' | 'descending' | null }) {
  sortState.value = { prop: payload.prop, order: payload.order }
}

function compareVal(a: unknown, b: unknown): number {
  if (a == null && b == null)
    return 0
  if (a == null)
    return 1 // null 视为最小，统一排末尾
  if (b == null)
    return -1
  if (typeof a === 'number' && typeof b === 'number')
    return a - b
  return String(a).localeCompare(String(b), 'zh-CN')
}

/** 列表 = 已配置记录（初始为空，添加实体后才产生记录） */
const rows = computed<ConfigRow[]>(() => {
  const list = configs.value
  const kw = appliedKeyword.value
  const mod = appliedModule.value
  const rowList = list
    .map((cfg) => {
      const entity = entities.value.find(e => e.name === cfg.entityName)
      return {
        ...cfg,
        description: entity?.description ?? null,
        fullName: entity?.fullName ?? null,
      }
    })
    .filter((row) => {
      if (!kw)
        return true
      return row.entityName.toLowerCase().includes(kw)
        || (row.chineseName ?? '').toLowerCase().includes(kw)
        || (row.fullName ?? '').toLowerCase().includes(kw)
    })
    .filter(row => !mod || (row.moduleName || '').toLowerCase() === mod.toLowerCase())

  const { prop, order } = sortState.value
  if (order && prop) {
    const dir = order === 'ascending' ? 1 : -1
    return [...rowList].sort((a, b) => dir * compareVal(a[prop as keyof ConfigRow], b[prop as keyof ConfigRow]))
  }
  return [...rowList].sort((a, b) => (b.updatedAt || '').localeCompare(a.updatedAt || ''))
})

/** 应用搜索条件（提交后生效，与输入值解耦） */
function handleSearch() {
  appliedKeyword.value = keyword.value.trim().toLowerCase()
  appliedModule.value = moduleFilter.value
}

/** 重置搜索：清空输入与已应用条件 */
function handleReset() {
  keyword.value = ''
  moduleFilter.value = ''
  appliedKeyword.value = ''
  appliedModule.value = ''
}

/** 代码包下载：行级 loading（存实体名，仅当前行转圈） */
const downloading = ref('')

/**
 * 下载已配置实体的生成代码（zip，不落盘）
 * 后端返回 application/zip 流 + Content-Disposition 文件名，前端以 blob 触发浏览器下载。
 */
async function downloadCode(row: ConfigRow) {
  const dto: CodeGenConfigDto = {
    entityName: row.entityName,
    moduleName: row.moduleName,
    featureName: row.featureName,
    chineseName: row.chineseName,
    generateService: row.generateService,
    generateController: row.generateController,
    generateVueApi: row.generateVueApi,
    generateVuePages: row.generateVuePages,
    uniqueFields: row.uniqueFields,
    fieldOverrides: row.fieldOverrides as any,
  }
  downloading.value = row.entityName
  try {
    // 响应拦截器对 responseType=blob 返回完整 AxiosResponse（与 utils/file.ts exportFile 同一约定）
    const res: any = await service.post('/api/admin/system/code-gen/download', dto, { responseType: 'blob', returnRaw: true } as never)
    const blob = res?.data as Blob
    if (!blob?.size)
      throw new Error('empty blob')

    // 文件名优先取后端 Content-Disposition（RFC 5987 filename*，兼容中文）
    let name = ''
    const cd = String(res?.headers?.['content-disposition'] ?? '')
    const star = cd.match(FILENAME_STAR_RE)
    if (star?.[1]) {
      try {
        name = decodeURIComponent(star[1])
      }
      catch {
        name = ''
      }
    }
    if (!name) {
      const plain = cd.match(FILENAME_PLAIN_RE)
      name = plain?.[1] ?? ''
    }
    if (!name)
      name = `${row.featureName || row.entityName}-${row.entityName}-gencode.zip`

    const blobUrl = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = blobUrl
    link.download = name
    link.style.display = 'none'
    document.body.appendChild(link)
    link.click()
    setTimeout(() => {
      document.body.removeChild(link)
      window.URL.revokeObjectURL(blobUrl)
    }, 100)
    ElMessage.success(t('system.devTool.codegen.downloadSuccess'))
  }
  catch {
    ElMessage.error(t('system.devTool.codegen.downloadFailed'))
  }
  finally {
    downloading.value = ''
  }
}

/** 预览文件路径 → 精简展示路径（去掉仓库根前缀，权限文件取第一 token） */
function shortPath(p: string): string {
  return p
    .replace(BACKSLASH_RE, '/')
    .replace(SERVER_SRC_RE, '')
    .replace(CLIENT_SRC_RE, '')
    .replace(DATABASE_SCRIPTS_RE, '')
    .split(BLANK_SPLIT_RE)[0]
}

// ---------------------------------------------------------------- 打开抽屉（新建 or 已配置）
function openNew() {
  drawerNew.value = true
  drawerEntityName.value = ''
  drawerStep.value = 0
  basic.entityName = ''
  basic.moduleName = ''
  basic.featureName = ''
  basic.chineseName = ''
  basic.generateService = true
  basic.generateController = true
  basic.generateVueApi = true
  basic.generateVuePages = true
  uniqueFields.value = []
  fieldOverrides.value = {}
  fields.value = []
  previewFiles.value = []
  drawerVisible.value = true
}

/** 抽屉 Step1 选择实体后：推导基础信息 + 预取字段/预览 */
function onSelectEntity(name: string) {
  if (!name)
    return
  const entity = entities.value.find(e => e.name === name)
  if (!entity)
    return
  basic.entityName = name
  basic.chineseName = entity.description ?? name
  basic.moduleName = guessModule(entity.fullName)
  basic.featureName = guessFeature(name)
  uniqueFields.value = []
  fieldOverrides.value = {}
  loadFieldMeta(true)
  loadPreview(true)
}

// ---------------------------------------------------------------- 抽屉（打开已配置实体）
async function openDrawer(entityName: string) {
  drawerNew.value = false
  drawerEntityName.value = entityName
  drawerStep.value = 0
  drawerVisible.value = true

  const entity = entities.value.find(e => e.name === entityName)
  const saved = await loadEntityConfig(entityName)
  basic.entityName = entityName
  basic.chineseName = saved?.chineseName ?? entity?.description ?? entityName
  basic.moduleName = saved?.moduleName ?? guessModule(entity?.fullName)
  basic.featureName = saved?.featureName ?? guessFeature(entityName)
  basic.generateService = saved?.generateService ?? true
  basic.generateController = saved?.generateController ?? true
  basic.generateVueApi = saved?.generateVueApi ?? true
  basic.generateVuePages = saved?.generateVuePages ?? true
  uniqueFields.value = saved?.uniqueFields ?? []
  fieldOverrides.value = saved?.fieldOverrides ?? {}

  loadFieldMeta(true)
  loadPreview(true)
}

// ---------------------------------------------------------------- 字段
function applyBasicConfig() {
  return {
    entityName: basic.entityName,
    moduleName: basic.moduleName,
    featureName: basic.featureName,
    chineseName: basic.chineseName,
    generateService: basic.generateService,
    generateController: basic.generateController,
    generateVueApi: basic.generateVueApi,
    generateVuePages: basic.generateVuePages,
    uniqueFields: uniqueFields.value,
  } satisfies CodeGenConfigDto
}

async function loadFieldMeta(silent = false) {
  fields.value = []
  fieldLoading.value = true
  if (!silent) 
drawing.value = true
  try {
    const res: any = await service.post('/api/admin/system/code-gen/table-meta', applyBasicConfig(), { returnRaw: true } as never)
    const meta = res?.data
    if (meta && Array.isArray(meta.fields)) {
      fields.value = (meta.fields as any[]).map((f: any) => toEditableField(f))
      const ovs = fieldOverrides.value
      fields.value.forEach((fd) => {
        const ov = ovs[fd.name]
        if (ov) 
Object.assign(fd, ov)
      })
    }
  }
  catch {
    ElMessage.error(t('system.devTool.codegen.loadFieldsFailed'))
  }
  finally {
    fieldLoading.value = false
    drawing.value = false
  }
}

function toEditableField(f: any): EditableField {
  const isLocked = !!f.isPrimaryKey || !!f.isAuditField
  return {
    name: f.name,
    camelName: f.camelName,
    clrType: f.clrType,
    tsType: f.tsType,
    comment: f.comment || f.name,
    isPrimaryKey: !!f.isPrimaryKey,
    isAuditField: !!f.isAuditField,
    isRequired: !!f.isRequired,
    maxLength: f.maxLength,
    controlType: f.controlType || 'input',
    isUnique: uniqueFields.value.includes(f.name),
    inInsert: !isLocked,
    inEdit: !isLocked,
    inList: !isLocked,
    inQuery: false,
    dictType: '',
  }
}

function onUniqueChange(row: EditableField, checked: boolean) {
  const idx = uniqueFields.value.indexOf(row.name)
  if (checked && idx < 0) 
uniqueFields.value.push(row.name)
  else if (!checked && idx >= 0) 
uniqueFields.value.splice(idx, 1)
  captureOverrides()
}

function captureOverrides() {
  const ovs: Record<string, Partial<EditableField>> = {}
  fields.value.forEach((fd) => {
    ovs[fd.name] = {
      comment: fd.comment,
      controlType: fd.controlType,
      dictType: fd.dictType,
      isRequired: fd.isRequired,
      inInsert: fd.inInsert,
      inEdit: fd.inEdit,
      inList: fd.inList,
      inQuery: fd.inQuery,
      isUnique: fd.isUnique,
    }
  })
  fieldOverrides.value = ovs
}

function resetFieldDefaults() {
  ElMessageBox.confirm(
    t('system.devTool.codegen.resetMsg'),
    t('system.devTool.codegen.resetTitle'),
    { type: 'warning', confirmButtonText: t('system.devTool.codegen.resetConfirm'), cancelButtonText: t('system.devTool.codegen.cancel') },
  ).then(() => {
    fieldOverrides.value = {}
    uniqueFields.value = []
    loadFieldMeta()
  }).catch(() => {})
}

// ---------------------------------------------------------------- 预览 & 生成
async function loadPreview(silent = false) {
  previewFiles.value = []
  previewLoading.value = true
  if (!silent) 
drawing.value = true
  try {
    const res = await codeGenApi.apiAdminSystemCodeGenPreviewPost(applyBasicConfig())
    const payload = res as unknown as ApiResponse<PreviewFile[]>
    previewFiles.value = payload.data || (res as unknown as PreviewFile[])
  }
  catch {
    ElMessage.error(t('system.devTool.codegen.previewFailed'))
  }
  finally {
    previewLoading.value = false
    drawing.value = false
  }
}

async function generateNow(entityName: string) {
  drawerEntityName.value = entityName
  const saved = await loadEntityConfig(entityName)
  basic.entityName = entityName
  basic.chineseName = saved?.chineseName ?? basic.chineseName
  basic.moduleName = saved?.moduleName ?? basic.moduleName
  basic.featureName = saved?.featureName ?? basic.featureName
  basic.generateService = saved?.generateService ?? true
  basic.generateController = saved?.generateController ?? true
  basic.generateVueApi = saved?.generateVueApi ?? true
  basic.generateVuePages = saved?.generateVuePages ?? true
  uniqueFields.value = saved?.uniqueFields ?? []
  fieldOverrides.value = saved?.fieldOverrides ?? {}

  drawEntityRow(entityName).then(() => {
    drawerStep.value = 1
    drawerVisible.value = true
  })
}

/** 生成前置准备：确认存在配置并预取字段（无配置则新建默认） */
async function drawEntityRow(entityName: string) {
  if (!(await loadEntityConfig(entityName))) {
    await saveConfig(entityName)
  }
  await loadFieldMeta(true)
  await loadPreview(true)
}

async function handleGenerate() {
  captureOverrides()
  const dto = applyBasicConfig()
  dto.uniqueFields = [...uniqueFields.value]
  try {
    await ElMessageBox.confirm(t('system.devTool.codegen.generateConfirm'), t('system.devTool.codegen.generateTitle'), {
      type: 'warning',
      confirmButtonText: t('system.devTool.codegen.generateConfirmOk'),
      cancelButtonText: t('system.devTool.codegen.cancel'),
    })
    generating.value = true
    let count = previewFiles.value.length
    if (count === 0) {
      const res = await codeGenApi.apiAdminSystemCodeGenPreviewPost(dto)
      const payload = res as unknown as ApiResponse<PreviewFile[]>
      count = (payload.data || (res as unknown as PreviewFile[])).length
    }
    await codeGenApi.apiAdminSystemCodeGenGeneratePost(dto)
    ElMessage.success(t('system.devTool.codegen.generateSuccess'))
    // 生成成功后把当前配置落库（计数与最近生成时间由后端 Generate 接口回调维护）
    await saveConfig(basic.entityName)
  }
  catch (err) {
    if (err !== 'cancel') {
      ElMessage.error(t('system.devTool.codegen.generateFailed'))
    }
  }
  finally {
    generating.value = false
  }
}

async function saveAndClose() {
  captureOverrides()
  await saveConfig(basic.entityName)
  drawerVisible.value = false
  ElMessage.success(t('system.devTool.codegen.saveSuccess'))
}

function confirmRemove(row: ConfigRow) {
  ElMessageBox.confirm(
    t('system.devTool.codegen.removeConfigMsg', { name: row.entityName }),
    t('system.devTool.codegen.removeConfigTitle'),
    { type: 'warning', confirmButtonText: t('system.devTool.codegen.resetConfirm'), cancelButtonText: t('system.devTool.codegen.cancel') },
  ).then(async () => {
    await removeConfig(row.entityName)
    ElMessage.success(t('system.devTool.codegen.removeConfigSuccess'))
  }).catch(() => {})
}

const fieldSummary = computed(() => {
  const biz = fields.value.filter(f => !f.isAuditField)
  return {
    total: biz.length,
    inList: biz.filter(f => f.inList).length,
    inForm: biz.filter(f => f.inInsert || f.inEdit).length,
    unique: uniqueFields.value.length,
  }
})
</script>

<template>
  <PageContainer>
    <!-- 搜索区域（对齐角色/登录日志搜索卡） -->
    <el-card shadow="never" class="search-card">
      <div class="search-inline">
        <el-input
          v-model="keyword"
          :placeholder="t('system.devTool.codegen.searchPlaceholder')"
          clearable
          class="search-input"
        />
        <el-select
          v-model="moduleFilter"
          clearable
          :placeholder="t('system.devTool.codegen.confirmModule')"
          class="search-module"
        >
          <el-option v-for="m in moduleOptions" :key="m" :label="m" :value="m" />
        </el-select>
        <el-button type="primary" icon="Search" class="search-btn" @click="handleSearch">
          {{ $t('common.search') }}
        </el-button>
        <el-button class="search-btn" @click="handleReset">
          {{ $t('common.reset') }}
        </el-button>
      </div>
    </el-card>

    <!-- 表格区域（对齐角色/登录日志表格卡） -->
    <el-card shadow="never" class="table-card">
      <div class="table-toolbar">
        <div class="toolbar-right">
          <el-button type="primary" icon="MagicStick" @click="openNew">
            {{ t('system.devTool.codegen.generateTitleBtn') }}
          </el-button>
          <el-button icon="Refresh" @click="loadEntities">
            {{ t('system.devTool.codegen.refresh') }}
          </el-button>
        </div>
      </div>

      <el-table
        v-loading="configsLoading"
        :data="rows"
        border
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        empty-text=""
        @sort-change="onSortChange"
      >
        <template #empty>
          <el-empty :description="t('system.devTool.codegen.listEmpty')" :image-size="80" />
        </template>

        <el-table-column prop="entityName" :label="t('system.devTool.codegen.confirmEntity')" min-width="170" show-overflow-tooltip sortable="custom">
          <template #default="{ row }">
            <span class="entity-name">{{ row.entityName }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="chineseName" label="中文名 / 说明" min-width="140" show-overflow-tooltip />
        <el-table-column :label="t('system.devTool.codegen.confirmModule')" width="110">
          <template #default="{ row }">
            <el-tag v-if="row.moduleName" size="small" effect="plain">
              {{ row.moduleName }}
            </el-tag>
            <span v-else class="muted">—</span>
          </template>
        </el-table-column>
        <el-table-column :label="t('system.devTool.codegen.confirmContent')" min-width="220">
          <template #default="{ row }">
            <div class="content-tags">
              <el-tag
                v-for="c in [
                  { key: 'generateService', label: 'Service' },
                  { key: 'generateController', label: 'Controller' },
                  { key: 'generateVueApi', label: 'Vue Api' },
                  { key: 'generateVuePages', label: 'Vue Pages' },
                ]"
                v-show="row[c.key as keyof ConfigRow]"
                :key="c.key"
                size="small"
                type="success"
                effect="light"
              >
                {{ c.label }}
              </el-tag>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="命名空间" min-width="220" show-overflow-tooltip>
          <template #default="{ row }">
            {{ row.fullName || '—' }}
          </template>
        </el-table-column>
        <el-table-column prop="generateCount" label="生成次数" width="90" align="center" sortable="custom">
          <template #default="{ row }">
            <el-tag v-if="row.generateCount > 0" type="primary" effect="plain" size="small">
              {{ row.generateCount }}
            </el-tag>
            <span v-else class="muted">—</span>
          </template>
        </el-table-column>
        <el-table-column prop="lastGeneratedAt" label="最近生成" width="170" sortable="custom">
          <template #default="{ row }">
            {{ row.lastGeneratedAt || '—' }}
          </template>
        </el-table-column>
        <el-table-column prop="updatedAt" label="配置时间" width="170" sortable="custom" />

        <el-table-column fixed="right" :label="$t('common.operator')" width="190" align="center">
          <template #default="{ row }">
            <el-button size="small" icon="Setting" :title="t('system.devTool.codegen.configureTitle')" @click="openDrawer(row.entityName)" />
            <el-button size="small" :loading="downloading === row.entityName" icon="Download" :title="t('system.devTool.codegen.downloadTitle')" @click="downloadCode(row)" />
            <el-button size="small" icon="MagicStick" :title="t('system.devTool.codegen.generateTitleBtn')" @click="generateNow(row.entityName)" />
            <el-button
              size="small"
              type="danger"
              plain
              icon="Delete"
              :title="$t('common.delete')"
              @click="confirmRemove(row)"
            />
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- 配置抽屉 -->
    <el-drawer
      v-model="drawerVisible"
      :title="`${t('system.devTool.codegen.generateSummary')} · ${drawerEntityName || ''}`"
      size="82%"
      destroy-on-close
      class="codegen-drawer"
    >
      <el-steps class="codegen-steps" :active="drawerStep" finish-status="success" simple>
        <el-step :title="t('system.devTool.codegen.stepsEntity')" :icon="Edit" />
        <el-step :title="t('system.devTool.codegen.stepsField')" :icon="List" />
        <el-step :title="t('system.devTool.codegen.stepsGenerate')" :icon="MagicStick" />
      </el-steps>

      <div class="drawer-body">
        <!-- Step1/2 表单内容交给 el-scrollbar 接管滚动，滚动条样式与系统统一 -->
        <el-scrollbar v-if="drawerStep < 2" class="drawer-scroll">
          <div class="step-pane">
            <!-- Step0：左表单 + 右文件位置（已配置实体时展示产物落点，消化右侧空白） -->
            <div v-show="drawerStep === 0" class="step-grid">
              <BasicStep
                :model="basic"
                :entities="entities"
                :entity-locked="!drawerNew"
                :entity-description="entities.find(e => e.name === basic.entityName)?.description"
                @update:model="(v: BasicInfo) => Object.assign(basic, v)"
                @select-entity="onSelectEntity"
              />
              <div v-if="!drawerNew && previewFiles.length" class="step-side">
                <div class="side-card">
                  <div class="side-title">
                    <el-icon class="side-icon">
                      <Document />
                    </el-icon>
                    {{ t('system.devTool.codegen.outputLocation') }}
                  </div>
                  <div class="side-tip">
                    {{ t('system.devTool.codegen.outputTip') }}
                  </div>
                  <ul class="file-list">
                    <li v-for="(f, i) in previewFiles" :key="i">
                      <el-icon>
                        <Document />
                      </el-icon>
                      <span class="file-path">{{ shortPath(f.filePath) }}</span>
                    </li>
                  </ul>
                </div>
              </div>
            </div>
            <FieldStep
              v-show="drawerStep === 1"
              :fields="fields"
              :loading="fieldLoading"
              @unique-change="onUniqueChange"
              @reset="resetFieldDefaults"
            />
          </div>
        </el-scrollbar>

        <!-- Step3 代码预览：直接撑满抽屉剩余高度（面板内部自带滚动） -->
        <div v-else class="step-pane fill-pane">
          <PreviewPanel
            :files="previewFiles"
            :loading="previewLoading"
            :summary="fieldSummary"
            @preview="loadPreview(false)"
          />
        </div>
      </div>

      <template #footer>
        <div class="drawer-footer">
          <el-button @click="drawerVisible = false">
            {{ t('system.devTool.codegen.cancel') }}
          </el-button>
          <el-button v-if="drawerStep > 0" @click="drawerStep -= 1">
            {{ t('system.devTool.codegen.prevStep') }}
          </el-button>
          <el-button type="primary" :loading="drawing" :disabled="!basic.entityName" @click="saveAndClose">
            {{ t('system.devTool.codegen.saveConfig') }}
          </el-button>
          <el-button
            v-if="drawerStep < 2"
            type="primary"
            :disabled="drawerStep === 0 && !basic.entityName || drawerStep === 1 && fields.length === 0"
            @click="drawerStep += 1"
          >
            {{ t('system.devTool.codegen.nextStep') }}
          </el-button>
          <el-button
            v-else
            v-permission="'system:devtool:codegen:execute'"
            type="success"
            :loading="generating"
            @click="handleGenerate"
          >
            {{ t('system.devTool.codegen.executeGenerate') }}
          </el-button>
        </div>
      </template>
    </el-drawer>
  </PageContainer>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.search-card {
  margin-bottom: var(--app-margin);
}
.search-inline {
  display: flex;
  align-items: center;
  gap: 8px;
  flex-wrap: wrap;
}
.search-input {
  width: 280px;
}
.search-module {
  width: 180px;
}
.content-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 4px;
}
.table-card {
  border: none;
}
.table-toolbar {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  margin-bottom: 12px;
}
.toolbar-right {
  display: flex;
  gap: 8px;
}
.entity-name {
  font-weight: 600;
}
.muted {
  color: var(--el-text-color-placeholder);
}

/* 简洁步骤条（el-steps simple 风格，居中限宽 + 标题不换行） */
.codegen-steps {
  width: 100%;
  margin: 0 auto 16px;
  flex-shrink: 0;

  // simple 模式下每步宽度自适应，不强制等分压缩（避免“选择实体”等短标题换行）
  :deep(.el-step) {
    flex: none;
    min-width: 132px;
  }
  :deep(.el-step__title) {
    white-space: nowrap;
    line-height: 1.4;
  }
  :deep(.el-step__icon) {
    flex-shrink: 0;
  }
}

/* 抽屉内容撑满：步骤条固定，body 交给 el-scrollbar 滚动 */
.drawer-body {
  flex: 1;
  min-height: 0;
  display: flex;
}
.drawer-scroll {
  flex: 1;
  min-height: 0;
}
.step-pane {
  padding: 2px 4px 12px;
}
/* Step0 两栏：左侧表单（BasicStep 自带 720px 上限），右侧消化剩余宽度展示文件位置 */
.step-grid {
  display: grid;
  grid-template-columns: minmax(0, 720px) minmax(0, 1fr);
  gap: 20px;
  align-items: start;
}
.step-side {
  min-width: 0;
}
.side-card {
  padding: 16px;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
  background-color: var(--el-bg-color);
  max-height: calc(100vh - 320px);
  overflow: auto;
}
.side-title {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 14px;
  font-weight: 600;
  color: var(--el-text-color-primary);
  margin-bottom: 6px;
}
.side-icon {
  color: var(--el-color-primary);
  flex-shrink: 0;
}
.side-tip {
  font-size: 12px;
  line-height: 1.5;
  color: var(--el-text-color-secondary);
  margin-bottom: 10px;
}
.file-list {
  list-style: none;
  margin: 0;
  padding: 0;
}
.file-list li {
  display: flex;
  align-items: flex-start;
  gap: 6px;
  padding: 3px 0;
  font-size: 12px;
  line-height: 1.6;
  color: var(--el-text-color-regular);
  border-bottom: 1px dashed var(--el-border-color-lighter);
  word-break: break-all;
}
.file-list li:last-child {
  border-bottom: none;
}
.file-list .el-icon {
  flex-shrink: 0;
  margin-top: 3px;
  color: var(--el-color-primary);
}
.file-path {
  min-width: 0;
}
.fill-pane {
  flex: 1;
  min-height: 0;
  display: flex;
  flex-direction: column;
}
.fill-pane > * {
  flex: 1;
}
.drawer-footer {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 8px;
  padding-top: 8px;
}
</style>

<!-- 非 scoped：el-drawer 的 body 是挂到外层 modal 容器的，scoped 与 :deep 都无法穿透，
     这里用全局选择器（限定 codegen-drawer 前缀，不污染其它抽屉）接管其布局与滚动。 -->
<style lang="scss">
.codegen-drawer .el-drawer__body {
  display: flex;
  flex-direction: column;
  min-height: 0;
  padding: 0 20px 8px;
  overflow: hidden;
}
</style>
