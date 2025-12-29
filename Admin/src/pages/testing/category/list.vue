<template>
	<div class="mainbody">
		<location-bar :data="[{title:'测评管理'},{title:'题目分类'}]"></location-bar>
		<toolbar-box style="margin-bottom: 0px;">
			<template #default>
				<div class="lc-toolbar">
					<div class="filters-row">
						<el-input class="w-240" placeholder="输入关键字" v-model="datas.keyword" @clear="initData" @keyup.enter.native="initData" clearable />
						<!-- 题库筛选 -->
						<el-select class="w-220" v-model="datas.searchBankId" placeholder="所属题库" clearable filterable @change="onBankChanged">
							<el-option v-for="b in datas.bankOptions" :key="b.id" :label="b.name" :value="b.id" />
						</el-select>
						<!-- 父级分类筛选（仅当选择了题库后可选） -->
						<dropdown-select
							v-model="datas.searchParentId"
							:data="datas.parentList"
							:props-options="{label:'name'}"
							placeholder="所属分类"
							:disabled="!datas.searchBankId"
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
						<el-button type="danger" plain icon="Delete" @click="deleteCheckAll">删除</el-button>
					</div>
				</div>
			</template>
		</toolbar-box>
		
		<div class="content-box">
			<!-- 未选择题库：展示引导占位 -->
			<el-card v-if="!datas.searchBankId" class="table-card" shadow="never">
				<el-empty description="请选择上方题库后加载该题库的分类数据">
					<template #extra>
						<el-text type="info">选择"所属题库"将自动加载对应的分类树数据</el-text>
					</template>
				</el-empty>
			</el-card>

			<!-- 已选择题库：展示分类树 -->
			<el-card v-else class="table-card">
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
							<el-button size="small" plain type="danger" icon="Delete" @click="deleteItem(scope.row.id)"></el-button>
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
	import ToolbarBox from '@/components/layout/ToolbarBox.vue'
	import EditPage from './edit.vue'
	import DropdownSelect from '@/components/control/DropdownSelect.vue'
	import { useConfirmDelete, useListHelpers } from '@/composables/useListHelpers'
	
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
		searchBankId: null,
		searchParentId: null,
		searchActive: null,
		bankOptions: [],
		parentList: [],
	})
	
	const loadBankOptions = async() => {
		await proxy.$api.request({
			url: `/api/testing/question-banks/options?limit=500`,
			success(res) {
				const items = res.data?.items || res.data || []
				datas.bankOptions = items.map(x => ({ id: x.id, name: x.name }))
			}
		})
	}

	const loadParentList = async() => {
		if (!datas.searchBankId) {
			datas.parentList = []
			return
		}
		await proxy.$api.request({
		url: `/api/testing/question-categories/options?questionBankId=${datas.searchBankId}&includeNone=false`,
		success(res) {
			datas.parentList = res.data.items || []
		}
		})
	}
	
	const onBankChanged = async() => {
		datas.searchParentId = null
		await loadParentList()
		await initData()
	}
	
	const initData = async () => {
		if (!datas.searchBankId) {
			datas.listData = []
			return
		}
		const baseUrl = `/api/testing/question-categories`
		let parentId = datas.searchParentId
		if (Array.isArray(parentId)) parentId = parentId[parentId.length - 1]
		const query = {
			questionBankId: datas.searchBankId,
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
			url: `/api/testing/question-categories?ids=${ids.join(',')}`,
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
			url: `/api/testing/question-categories/${id}`,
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
	
	loadBankOptions()
	loadParentList()
	initData()
</script>

