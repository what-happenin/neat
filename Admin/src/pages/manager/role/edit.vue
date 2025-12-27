<template>
	<div class="mainbody">
		<location-bar :data="[{title:'系统用户'},{title:'编辑角色'}]"></location-bar>
		<div class="content-box">
			<form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
				<el-tab-pane label="基本信息" name="info">
					<div class="tab-content">
						<el-form-item label="角色类型">
							<el-select v-model="datas.model.roleType" placeholder="请选择...">
							<el-option label="普通会员" :value="3"></el-option>
							<el-option label="系统管理员" :value="1"></el-option>
							<el-option label="超级管理员" :value="2"></el-option>
						</el-select>
						</el-form-item>
						<el-form-item prop="name" label="角色标识">
							<el-input v-model="datas.model.name" placeholder="唯一名称，不可重复"></el-input>
						</el-form-item>
						<el-form-item prop="title" label="角色名称">
							<el-input v-model="datas.model.title" placeholder="允许中文,128字符内"></el-input>
						</el-form-item>
						<el-form-item label="分配权限" v-if="datas.model.roleType===1">
							<el-card>
								<!-- 工具栏：全选/全不选/展开/收起/过滤/仅显示已选 -->
								<div class="tree-tools" style="margin-bottom: 8px; display:flex; gap:8px; flex-wrap:wrap; align-items:center;">
									<el-button size="small" @click="toggleAll(true)">全选</el-button>
									<el-button size="small" @click="toggleAll(false)">全不选</el-button>
									<el-button size="small" @click="toggleExpand(true)">展开全部</el-button>
									<el-button size="small" @click="toggleExpand(false)">收起全部</el-button>
									<el-input
										style="width:240px;"
										placeholder="过滤菜单/权限"
										clearable
										v-model="datas.filterText"
										@input="applyFilter"
										@clear="applyFilter"
									/>
									<el-checkbox v-model="datas.showCheckedOnly" @change="applyFilter">仅显示已选</el-checkbox>
								</div>
								<!-- 权限树 -->
								<el-tree
									ref="permTreeRef"
									:key="datas.treeKey"
									:data="datas.model.navigation"
									node-key="id"
									:default-expand-all="datas.expandAll"
									:expand-on-click-node="false"
									:props="datas.treeProps"
									:filter-node-method="filterTreeNode"
								>
									<template #default="{ node, data }">
										<div class="tree-node" style="display:flex; align-items:center; gap:12px;">
											<el-checkbox
												v-model="data.isSelected"
												:indeterminate="!!data._indeterminate"
												@change="(val)=>onNodeCheckChange(val, node, data)"
											>
												{{ data.title }}
											</el-checkbox>
											<div class="tools-box" v-if="data.resource && data.resource.length">
												<el-checkbox
													v-for="item in data.resource"
													:key="item.name"
													v-model="item.isSelected"
													@change="()=>onResourceChange(node, data)"
												>
													{{ item.title }}
												</el-checkbox>
											</div>
										</div>
									</template>
								</el-tree>
							</el-card>
						</el-form-item>
					</div>
				</el-tab-pane>
			</form-box>
		</div>
		
		<div class="footer-box">
			<div class="footer-btn">
				<el-button type="primary" :loading="datas.loading" @click="submitForm">确认保存</el-button>
				<el-button plain @click="$common.back()">返回上一页</el-button>
			</div>
		</div>
	</div>
</template>

