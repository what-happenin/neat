<template>
	<div class="mainbody">
		<location-bar :data="[{title:'教学管理'},{title:'课程分类'}]"></location-bar>
		<toolbar-box style="margin-bottom: 0px;">
			<template #default>
				<!-- 学习分类专用工具栏布局：上方筛选，下方操作按钮 -->
				<div class="lc-toolbar">
					<div class="filters-row">
						<el-input class="w-240" placeholder="输入关键字" v-model="datas.keyword" @clear="initData" @keyup.enter.native="initData" clearable />
						<!-- 父级分类筛选 -->
						<dropdown-select
							v-model="datas.searchParentId"
							:data="datas.parentList"
							:props-options="{label:'name'}"
							placeholder="课程分类"
							:clearable="true"
							@change="initData"
						/>
						<!-- 启用状态筛选 -->
						<el-select class="w-160" v-model="datas.searchActive" placeholder="启用状态" clearable @change="initData">
							<el-option label="启用" :value="true" />
							<el-option label="禁用" :value="false" />
						</el-select>
						<!-- 独立搜索按钮（紧跟最后一个筛选条件之后） -->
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
	
	//获取全局属性
	const { proxy } = getCurrentInstance()
	const tableRef = ref(null)
	// 通用删除与列表请求
	const { confirmDelete } = useConfirmDelete(proxy)
	const { fetchPagedList } = useListHelpers(proxy.$api)
	
	//定义属性
	const datas = reactive({
		loading: false,
		keyword: '',
		listData: [],
		multipleSelection: [],
		// 弹框相关
		dialogVisible: false,
		editId: 0,
		parentId: null,
		// 筛选项
		searchParentId: null,
		searchActive: null,
		parentList: [],
	})
	
	// 加载父级分类（用于筛选）
	const loadParentList = async() => {
		await proxy.$api.request({
			url: `/api/learning/course-categories`,
			data: {
				includeNone: false
			},
			success(res) {
				datas.parentList = res.data || []
			}
		})
	}
	
	// 初始化数据（带筛选；使用通用封装）
	const initData = async () => {
		const baseUrl = `/api/learning/course-categories`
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
	// 统一删除（单个/批量）——对齐课程列表用法
	const deleteByIds = async (ids) => {
	if (!ids?.length) {
		proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
		return
	}
	await confirmDelete({
		url: `/api/learning/course-categories?ids=${ids.join(',')}`,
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
	//修改部分字段
	const updateField = (id, path, val) => {
		proxy.$api.request({
			method: 'patch',
			url: `/api/learning/course-categories/${id}`,
			data: [{ "op": "replace", "path": path, "value": val }],
			loading: true,
			success (res) { initData() }// 可以在这里添加成功后的处理逻辑}
		})
	}
	//选中第几行
	const handleSelectionChange = (val) => {
		datas.multipleSelection = val
	}

	// 打开编辑弹框
	const openEdit = (id) => {
		datas.editId = id
		datas.parentId = null
		datas.dialogVisible = true
	}
	// 打开添加子类弹框
	const openAddChild = (parentId) => {
		datas.editId = 0
		datas.parentId = parentId
		datas.dialogVisible = true
	}
	// 保存回调（刷新列表并保持树形展开体验）
	const handleSaved = () => {
		initData()
	}
	
	//执行初始化方法
	loadParentList()
	initData()
</script>
