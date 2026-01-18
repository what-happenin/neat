<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统设置' }, { title: $t('setting.file.title') }]"></location-bar>

    <toolbar-box style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input class="w-240" :placeholder="$t('setting.file.placeholder.name')" v-model="datas.keyword"
              @clear="onSearch" @keyup.enter="onSearch" clearable />
            <el-button type="primary" icon="Search" @click="onSearch">{{ $t('common.search') }}</el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Upload" @click="openUpload">
              {{ $t('setting.file.upload.clickToUpload') }}
            </el-button>
            <el-button type="danger" plain icon="Delete" style="margin-left: 10px;" @click="deleteCheckAll">{{ $t('common.delete') }}</el-button>
          </div>
        </div>
      </template>
    </toolbar-box>

    <div class="content-box">
      <el-card class="table-card">
        <el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" row-key="id" stripe class="table-list"
          @selection-change="handleSelectionChange" @sort-change="onSortChange">
          <el-table-column type="selection" width="45" />
          <el-table-column label="ID" prop="id" width="100">
            <template #default="scope">
              <span class="grey">{{ scope.row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column :label="$t('setting.file.originalName')" prop="originalName" min-width="200" show-overflow-tooltip />
          <el-table-column :label="$t('setting.file.extension')" prop="fileExtension" width="100" />
          <el-table-column :label="$t('setting.file.size')" width="120" prop="size">
            <template #default="scope">
              {{ formatFileSize(scope.row.size) }}
            </template>
          </el-table-column>
          <el-table-column :label="$t('setting.file.storageProvider')" prop="storageProvider" width="120" />
          <el-table-column prop="createdTime" :label="$t('setting.file.createdTime')" width="160" :sortable="'custom'" />
          <el-table-column fixed="right" :label="$t('common.operator')" width="140">
            <template #default="scope">
              <el-button size="small" icon="View" :title="$t('setting.file.dialog.detail')" @click="openDetail(scope.row)" />
              <el-button size="small" plain type="danger" icon="Delete" :title="$t('common.delete')"
                @click="deleteItem(scope.row.id)" />
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
        @update:pageSize="val => handleSizeChange(val)" @update:pageIndex="val => handleCurrentChange(val)" />
    </div>

    <!-- Detail Dialog -->
    <el-dialog v-model="datas.detailVisible" :title="$t('setting.file.dialog.detail')" width="800px" append-to-body>
      <Detail :data="datas.currentDetail" />
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="datas.detailVisible = false">{{ $t('common.close') }}</el-button>
        </span>
      </template>
    </el-dialog>

    <!-- Upload Dialog -->
    <el-dialog v-model="datas.uploadVisible" :title="$t('setting.file.upload.clickToUpload')" width="800px" append-to-body @close="closeUpload">
      <el-upload
        ref="uploadRef"
        class="upload-demo"
        drag
        multiple
        :action="uploadUrl"
        :headers="uploadHeaders"
        :auto-upload="false"
        v-model:file-list="datas.uploadList"
        :on-success="handleUploadSuccess"
        :on-error="handleUploadError"
      >
        <el-icon class="el-icon--upload"><upload-filled /></el-icon>
        <div class="el-upload__text">
          Drop file here or <em>click to upload</em>
        </div>
      </el-upload>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="closeUpload">{{ $t('common.cancel') }}</el-button>
          <el-button type="primary" @click="submitUpload" :loading="datas.uploading">
            {{ $t('setting.file.upload.start') }}
          </el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance, computed } from 'vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import Pager from '@/components/table/Pager.vue'
import Detail from './detail.vue'
import { usePagination, useConfirmDelete, useListHelpers, buildOrderByFromSort } from '@/composables/useListHelpers'
import { useI18n } from 'vue-i18n'
import { SettingFileApi } from '@/api/setting/file.js'
import { formatFileSize } from '@/utils/file'
import { UploadFilled } from '@element-plus/icons-vue'
import { useUserStore } from '@/stores/user'

const DEFAULT_ORDER_BY = '-Id'

const { t } = useI18n()
const { proxy } = getCurrentInstance()
const userStore = useUserStore()
const tableRef = ref(null)
const uploadRef = ref(null)
const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
const { fetchApiList } = useListHelpers(proxy.$api)

const uploadUrl = '/api/system/uploads'
const uploadHeaders = computed(() => ({
  Authorization: `Bearer ${userStore.token.accessToken}`
}))

const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  detailVisible: false,
  currentDetail: {},
  orderBy: DEFAULT_ORDER_BY,
  uploadVisible: false,
  uploadList: [],
  uploading: false
})

const initData = async () => {
  const query = {
    keyword: datas.keyword,
    orderBy: datas.orderBy
  }

  await fetchApiList({
    apiMethod: SettingFileApi.getFileAssets,
    params: query,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders(headers && headers['x-pagination'])
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false }
  })
}

const onSearch = () => {
  p.pageIndex = 1
  initData()
}

const onSortChange = ({ prop, order }) => {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: DEFAULT_ORDER_BY,
      mapField: { createdTime: 'CreatedTime' }
    }
  )
  datas.orderBy = orderBy || DEFAULT_ORDER_BY
  p.pageIndex = 1
  initData()
}

const handleSelectionChange = (val) => {
  datas.multipleSelection = val
}

const deleteByIds = async (ids) => {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: t('common.tips') })
    return
  }

  const url = `/api/system/file-assets?ids=${ids.join(',')}`
  confirmDelete({
    url,
    method: 'delete',
    onSuccess: () => {
      tableRef.value?.clearSelection?.()
      initData()
    }
  })
}

const deleteItem = (id) => deleteByIds([id])
const deleteCheckAll = () => {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  deleteByIds(ids)
}

const openDetail = (row) => {
  datas.currentDetail = row
  datas.detailVisible = true
}

const openUpload = () => {
  datas.uploadList = []
  datas.uploadVisible = true
}

const closeUpload = () => {
  datas.uploadVisible = false
  datas.uploadList = []
  initData()
}

const submitUpload = () => {
  if (datas.uploadList.length === 0) {
    proxy.$message.warning(t('common.tips'))
    return
  }
  datas.uploading = true
  uploadRef.value.submit()
}

const handleUploadSuccess = (response, uploadFile, uploadFiles) => {
  // Check if all files are uploaded
  const allUploaded = uploadFiles.every(f => f.status === 'success')
  if (allUploaded) {
    datas.uploading = false
    proxy.$message.success(t('common.success'))
    // closeUpload will refresh list
    closeUpload()
  }
}

const handleUploadError = (err) => {
  datas.uploading = false
  proxy.$message.error(t('common.fail'))
}

const handleSizeChange = (val) => onSizeChange(val, initData)
const handleCurrentChange = (val) => onCurrentChange(val, initData)

; (async () => {
  await initData()
})()
</script>

<style scoped>
.w-240 {
  width: 240px;
}
</style>