<script setup>
	import { ref,reactive,getCurrentInstance } from "vue"
	import FormBox from '@/components/layout/FormBox.vue'
	import * as treeUtils from '@/utils/treeUtils.js'
	
	//获取全局属性
	const { proxy } = getCurrentInstance()
	//Ref对象
	const editFormRef = ref(null)
	const permTreeRef = ref(null) // 权限树 ref
	
	//接收props传值
	const props = defineProps({
		id: 0
	})
	
	//定义页面属性
	const datas = reactive({
		loading: false,
		model: {
			id: 0,
			name: null,
			title: null,
			roleType: 1,
			isSystem: 0,
			navigation: []
		},
		rules: {
			name: [
				{ required: true, message: '请输入角色标识', trigger: 'blur' },
				{ min: 2, max: 128, message: '长度在 2 到 128 个字符', trigger: 'blur' },
				{ pattern: /^[0-9a-zA-Z_]{1,}$/, message: '只能字母数字下划线', trigger: 'blur' }
			],
			title: [
				{ required: true, message: '请输入角色标题', trigger: 'blur' },
			],
			roleType: [
				{ required: true, message: '请选择角色类型', trigger: 'change' }
			]
		},
		// el-tree 配置
		treeProps: { label: 'title', children: 'children' },
		// 控制树展开/重渲染的状态
		expandAll: true,
		treeKey: 0,
		// 过滤
		filterText: '',
		showCheckedOnly: false
	})
	
	// ---------- 权限树通用方法（统一控制选中、半选、级联） ----------
	
	// 从当前 el-tree 节点一路向上重算祖先
	const updateAncestors = (elNode) => {
		let p = elNode && elNode.parent
		while (p) {
			treeUtils.recalcSelf(p.data)
			p = p.parent
		}
	}
	// 节点复选框变化（选父=选全子及资源；取消同理），并回流祖先
	const onNodeCheckChange = (val, elNode, data) => {
		treeUtils.setNodeAndDescendants(data, val)
		updateAncestors(elNode)
		applyFilter() // 可能影响“仅显示已选”的过滤
	}
	// 资源复选框变化，重算当前节点与祖先
	const onResourceChange = (elNode, data) => {
		treeUtils.recalcSelf(data)
		updateAncestors(elNode)
		applyFilter()
	}
	// 全选/全不选
	const toggleAll = (val) => {
		treeUtils.walk(datas.model.navigation, n => treeUtils.setNodeAndDescendants(n, val))
		applyFilter()
	}
	// 展开/收起全部（通过 key 强制重渲染以应用 default-expand-all）
	const toggleExpand = (val) => {
		datas.expandAll = !!val
		datas.treeKey++
	}
	// el-tree 过滤：结合关键字与“仅显示已选”
	const filterTreeNode = (value, data, node) => {
		return treeUtils.filterTreeNode(value, data, node, {
			showCheckedOnly: datas.showCheckedOnly
		})
	}
	const applyFilter = () => {
		if (permTreeRef.value) {
			permTreeRef.value.filter(datas.filterText)
		}
	}
	// ---------- 权限树通用方法 结束 ----------
	
	//初始化数据
	const initData = async() => {
		//修改时赋值
		if (props.id) {
			await proxy.$api.request({
				url: `/admin/manager/role/${props.id}`,
				loading: true,
				success(res) {
					datas.model = res.data
					treeUtils.normalizeTree(datas.model.navigation)
					// 默认展开
					datas.expandAll = true
					datas.treeKey++
					applyFilter()
				}
			})
		} else {
			await proxy.$api.request({
				url: '/admin/manager/role/menu',
				loading: true,
				success(res) {
					//赋值给model菜单
					datas.model.navigation = res.data
					treeUtils.normalizeTree(datas.model.navigation)
					// 默认展开
					datas.expandAll = true
					datas.treeKey++
					applyFilter()
				}
			});
		}
	}
	//提交表单
	const submitForm = () => {
		//调用组件验证表单
		editFormRef.value.form.validate((valid) => {
			if(valid) {
				//Id大于0则修改，否则添加
				if (datas.model.id > 0) {
					proxy.$api.request({
						method: 'put',
						url: `/admin/manager/role/${datas.model.id}`,
						data: datas.model,
						successMsg: '修改管理角色已成功',
						beforeSend() {
							datas.loading = true
						},
						success(res) {
							proxy.$common.linkUrl('/manager/role/list') //跳转加列表页
						},
						complete() {
							datas.loading = false
						}
					})
				} else {
					proxy.$api.request({
						method: 'post',
						url: '/admin/manager/role',
						data: datas.model,
						successMsg: '新增管理角色已成功',
						beforeSend() {
							datas.loading = true
						},
						success(res) {
							editFormRef.value.form.resetFields() //重置表单
						},
						complete() {
							datas.loading = false
						}
					})
				}
			}
		})
	}
	
	//运行初始化
	initData()
</script>
