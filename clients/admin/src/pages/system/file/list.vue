<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { FileAssetDto } from '@/api/generated/system'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { SortChange } from '@/composables/useListHelpers'
import { computed, getCurrentInstance, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { FileAssetApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import VideoPlayer from '@/components/media/VideoPlayer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import FileUpload from '@/components/upload/FileUpload.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import { formatFileSize, isImageAsset, isVideoAsset, resolveAssetUrl } from '@/utils/file'
import Detail from './detail.vue'

/**
 * 本页上传规则（与后端 UploadController /IFileService 限制保持一致）：
 * 允许常见图片/文档/压缩包/音视频格式，单文件 ≤ 100MB。
 */
const UPLOAD_ACCEPT = 'jpg,jpeg,png,gif,bmp,webp,pdf,doc,docx,xls,xlsx,ppt,pptx,zip,rar,7z,txt,mp4,mp3,wav'
const UPLOAD_SIZE_KB = 100 * 1024

/** 文件类型分组 → 扩展名（用于搜索筛选下拉，单选） */
const FILE_TYPE_GROUPS: Array<{ label: string, value: string }> = [
  { label: '图片', value: 'jpg,jpeg,png,gif,bmp,webp' },
  { label: '文档', value: 'pdf,doc,docx,xls,xlsx,ppt,pptx,txt' },
  { label: '压缩包', value: 'zip,rar,7z' },
  { label: '音频', value: 'mp3,wav' },
  { label: '视频', value: 'mp4' },
]

/** 存储方式选项（后端默认 Local，OSS 直传时为 AliyunOss） */
const STORAGE_OPTIONS = [
  { label: '本地', value: 'Local' },
  { label: '阿里云 OSS', value: 'AliyunOss' },
]

/** 补上 element-plus 的全局属性 $message / $confirm 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: typeof import('element-plus')['ElMessageBox']['confirm']
}

/** 表格组件 ref 暴露的最小方法集 */
interface ProTableExposed {
  clearSelection: () => void
}

/** 运行时 $api（loadFile 把相对路径转完整 URL） */
type ProxyWithApi = ComponentPublicInstance & { $api: { loadFile: (path?: string | null) => string } }

const DEFAULT_ORDER_BY = '-Id'

const { t } = useI18n()
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage & ProxyWithApi
const fileAssetApi = createApi(FileAssetApi)
const proTableRef = ref<ProTableExposed>()
const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination(10)
const { fetchApiList } = useListHelpers<FileAssetDto>(proxy.$api)

const datas = reactive<{
  loading: boolean
  searchParam: SearchFormModel
  listData: FileAssetDto[]
  multipleSelection: FileAssetDto[]
  detailVisible: boolean
  currentDetail: FileAssetDto
  playVisible: boolean
  currentPlay: FileAssetDto
  orderBy: string
  uploadVisible: boolean
  // FileUpload 回传的已上传资产（上传即登记，用于刷新列表）
  uploadedItems: Array<{ path: string }>
}>({
  loading: false,
  searchParam: {
    keyword: '',
    createdRange: [],
    storageProvider: '',
    fileType: '',
  } as unknown as SearchFormModel,
  listData: [],
  multipleSelection: [],
  detailVisible: false,
  currentDetail: {},
  playVisible: false,
  currentPlay: {},
  orderBy: DEFAULT_ORDER_BY,
  uploadVisible: false,
  uploadedItems: [],
})

// 搜索栏配置（4 个条件 → SearchForm 自动 grid + 折叠）
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('common.keyword'), placeholder: t('system.file.placeholder.name') },
  {
    prop: 'createdRange',
    label: t('system.file.search.createdRange'),
    type: 'date-picker',
    props: {
      type: 'daterange',
      startPlaceholder: t('system.file.search.start'),
      endPlaceholder: t('system.file.search.end'),
      valueFormat: 'YYYY-MM-DD',
    },
  },
  { prop: 'storageProvider', label: t('system.file.search.storageProvider'), type: 'select', options: STORAGE_OPTIONS, placeholder: t('common.placeholder.select') },
  { prop: 'fileType', label: t('system.file.search.fileType'), type: 'select', options: FILE_TYPE_GROUPS, placeholder: t('common.placeholder.select') },
])

// 构建查询参数（把前端分组扩展名转换/透传给后端）
function buildListParams(): Record<string, unknown> {
  const query: Record<string, unknown> = {
    keyword: datas.searchParam.keyword,
    orderBy: datas.orderBy,
  }
  const range = datas.searchParam.createdRange as unknown as string[]
  if (range && range.length === 2) {
    query.createdFrom = range[0]
    query.createdTo = range[1]
  }
  if (datas.searchParam.storageProvider)
    query.storageProvider = datas.searchParam.storageProvider
  if (datas.searchParam.fileType)
    query.fileExtension = datas.searchParam.fileType
  return query
}

