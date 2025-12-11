<template>
	<div class="mainbody">
		<dt-location :data="[{title:'教学管理'},{title:'课程分类'}]"></dt-location>
		<dt-toolbar-box style="margin-bottom: 0px;">
			<template #default>
				<!-- 学习分类专用工具栏布局：上方筛选，下方操作按钮 -->
				<div class="lc-toolbar">
					<div class="filters-row">
						<el-input class="w-240" placeholder="输入关键字" v-model="datas.keyword" @clear="initData" @keyup.enter.native="initData" clearable />
						<!-- 父级分类筛选 -->
						<dt-dropdown-select
							v-model="datas.searchParentId"
							:data="datas.parentList"
							:props-options="{label:'name'}"
							placeholder="父级分类"
							:clearable="true"
							@change="initData"
						/>
						<!-- 启用状态筛选 -->
						<el-select class="w-160" v-model="datas.searchEnable" placeholder="启用状态" clearable @change="initData">
							<el-option label="启用" :value="true" />
							<el-option label="禁用" :value="false" />
						</el-select>
						<!-- 独立搜索按钮（紧跟最后一个筛选条件之后） -->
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
				<el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" row-key="id" :default-expand-all="false" stripe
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
							<el-switch :active-value="true" :inactive-value="false" v-model="scope.row.enable"
								@change="updateField(scope.row.id, '/enable', scope.row.enable)"></el-switch>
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
	import DtToolbarBox from '../../../components/layout/DtToolbarBox.vue'
	import EditPage from './edit.vue'
	import DtDropdownSelect from '@/components/control/DtDropdownSelect.vue'
	
	//获取全局属性
	const { proxy } = getCurrentInstance()
	const tableRef = ref(null)
	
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
		searchEnable: null,
		parentList: [],
	})
	
	// 加载父级分类（用于筛选）
	const loadParentList = async() => {
		await proxy.$api.request({
			url: `/admin/learning/category?includeNone=false`,
			success(res) {
				datas.parentList = res.data || []
			}
		})
	}
	
	//初始化数据（带筛选）
	const initData = async() => {
		let baseUrl = `/admin/learning/category`
		const params = []
		if (datas.keyword && datas.keyword.length > 0) {
			params.push(`keyword=${encodeURIComponent(datas.keyword)}`)
		}
		let parentId = datas.searchParentId
		if (Array.isArray(parentId)) {
			parentId = parentId[parentId.length - 1]
		}
		if (parentId) {
			params.push(`parentId=${encodeURIComponent(parentId)}`)
		}
		if (datas.searchEnable === true || datas.searchEnable === false) {
			params.push(`enable=${encodeURIComponent(datas.searchEnable)}`)
		}
		const sendUrl = params.length ? `${baseUrl}?${params.join('&')}` : baseUrl
		//获取列表
		await proxy.$api.request({
			url: sendUrl,
			beforeSend() {
				datas.loading = true
			},
			success(res) {
				datas.listData = res.data
			},
			error(err) {
				datas.listData = []
			},
			complete() {
				datas.loading = false
			}
		})
	}
	//多选删除
	const deleteCheckAll = () => {
		//拿到选中的数据
		let list = datas.multipleSelection
		//检查是否有选中
		if (!list.length) {
			proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
			return false
		}
		//执行删除操作
		proxy.$confirm('确认要删除该记录吗？', '提示', {
			confirmButtonText: '确定',
			cancelButtonText: '取消',
			type: 'warning'
		}).then(() => {
			let ids = list.map(obj => obj.id)
			proxy.$api.request({
				method: 'delete',
				url: `/admin/learning/category?ids=${ids.toString()}`,
	
				
				success(res) {
					tableRef.value.clearSelection() //清除选中状态
					initData() //重新加载列表
				}
			})
		}).catch(() => { })
	}
	//单项删除
	const deleteItem = (val) => {
		//执行删除操作
		proxy.$confirm('确认要删除该记录吗？', '提示', {
			confirmButtonText: '确定',
			cancelButtonText: '取消',
			type: 'warning'
		}).then(() => {
			proxy.$api.request({
				method: 'delete',
				url: `/admin/learning/category/${val}`,
				loading: true,
				successMsg: '已删除成功',
				success(res) {
					initData() //重新加载列表
				}
			})
			
		}).catch(() => { })
	}
	//修改部分字段
	const updateField = (id, path, val) => {
		proxy.$api.request({
			method: 'patch',
			url: `/admin/learning/category/${id}`,
			data: [{ "op": "replace", "path": path, "value": val }],
			loading: true,
			success (res) { }// 可以在这里添加成功后的处理逻辑}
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
