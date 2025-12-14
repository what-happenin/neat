<template>
	<div class="mainbody">
		<dt-location :data="[{title:'测评管理'},{title:'题目分类'}]"></dt-location>
		<dt-toolbar-box style="margin-bottom: 0px;">
			<template #default>
				<div class="lc-toolbar">
					<div class="filters-row">
						<el-input class="w-240" placeholder="输入关键字" v-model="datas.keyword" @clear="initData" @keyup.enter.native="initData" clearable />
						<!-- 父级分类筛选 -->
						<dt-dropdown-select
							v-model="datas.searchParentId"
							:data="datas.parentList"
							:props-options="{label:'name'}"
							placeholder="题目分类"
							:clearable="true"
							@change="initData"
						/>
						<!-- 启用状态筛选 -->
						<el-select class="w-160" v-model="datas.searchActive" placeholder="启用状态" clearable @change="initData">
							<el-option label="启用" :value="true" />
							<el-option label="禁用" :value="false" />
						</el-select>
						<el-button type="primary" icon="Search" @click="initData">搜索</el-button>
					</div>
					<div class="actions-row">
						<el-button type="primary" icon="Plus" @click="openAddChild(null)">新增</el-button>
						<el-button type="danger" icon="Delete" @click="deleteCheckAll">删除</el-button>
					</div>
				</div>
			</template>
		</dt-toolbar-box>
		
		<div class="content-box">
			<el-card class="table-card">
				<el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" row-key="id" :default-expand-all="true" stripe
					:tree-props="{children: 'children', hasChildren: 'hasChildren'}" class="table-list" @selection-change="handleSelectionChange">
					<el-table-column type="selection" width="45"></el-table-column>
					<el-table-column label="分类序号" width="220">
						<template #default="scope">
							<span class="grey">{{scope.row.id}}</span>
						</template>
					</el-table-column>
					<el-table-column label="分类名称" min-width="160">
						<template #default="scope">
							<span>{{scope.row.name}}</span>
						</template>
					</el-table-column>
					<el-table-column prop="createdTime" label="创建时间" width="160"></el-table-column>
					<el-table-column label="排序" width="120">
						<template #default="scope">
							<el-input-number size="small" v-model="scope.row.sortOrder"
								@change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)" :min="-99999999" :max="99999999"></el-input-number>
						</template>
					</el-table-column>
					<el-table-column label="启用" width="80" align="center">
						<template #default="scope">
							<el-switch :active-value="true" :inactive-value="false" v-model="scope.row.isActive"
								@change="updateField(scope.row.id, '/isActive', scope.row.isActive)"></el-switch>
						</template>
					</el-table-column>
					<el-table-column fixed="right" label="操作" width="120">
						<template #default="scope">
							<el-button size="small" icon="Edit" @click="openEdit(scope.row.id)"></el-button>
							<el-button size="small" icon="Plus" @click="openAddChild(scope.row.id)"></el-button>
							<el-button size="small" type="danger" icon="Delete" @click="deleteItem(scope.row.id)"></el-button>
						</template>
					</el-table-column>
				</el-table>
			</el-card>
		</div>

		<!-- 分类编辑弹框（复用 edit.vue 页面） -->
		<EditPage
			v-model="datas.dialogVisible"
			:asDialog="true"
			:id="datas.editId"
			:parentId="datas.parentId"
			@saved="handleSaved"
		/>
	</div>
</template> 

<script setup>
	import { ref,reactive,getCurrentInstance } from "vue"
	import DtToolbarBox from '@/components/layout/DtToolbarBox.vue'
	import EditPage from './edit.vue'
	import DtDropdownSelect from '@/components/control/DtDropdownSelect.vue'
	import { useConfirmDelete, useListHelpers } from '@/utils/useListHelpers'
	
	const { proxy } = getCurrentInstance()
	const tableRef = ref(null)
	const { confirmDelete } = useConfirmDelete(proxy)
	const { fetchPagedList } = useListHelpers(proxy.$api)
	
	const datas = reactive({
		loading: false,
		keyword: '',
		listData: [],
		multipleSelection: [],
		dialogVisible: false,
		editId: 0,
		parentId: null,
		searchParentId: null,
		searchActive: null,
		parentList: [],
	})
	
	const loadParentList = async() => {
		await proxy.$api.request({
			url: `/testing/question-category`,
			data: { includeNone: false },
			success(res) { datas.parentList = res.data || [] }
		})
	}
	
	const initData = async () => {
		const baseUrl = `/testing/question-category`
		let parentId = datas.searchParentId
		if (Array.isArray(parentId)) parentId = parentId[parentId.length - 1]
		const query = {
			keyword: datas.keyword,
			parentId,
			isactive: datas.searchActive,
			includeNone: false
		}
		await fetchPagedList({
			url: baseUrl,
			query,
			onBefore: () => { datas.loading = true },
			onSuccess: ({ items }) => { datas.listData = items || [] },
			onError: () => { datas.listData = [] },
			onFinally: () => { datas.loading = false }
		})
	}

	const deleteByIds = async (ids) => {
		if (!ids?.length) {
			proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
			return
		}
		await confirmDelete({
			url: `/testing/question-category?ids=${ids.join(',')}`,
			method: 'delete',
			successMsg: '已删除成功',
			onSuccess: () => {
				tableRef.value?.clearSelection?.()
				initData()
			}
		})
	}
	const deleteItem = (val) => deleteByIds([val])
	const deleteCheckAll = () => {
		const ids = (datas.multipleSelection || []).map(x => x.id)
		deleteByIds(ids)
	}
	
	const updateField = (id, path, val) => {
		proxy.$api.request({
			method: 'patch',
			url: `/testing/question-category/${id}`,
			data: [{ "op": "replace", "path": path, "value": val }],
			loading: true,
			success () { initData() }
		})
	}
	
	const handleSelectionChange = (val) => { datas.multipleSelection = val }

	const openEdit = (id) => {
		datas.editId = id
		datas.parentId = null
		datas.dialogVisible = true
	}
	const openAddChild = (parentId) => {
		datas.editId = 0
		datas.parentId = parentId
		datas.dialogVisible = true
	}
	const handleSaved = () => { initData() }
	
	loadParentList()
	initData()
</script>

