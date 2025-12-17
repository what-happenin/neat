<template>
	<div class="mainbody">
		<dt-location :data="[{title:'系统管理'},{title:'角色列表'}]"></dt-location>
		<dt-toolbar-box>
			<template #default>
				<div class="list-box">
					<div class="l-list">
						<el-button-group>
							<el-button icon="Plus" @click="$common.linkUrl('/manager/role/edit')">新增</el-button>
							<el-button icon="Delete" @click="deleteCheckAll">删除</el-button>
						</el-button-group>
					</div>
					<div class="r-list">
						<div class="search-box">
							<el-input placeholder="输入关健字" v-model="datas.keyword" @clear="initData" @keyup.enter.native="initData" clearable>
								<template #append>
									<el-button icon="Search" @click="initData"></el-button>
								</template>
							</el-input>
						</div>
					</div>
				</div>
			</template>
		</dt-toolbar-box>
		
		<div class="content-box">
			<el-card class="table-card">
				<el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" stripe class="table-list" @selection-change="handleSelectionChange">
					<el-table-column type="selection" width="45" :selectable="selectableRow"></el-table-column>
					<el-table-column prop="name" label="角色标识" min-width="120"></el-table-column>
					<el-table-column prop="title" label="角色名称" min-width="150"></el-table-column>
					<el-table-column prop="roleType" label="角色类型" width="120">
						<template #default="scope">
							<el-tag size="small" type="info" effect="dark" v-if="scope.row.roleType==0">普通会员</el-tag>
							<el-tag size="small" type="warning" effect="dark" v-else-if="scope.row.roleType==1">系统管理员</el-tag>
							<el-tag size="small" type="success" effect="dark" v-else-if="scope.row.roleType==2">超级管理员</el-tag>
						</template>
					</el-table-column>
					<el-table-column prop="isSystem" label="系统默认" width="90" align="center">
						<template #default="scope">
							<el-icon v-if="scope.row.isSystem==1"><Check /></el-icon>
							<el-icon v-else><Minus /></el-icon>
						</template>
					</el-table-column>
					<el-table-column fixed="right" label="操作" width="120">
						<template #default="scope">
							<el-button size="small" icon="Edit" @click="$common.linkUrl(`/manager/role/edit/${scope.row.id}`)"></el-button>
							<template v-if="scope.row.isSystem==1">
								<el-tooltip content="系统默认角色不可删除" placement="top">
									<el-button size="small" type="danger" icon="Delete" :disabled="true"></el-button>
								</el-tooltip>
							</template>
							<el-button v-else size="small" type="danger" icon="Delete" @click="deleteItem(scope.row.id)"></el-button>
						</template>
					</el-table-column>
				</el-table>
			</el-card>
			
			<div class="pager-box">
				<el-pagination background
					@size-change="handleSizeChange"
					@current-change="handleCurrentChange"
					:current-page="datas.pageIndex"
					:page-sizes="[10, 20, 50, 100]"
					:page-size="datas.pageSize"
					layout="total, sizes, prev, pager, next, jumper"
					:total="datas.totalCount">
				</el-pagination>
			</div>
		</div>
	</div>
</template>

<script setup>
	import { ref,reactive,getCurrentInstance } from "vue"
	import DtToolbarBox from '../../../components/layout/DtToolbarBox.vue'
	
	//获取全局属性
	const { proxy } = getCurrentInstance()
	const tableRef = ref(null)
	
	//定义属性
	const datas = reactive({
		loading: false,
		keyword: '',
		totalCount: 0,
		pageSize: 10,
		pageIndex: 1,
		listData: [],
		multipleSelection: [],
	})
	
	//初始化数据
	const initData = async() => {
		let sendUrl = `/admin/manager/role?pageSize=${datas.pageSize}&pageIndex=${datas.pageIndex}`
		if (datas.keyword.length > 0) {
			sendUrl += `&keyword=${encodeURIComponent(datas.keyword)}`
		}
		//获取分页列表
		await proxy.$api.request({
			url: sendUrl,
			beforeSend() {
				datas.loading = true
			},
			success(res) {
				datas.listData = res.data;
				let pageInfo = JSON.parse(res.headers["x-pagination"])
				datas.totalCount = pageInfo.totalCount
				datas.pageSize = pageInfo.pageSize
				datas.pageIndex = pageInfo.pageIndex
			},
			error(err) {
				datas.listData = []
			},
			complete() {
				datas.loading = false
			}
		})
	}
	// 控制哪些行可被多选框选中：系统默认角色不可选
	const selectableRow = (row, index) => {
		return row.isSystem != 1
	}
	//多选删除
	const deleteCheckAll = () => {
		//拿到选中的数据
		let list = datas.multipleSelection
		//检查是否有选中
		if (!list.length) {
			proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
			return false;
		}
		// 过滤系统默认角色
		const deletables = list.filter(x => x.isSystem != 1)
		if (!deletables.length) {
			proxy.$message({ type: 'warning', message: '系统默认角色不可删除' })
			return
		}
		if (deletables.length < list.length) {
			proxy.$message({ type: 'info', message: '已自动排除系统默认角色' })
		}
		//执行删除操作
		proxy.$confirm('确认要删除该记录吗？', '提示', {
			confirmButtonText: '确定',
			cancelButtonText: '取消',
			type: 'warning'
		}).then(() => {
			let ids = deletables.map(obj => obj.id)
			proxy.$api.request({
				method: 'delete',
				url: `/admin/manager/role?ids=${ids.toString()}`,
				loading: true,
				successMsg: '已删除成功',
				success(res) {
					tableRef.value.clearSelection() //清除选中状态
					initData() //重新加载列表
				}
			})
		}).catch(() => { })
	}
	//单项删除
	const deleteItem = (val) => {
		// 兜底：防止误删系统默认角色
		const target = datas.listData.find(x => x.id === val)
		if (target && target.isSystem == 1) {
			proxy.$message({ type: 'warning', message: '系统默认角色不可删除' })
			return
		}
		//执行删除操作
		proxy.$confirm('确认要删除该记录吗？', '提示', {
			confirmButtonText: '确定',
			cancelButtonText: '取消',
			type: 'warning'
		}).then(() => {
			proxy.$api.request({
				method: 'delete',
				url: `/admin/manager/role/${val}`,
				loading: true,
				successMsg: '已删除成功',
				success(res) {
					initData() //重新加载列表
				}
			})
			
		}).catch(() => { })
	}
	//选中第几行
	const handleSelectionChange = (val) => {
		datas.multipleSelection = val
	}
	//每页显示数量
	const handleSizeChange = (val) => {
		if (datas.pageSize != val) {
			datas.pageSize = val
			initData()
		}
	}
	//跳转到第几页
	const handleCurrentChange = (val) => {
		if (datas.pageIndex != val) {
			datas.pageIndex = val
			initData()
		}
	}
	
	//执行初始化方法
	initData()
</script>
