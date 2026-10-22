<script setup lang="ts">
import type { UploadFile, UploadInstance, UploadUserFile } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { FileAssetDto } from '@/api/generated/system'
import type { SearchFormColumn } from '@/components/search/SearchForm.vue'
import type { SortChange } from '@/composables/useListHelpers'
import { UploadFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { FileAssetApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import VideoPlayer from '@/components/media/VideoPlayer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import { getBaseApi } from '@/config'
import { DIALOG_WIDTH } from '@/constants/layout'
import { useUserStore } from '@/stores/user'
import { formatFileSize } from '@/utils/file'
import Detail from './detail.vue'

/** 补上 element-plus 的全局属性 $message / $confirm 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: typeof import('element-plus')['ElMessageBox']['confirm']
}

/** 表格组件 ref 暴露的最小方法集 */
interface ProTableExposed {
  clearSelection: () => void
}

const DEFAULT_ORDER_BY = '-Id'

const { t } = useI18n()
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const userStore = useUserStore()
const fileAssetApi = createApi(FileAssetApi)
const proTableRef = ref<ProTableExposed>()
const uploadRef = ref<UploadInstance>()
const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination(10)
const { fetchApiList } = useListHelpers<FileAssetDto>(proxy.$api)

const uploadUrl = `${getBaseApi()}/api/admin/system/uploads`
const uploadHeaders = computed(() => ({
  Authorization: `Bearer ${userStore.token.accessToken}`,
}))

const datas = reactive<{
  loading: boolean
  searchParam: { keyword: string }
  listData: FileAssetDto[]
  multipleSelection: FileAssetDto[]
  detailVisible: boolean
  currentDetail: FileAssetDto
  playVisible: boolean
  currentPlay: FileAssetDto
  orderBy: string
  uploadVisible: boolean
  uploadList: UploadUserFile[]
  uploading: boolean
}>({
  loading: false,
  searchParam: {
    keyword: '',
  },
  listData: [],
  multipleSelection: [],
  detailVisible: false,
  currentDetail: {},
  playVisible: false,
  currentPlay: {},
  orderBy: DEFAULT_ORDER_BY,
  uploadVisible: false,
  uploadList: [],
  uploading: false,
})

// 搜索栏配置（1 个条件 → Inline 单行）
const searchColumns = computed<SearchFormColumn[]>(() => [
  {
    prop: 'keyword',
    label: t('common.keyword'),
    placeholder: t('system.file.placeholder.name'),
  },
])

// 初始化数据
async function initData() {
  const query = {
    keyword: datas.searchParam.keyword,
    orderBy: datas.orderBy,
  }

  await fetchApiList({
    apiMethod: (params) => {
      const q = params as { keyword?: string, orderBy?: string, pageIndex?: number, pageSize?: number }
      return fileAssetApi.apiAdminSystemFileAssetsGet(undefined, undefined, q.keyword, undefined, q.orderBy, undefined, undefined, q.pageIndex, q.pageSize)
    },
    params: query,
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
  datas.searchParam = { keyword: '' }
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

async function deleteByIds(ids: Array<number | undefined>) {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: t('common.tips') })
    return
  }

  const url = `/api/admin/system/file-assets?ids=${ids.join(',')}`
  confirmDelete({
    url,
    method: 'delete',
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
  return (row.contentType || '').toLowerCase().startsWith('video/')
}

function openPlay(row: FileAssetDto) {
  datas.currentPlay = row
  datas.playVisible = true
}

function closePlay() {
  datas.playVisible = false
}

function openUpload() {
  datas.uploadList = []
  datas.uploadVisible = true
}

function closeUpload() {
  datas.uploadVisible = false
  datas.uploadList = []
  initData()
}

function submitUpload() {
  if (datas.uploadList.length === 0) {
    proxy.$message.warning(t('common.tips'))
    return
  }
  datas.uploading = true
  uploadRef.value!.submit()
}

function handleUploadSuccess(response: unknown, uploadFile: UploadFile, uploadFiles: UploadFile[]) {
  // Check if all files are uploaded
  const allUploaded = uploadFiles.every(f => f.status === 'success')
  if (allUploaded) {
    datas.uploading = false
    proxy.$message.success(t('common.success'))
    // closeUpload will refresh list
    closeUpload()
  }
}

function handleUploadError(_err: Error) {
  datas.uploading = false
  proxy.$message.error(t('common.error'))
}

; (async () => {
  await initData()
})()
</script>

<template>
  <PageContainer>
    <!-- 搜索区域（轻量：Inline） -->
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
        row-key="id"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @refresh="initData"
        @selection-change="handleSelectionChange"
        @sort-change="onSortChange"
      >
        <!-- 工具栏（统一靠右） -->
        <template #toolbar-right>
          <el-button type="primary" icon="Upload" @click="openUpload">
            {{ $t('system.file.upload.clickToUpload') }}
          </el-button>
          <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column label="ID" prop="id" width="80" align="center">
          <template #default="scope">
            <span class="grey">{{ scope.row.id }}</span>
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.file.originalName')" prop="originalName" min-width="200" show-overflow-tooltip />
        <el-table-column :label="$t('system.file.extension')" prop="fileExtension" width="100" />
        <el-table-column :label="$t('system.file.size')" width="120" prop="size">
          <template #default="scope">
            {{ formatFileSize(scope.row.size) }}
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.file.storageProvider')" prop="storageProvider" width="120" />
        <el-table-column prop="createdTime" :label="$t('system.file.createdTime')" width="160" sortable="custom" />
        <el-table-column fixed="right" :label="$t('common.operator')" width="180" align="center">
          <template #default="scope">
            <el-button
              v-if="isVideo(scope.row)"
              size="small"
              icon="VideoPlay"
              :title="$t('system.file.dialog.play')"
              @click="openPlay(scope.row)"
            />
            <el-button size="small" icon="View" :title="$t('system.file.dialog.detail')" @click="openDetail(scope.row)" />
            <el-button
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

    <!-- Detail Dialog -->
    <el-dialog v-model="datas.detailVisible" :title="$t('system.file.dialog.detail')" :width="DIALOG_WIDTH.lg" append-to-body>
      <Detail :data="datas.currentDetail" />
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="datas.detailVisible = false">{{ $t('common.close') }}</el-button>
        </span>
      </template>
    </el-dialog>

    <!-- 视频播放 Dialog（v-if 挂载时才渲染，关闭即卸载，由 VideoPlayer 内部负责清理播放器） -->
    <el-dialog
      v-model="datas.playVisible"
      :title="$t('system.file.dialog.play')"
      :width="DIALOG_WIDTH.lg"
      append-to-body
      @closed="closePlay"
    >
      <VideoPlayer v-if="datas.playVisible" :src="datas.currentPlay.path" />
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="datas.playVisible = false">{{ $t('common.close') }}</el-button>
        </span>
      </template>
    </el-dialog>

    <!-- Upload Dialog -->
    <el-dialog v-model="datas.uploadVisible" :title="$t('system.file.upload.clickToUpload')" :width="DIALOG_WIDTH.lg" append-to-body @close="closeUpload">
      <el-upload
        ref="uploadRef"
        v-model:file-list="datas.uploadList"
        class="upload-demo"
        drag
        multiple
        :action="uploadUrl"
        :headers="uploadHeaders"
        :auto-upload="false"
        :on-success="handleUploadSuccess"
        :on-error="handleUploadError"
      >
        <el-icon class="el-icon--upload">
          <UploadFilled />
        </el-icon>
        <div class="el-upload__text">
          {{ $t('system.file.upload.dragTip') }}
        </div>
      </el-upload>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="closeUpload">{{ $t('common.cancel') }}</el-button>
          <el-button type="primary" :loading="datas.uploading" @click="submitUpload">
            {{ $t('system.file.upload.start') }}
          </el-button>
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
</style>
