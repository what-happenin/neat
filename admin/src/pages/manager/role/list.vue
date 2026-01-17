<template>
	<div class="mainbody">
		<location-bar :data="[{title:$t('manager.moduleName')},{title:$t('manager.role.title')}]"></location-bar>
		<toolbar-box style="margin-bottom: 0px;">
			<template #default>
				<div class="lc-toolbar">
					<div class="filters-row">
						<el-input class="w-240" :placeholder="$t('common.placeholder.input')" v-model="datas.keyword" @clear="initData" @keyup.enter.native="initData" clearable />
						<el-select class="w-160" v-model="datas.searchActive" :placeholder="$t('manager.role.isActive')" clearable @change="initData">
							<el-option :label="$t('common.status.enable')" :value="true" />
							<el-option :label="$t('common.status.disable')" :value="false" />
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
				<el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" stripe class="table-list" @selection-change="handleSelectionChange" @sort-change="onSortChange">
					<el-table-column type="selection" width="45" :selectable="selectableRow"></el-table-column>
					<el-table-column prop="id" label="ID" width="80" align="center" sortable="custom"></el-table-column>
					<el-table-column prop="name" :label="$t('manager.role.name')" min-width="120"></el-table-column>
					<el-table-column prop="title" :label="$t('manager.role.displayName')" min-width="150"></el-table-column>
					<el-table-column prop="dataScope" :label="$t('manager.role.dataScope')" min-width="150">
						<template #default="scope">
							<el-tag type="info">{{ formatDataScope(scope.row.dataScope) }}</el-tag>
						</template>
					</el-table-column>
					<el-table-column prop="sortOrder" :label="$t('manager.role.sortOrder')" width="120" align="center" sortable="custom"></el-table-column>
					<el-table-column prop="createdTime" :label="$t('common.createdTime')" width="160" sortable="custom"></el-table-column>
					<el-table-column prop="isActive" :label="$t('manager.role.isActive')" width="100" align="center">
						<template #default="scope">
							<el-tag v-if="scope.row.isActive" type="success">{{ $t('common.status.enable') }}</el-tag>
							<el-tag v-else type="info">{{ $t('common.status.disable') }}</el-tag>
						</template>
					</el-table-column>
					<el-table-column prop="isSystem" :label="$t('manager.role.isSystem')" width="90" align="center">
						<template #default="scope">
							<el-tag v-if="scope.row.isSystem==1" type="warning" effect="plain">{{ $t('manager.role.isSystemTrue') }}</el-tag>
							<el-tag v-else effect="plain">{{ $t('manager.role.isSystemFalse') }}</el-tag>
						</template>
					</el-table-column>
					<el-table-column fixed="right" :label="$t('common.operator')" width="160" align="center">
						<template #default="scope">
							<el-button size="small" :title="$t('manager.role.authorize')"  icon="Key" @click="$router.push(`/manager/role/authorize/${scope.row.id}`)" :disabled="scope.row.name=='SuperAdmin'"></el-button>
							<el-button size="small" :title="$t('common.edit')"  icon="Edit" @click="openEdit(scope.row.id)"></el-button>
							<el-button size="small" :title="$t('manager.role.tips.systemRoleDelete')" type="danger" plain icon="Delete" :disabled="scope.row.isSystem==1" @click="deleteItem(scope.row.id)"></el-button>
						</template>
					</el-table-column>
				</el-table>
			</el-card>
			
			<div class="pager-box">
				<Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
					@update:pageSize="val => handleSizeChange(val)" @update:pageIndex="val => handleCurrentChange(val)" />
			</div>
		</div>
		
		<!-- Edit Dialog -->
		<EditPage v-model="datas.dialogVisible" :id="datas.editId" @saved="handleSaved" />
	</div>
</template>

