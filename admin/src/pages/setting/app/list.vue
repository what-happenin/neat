<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统设置' }, { title: $t('setting.app.title') }]"></location-bar>

    <toolbar-box style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input class="w-240" :placeholder="$t('setting.app.placeholder.name')" v-model="datas.keyword"
              @clear="initData" @keyup.enter.native="initData" clearable />
            <el-select class="w-160" v-model="datas.searchActive" :placeholder="$t('setting.app.placeholder.active')"
              clearable @change="initData">
              <el-option v-for="item in activeStatusOptions" :key="item.value" :label="item.label"
                :value="item.value" />
            </el-select>
            <el-button type="primary" icon="Search" @click="initData">{{ $t('common.search') }}</el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Plus" @click="openAdd">{{ $t('common.add') }}</el-button>
            <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">{{ $t('common.delete') }}</el-button>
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
          <el-table-column :label="$t('setting.app.name')" prop="name" min-width="200" />
          <el-table-column :label="$t('setting.app.appKey')" prop="appKey" min-width="220" />
          <el-table-column :label="$t('setting.app.permissions')" min-width="220" show-overflow-tooltip>
            <template #default="scope">
              <span class="grey">{{ scope.row.permissions }}</span>
            </template>
          </el-table-column>
          <el-table-column :label="$t('setting.app.rateLimit')" width="140" prop="rateLimitPerMinute">
            <template #default="scope">
              <el-input-number size="small" v-model="scope.row.rateLimitPerMinute" :min="0" :max="99999999"
                @change="updateField(scope.row.id, '/rateLimitPerMinute', scope.row.rateLimitPerMinute)" />
            </template>
          </el-table-column>
          <el-table-column :label="$t('setting.app.isActive')" width="80" align="center">
            <template #default="scope">
              <el-switch :active-value="true" :inactive-value="false" v-model="scope.row.isActive"
                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)" />
            </template>
          </el-table-column>
          <el-table-column :label="$t('setting.app.sortOrder')" width="120" prop="sortOrder" :sortable="'custom'">
            <template #default="scope">
              <el-input-number size="small" v-model="scope.row.sortOrder" :min="0" :max="99999999"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)" />
            </template>
          </el-table-column>
          <el-table-column prop="createdTime" :label="$t('setting.app.createdTime')" width="160" :sortable="'custom'" />
          <el-table-column fixed="right" :label="$t('common.operator')" width="120">
            <template #default="scope">
              <el-button size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)" />
              <el-button size="small" plain type="danger" icon="Delete" :title="$t('common.delete')"
                @click="deleteItem(scope.row.id)" />
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
        @update:pageSize="val => handleSizeChange(val)" @update:pageIndex="val => handleCurrentChange(val)" />
    </div>

    <EditPage v-model="datas.dialogVisible" :asDialog="true" :id="datas.editId" @saved="handleSaved" />
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance } from 'vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import EditPage from './edit.vue'
import Pager from '@/components/table/Pager.vue'
import { usePagination, useConfirmDelete, useListHelpers, buildOrderByFromSort, usePatchField } from '@/composables/useListHelpers'
import { useI18n } from 'vue-i18n'
import { useEnumStore } from '@/stores/enums'
import { SettingAppApi } from '@/api/setting/app.js'

const ENUM_ACTIVE_STATUS = 'ActiveStatus'
const DEFAULT_ORDER_BY = 'SortOrder,-Id'

const { t } = useI18n()
const { proxy } = getCurrentInstance()
const tableRef = ref(null)
const { confirmDelete } = useConfirmDelete(proxy)
const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
const { fetchApiList } = useListHelpers(proxy.$api)

const enumStore = useEnumStore()
const activeStatusOptions = ref([])

const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  dialogVisible: false,
  editId: 0,
  searchActive: null,
  orderBy: DEFAULT_ORDER_BY
})

const { patchField } = usePatchField(SettingAppApi.patchApp, val => { datas.loading = val })

const loadEnums = async () => {
  await enumStore.getEnums([ENUM_ACTIVE_STATUS])
  activeStatusOptions.value = enumStore.dict[ENUM_ACTIVE_STATUS] || []
}

const initData = async () => {
  const query = {
    keyword: datas.keyword,
    isActive: (datas.searchActive === null || datas.searchActive === '') ? null : (datas.searchActive === 1),
    orderBy: datas.orderBy
  }

  await fetchApiList({
    apiMethod: SettingAppApi.getApps,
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

const onSortChange = ({ prop, order }) => {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: DEFAULT_ORDER_BY,
      mapField: { sortOrder: 'SortOrder', createdTime: 'CreatedTime' }
    }
  )
  datas.orderBy = orderBy || DEFAULT_ORDER_BY
  p.pageIndex = 1
  initData()
}

const updateField = async (id, path, val) => {
  await patchField(id, path, val)
}

const handleSelectionChange = (val) => {
  datas.multipleSelection = val
}

const deleteByIds = async (ids) => {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: t('common.tips') })
    return
  }

  const url = `/api/system/sys-apps?ids=${ids.join(',')}`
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

const openAdd = () => {
  datas.editId = 0
  datas.dialogVisible = true
}

const openEdit = (id) => {
  datas.editId = id
  datas.dialogVisible = true
}

const handleSaved = () => {
  initData()
}

const handleSizeChange = (val) => onSizeChange(val, initData)
const handleCurrentChange = (val) => onCurrentChange(val, initData)

  ; (async () => {
    await loadEnums()
    await initData()
  })()
</script>