// 初始化数据
async function initData() {
  await fetchApiList({
    apiMethod: (params) => {
      const q = params as { keyword?: string, storageProvider?: string, fileExtension?: string, createdFrom?: string, createdTo?: string, orderBy?: string, pageIndex?: number, pageSize?: number }
      // 参数顺序与生成的 FileAssetApi 签名严格对齐（storageProvider → sha256 → createdFrom → createdTo → fileExtension → sizeFrom → sizeTo → keyword → status → orderBy → fields → format → pageIndex → pageSize）
      return fileAssetApi.apiAdminSystemFileAssetsGet(
        q.storageProvider || undefined,
        undefined,
        q.createdFrom,
        q.createdTo,
        q.fileExtension,
        undefined,
        undefined,
        q.keyword,
        undefined,
        q.orderBy,
        undefined,
        undefined,
        q.pageIndex,
        q.pageSize,
      )
    },
    params: buildListParams(),
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders((headers && headers['x-pagination']) as string | undefined)
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 搜索（回到第一页）
function onSearch() {
  p.pageIndex = 1
  initData()
}

// 重置搜索
function resetSearch() {
  datas.searchParam = {
    keyword: '',
    createdRange: [],
    storageProvider: '',
    fileType: '',
  } as unknown as SearchFormModel
  p.pageIndex = 1
  initData()
}

function onSortChange({ prop, order }: SortChange) {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: DEFAULT_ORDER_BY,
      mapField: { createdTime: 'CreatedTime' },
    },
  )
  datas.orderBy = orderBy || DEFAULT_ORDER_BY
  p.pageIndex = 1
  initData()
}

function handleSelectionChange(val: FileAssetDto[]) {
  datas.multipleSelection = val
}

/** 存储方式标签配色 */
function storageTagType(provider?: string) {
  return (provider || '').toLowerCase() === 'aliyunoss' ? 'warning' : 'info'
}

/** 复制完整 URL */
function copyLink(row: FileAssetDto) {
  const url = resolveAssetUrl(row)
  if (!url) {
    proxy.$message.warning(t('common.tips'))
    return
  }
  navigator.clipboard.writeText(url).then(
    () => proxy.$message.success(t('common.copied')),
    () => proxy.$message.warning(t('common.copyFailed')),
  )
}

/** 新窗口打开 / 下载 */
function openFile(row: FileAssetDto) {
  const url = resolveAssetUrl(row)
  if (url)
    window.open(url, '_blank')
}

async function deleteByIds(ids: Array<number | undefined>) {
  if (!ids?.length) {
    proxy.$message.warning(t('system.file.deleteEmptyHint'))
    return
  }

  const url = `/api/admin/system/file-assets?ids=${ids.join(',')}`
  confirmDelete({
    url,
    method: 'delete',
    message: t('system.file.deleteConfirm'),
    onSuccess: () => {
      proTableRef.value?.clearSelection?.()
      initData()
    },
  })
}

const deleteItem = (id: number) => deleteByIds([id])
function deleteCheckAll() {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  deleteByIds(ids)
}

function openDetail(row: FileAssetDto) {
  datas.currentDetail = row
  datas.detailVisible = true
}

/** 是否为可播放的视频资产（按 content-type 判定） */
function isVideo(row: FileAssetDto) {
  return isVideoAsset(row)
}

function openPlay(row: FileAssetDto) {
  datas.currentPlay = row
  datas.playVisible = true
}

function closePlay() {
  datas.playVisible = false
}

function openUpload() {
  datas.uploadedItems = []
  datas.uploadVisible = true
}

function closeUpload() {
  // 记录本次成功上传数量，用于关闭时提示（避免静默无反馈）
  const uploadedCount = datas.uploadedItems.length
  datas.uploadVisible = false
  datas.uploadedItems = []
  initData()
  if (uploadedCount > 0) {
    proxy.$message.success(t('system.file.upload.successCount', { count: uploadedCount }))
  }
}

/** FileUpload 每次成功新增资产时回显并刷新列表（组件仅在单文件成功上报含 path 的条目，此处无需再判 pending） */
function handleUploadChange(items: Array<{ path: string }>) {
  datas.uploadedItems = [...items]
  initData()
}

; (async () => {
  await initData()
})()
</script>

<template>
  <PageContainer>
    <!-- 搜索区域（多条件 → SearchForm grid + 折叠） -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        v-model="datas.searchParam"
        :columns="searchColumns"
        @search="onSearch"
        @reset="resetSearch"
      />
    </el-card>

    <!-- 表格区域 -->
    <el-card shadow="never" class="table-card">
      <ProTable
        ref="proTableRef"
        v-model:page="p.pageIndex"
        v-model:page-size="p.pageSize"
        :data="datas.listData"
        :loading="datas.loading"
        :total="p.totalCount"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @refresh="initData"
        @selection-change="handleSelectionChange"
        @sort-change="onSortChange"
      >
        <!-- 工具栏（统一靠右） -->
        <template #toolbar-right>
          <el-button v-permission="'system:file:view'" type="primary" icon="Upload" @click="openUpload">
            {{ $t('system.file.upload.clickToUpload') }}
          </el-button>
          <el-button v-permission="'system:file:delete'" type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column type="index" :label="$t('common.index')" width="70" align="center" :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1" />
        <!-- 文件列：图片显示缩略图，其它显示扩展名图标 -->
        <el-table-column :label="$t('system.file.originalName')" prop="originalName" min-width="220">
          <template #default="scope">
            <div class="file-cell">
              <el-image
                v-if="isImageAsset(scope.row) && scope.row.path"
                :src="resolveAssetUrl(scope.row)"
                fit="cover"
                class="file-thumb"
                :preview-src-list="[resolveAssetUrl(scope.row)]"
                :preview-teleported="true"
              >
                <!-- 加载失败：小图标占位（避免默认破图样式撑高/刺眼） -->
                <template #error>
                  <div class="file-thumb-error">
                    <el-icon :size="16">
                      <WarningFilled />
                    </el-icon>
                  </div>
                </template>
              </el-image>
              <span v-else class="file-ext">{{ (scope.row.fileExtension || '?').slice(0, 4).toUpperCase() }}</span>
              <span class="file-name">{{ scope.row.originalName }}</span>
            </div>
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.file.size')" width="110" prop="size">
          <template #default="scope">
            {{ formatFileSize(scope.row.size) }}
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.file.storageProvider')" prop="storageProvider" width="130">
          <template #default="scope">
            <el-tag :type="storageTagType(scope.row.storageProvider)" size="small" effect="plain">
              {{ scope.row.storageProvider }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createdTime" :label="$t('system.file.createdTime')" width="160" sortable="custom" />
        <el-table-column fixed="right" :label="$t('common.operator')" width="220" align="center">
          <template #default="scope">
            <el-button size="small" icon="CopyDocument" :title="$t('system.file.actions.copyLink')" @click="copyLink(scope.row)" />
            <el-button size="small" icon="Download" :title="$t('system.file.actions.download')" @click="openFile(scope.row)" />
            <el-button
              v-if="isVideo(scope.row)"
              size="small"
              icon="VideoPlay"
              :title="$t('system.file.dialog.play')"
              @click="openPlay(scope.row)"
            />
            <el-button size="small" icon="View" :title="$t('system.file.dialog.detail')" @click="openDetail(scope.row)" />
            <el-button
              v-permission="'system:file:delete'"
              size="small"
              plain
              type="danger"
              icon="Delete"
              :title="$t('common.delete')"
              @click="deleteItem(scope.row.id)"
            />
          </template>
        </el-table-column>
      </ProTable>
    </el-card>

    <!-- 详情抽屉（右侧）：按类型分派预览，关闭即卸载预览资源 -->
    <el-drawer
      v-model="datas.detailVisible"
      :title="$t('system.file.dialog.detail')"
      direction="rtl"
      size="640px"
      destroy-on-close
    >
      <Detail :data="datas.currentDetail" />
    </el-drawer>

    <!-- 视频播放 Dialog（v-if 挂载时才渲染，关闭即卸载，由 VideoPlayer 内部负责清理播放器） -->
    <el-dialog
      v-model="datas.playVisible"
      :title="$t('system.file.dialog.play')"
      :width="680"
      append-to-body
      @closed="closePlay"
    >
      <VideoPlayer v-if="datas.playVisible" :src="resolveAssetUrl(datas.currentPlay)" />
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="datas.playVisible = false">{{ $t('common.close') }}</el-button>
        </span>
      </template>
    </el-dialog>

    <!-- 上传弹框：复用通用 FileUpload（text 多文件 + 拖拽 + 格式/大小校验 + 进度/重试） -->
    <el-dialog v-model="datas.uploadVisible" :title="$t('system.file.upload.clickToUpload')" width="640" append-to-body @close="closeUpload">
      <div class="upload-tip">
        {{ $t('system.file.upload.tip') }}
      </div>
      <FileUpload
        v-model="datas.uploadedItems"
        list-type="text"
        action="/api/admin/system/uploads"
        :accept="UPLOAD_ACCEPT"
        :size="UPLOAD_SIZE_KB"
        multiple
        drag
        @update:model-value="handleUploadChange"
      />
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="closeUpload">{{ $t('common.close') }}</el-button>
        </span>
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

.upload-tip {
  margin-bottom: 16px;
  font-size: 13px;
  color: var(--el-text-color-regular);
}

/* 文件列：缩略图 / 扩展名图标 + 名称 */
.file-cell {
  display: flex;
  align-items: center;
  gap: 10px;
  min-width: 0;

  .file-thumb {
    width: 40px;
    height: 40px;
    flex-shrink: 0;
    border-radius: 4px;
  }

  /* 缩略图加载失败：灰底 + 小警示图标，与扩展名占位视觉对齐 */
  .file-thumb-error {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 100%;
    height: 100%;
    background: var(--el-fill-color-light);
    color: var(--el-color-warning);
  }

  .file-ext {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 40px;
    height: 40px;
    flex-shrink: 0;
    border-radius: 4px;
    background: var(--el-fill-color-light);
    color: var(--el-text-color-secondary);
    font-size: 11px;
    font-weight: 600;
  }

  .file-name {
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
  }
}
</style>