<script setup>
	import { ref,reactive,getCurrentInstance,onMounted } from "vue"
	import ToolbarBox from '@/components/layout/ToolbarBox.vue'
	import Pager from '@/components/table/Pager.vue'
	import EditPage from './edit.vue'
	import { ManagerRoleApi } from '@/api/manager/role.js'
	import { usePagination, useConfirmDelete, useListHelpers, buildOrderByFromSort, usePatchField } from '@/composables/useListHelpers'
	import { useI18n } from 'vue-i18n'
	import { useEnumStore } from '@/stores/enums'
	
	//获取全局属性
	const { proxy } = getCurrentInstance()
	const { t } = useI18n()
	const enumStore = useEnumStore()
	const tableRef = ref(null)
	
	// 通用工具
	const { confirmDelete } = useConfirmDelete(proxy)
	const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination()
	const { fetchApiList } = useListHelpers(proxy.$api)
	const { patchField } = usePatchField(ManagerRoleApi.patchRole, val => { datas.loading = val })

	//定义属性
	const datas = reactive({
		loading: false,
		keyword: '',
		searchActive: null,
		listData: [],
		multipleSelection: [],
		orderBy: '-Id',
		dialogVisible: false,
		editId: 0
	})
	
	// 数据范围格式化
	const formatDataScope = (val) => {
		const list = enumStore.dict['DataScopeMode'] || []
		const found = list.find(x => x.value === val)
		return found ? (found.label || found.name) : '-'
	}

	// 修改部分字段（JSON Patch）
	const updateField = async (id, path, val) => {
		await patchField(id, path, val)
	}
	
	// 初始化数据
	const initData = async() => {
		const params = {
			keyword: datas.keyword,
			orderBy: datas.orderBy
		}
		if (datas.searchActive !== null && datas.searchActive !== '') {
			params.isActive = datas.searchActive
		}

		await fetchApiList({
			apiMethod: ManagerRoleApi.getRoles,
			params: params,
			makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
			onBefore: () => { datas.loading = true },
			onSuccess: ({ items, headers }) => {
				datas.listData = items
				setFromHeaders(headers['x-pagination'])
			},
			onFinally: () => { datas.loading = false }
		})
	}
	
	// 打开新增弹窗
	const openAdd = () => {
		datas.editId = 0
		datas.dialogVisible = true
	}

	// 打开编辑弹窗
	const openEdit = (id) => {
		datas.editId = id
		datas.dialogVisible = true
	}

	// 处理保存成功事件
	const handleSaved = () => {
		initData()
	}
	
	// 排序
	const onSortChange = ({ prop, order }) => {
		const orderBy = buildOrderByFromSort(
			{ prop, order },
			{
				defaultOrderBy: '-Id',
				mapField: { 
					id: 'Id', 
					sortOrder: 'SortOrder', 
					createdTime: 'CreatedTime' 
				}
			}
		)
		datas.orderBy = orderBy || '-Id'
		p.pageIndex = 1
		initData()
	}
	
	//分页大小切换
	const handleSizeChange = (val) => {
		onSizeChange(val)
		initData()
	}
	
	//当前页切换
	const handleCurrentChange = (val) => {
		onCurrentChange(val)
		initData()
	}
	
	//表格多选
	const handleSelectionChange = (val) => {
		datas.multipleSelection = val
	}
	
	//表格行是否可选
	const selectableRow = (row, index) => {
		return row.isSystem != 1
	}
	
	//单个删除
	const deleteItem = (id) => {
		confirmDelete({
			apiMethod: () => ManagerRoleApi.deleteRoles([id]),
			message: t('common.confirmDelete'),
			onSuccess: initData
		})
	}
	
	//批量删除
	const deleteCheckAll = () => {
		if (datas.multipleSelection.length == 0) {
			proxy.$message.error(t('manager.role.tips.selectDelete'))
			return
		}
		const ids = datas.multipleSelection.map(item => item.id)
		confirmDelete({
			apiMethod: () => ManagerRoleApi.deleteRoles(ids),
			message: t('common.confirmDelete'),
			onSuccess: initData
		})
	}
	
	onMounted(async () => {
		await enumStore.getEnum('DataScopeMode')
		initData()
	})
</script>

<style scoped>
.table-card {
	min-height: calc(100vh - 200px);
}
</style>
