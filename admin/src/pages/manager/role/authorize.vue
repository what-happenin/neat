<template>
	<div class="mainbody">
		<location-bar :data="[{title:$t('manager.moduleName')},{title:$t('manager.role.title'), url:'/manager/role/list'},{title:$t('manager.role.authorizeTitle')}]"></location-bar>
		<div class="content-box">
			<form-box ref="formRef" v-model="datas.model" :rules="datas.rules" activeName="permission">
				<el-tab-pane :label="$t('manager.role.menuPermission')" name="permission">
					<div class="tab-content">
						<el-form-item :label="$t('manager.role.displayName')">
							<el-input v-model="datas.roleName" disabled></el-input>
						</el-form-item>
						
						<el-form-item prop="dataScope" :label="$t('manager.role.dataScope')">
							<el-select v-model="datas.model.dataScope" :placeholder="$t('manager.role.tips.selectDataScope')">
								<el-option v-for="item in datas.dataScopeOptions" :key="item.value" :label="item.label" :value="item.value" />
							</el-select>
						</el-form-item>
						
						<el-form-item :label="$t('manager.role.menuPermission')">
							<div class="tree-toolbar">
								<el-button-group size="small">
									<el-button plain @click="handleSelectAll">{{ $t('common.selectAll') }}</el-button>
									<el-button plain @click="handleUnselectAll">{{ $t('common.unselectAll') }}</el-button>
								</el-button-group>
								<el-button-group size="small" style="margin-left: 10px;">
									<el-button plain @click="handleExpandAll">{{ $t('common.expandAll') }}</el-button>
									<el-button plain @click="handleCollapseAll">{{ $t('common.collapseAll') }}</el-button>
								</el-button-group>
							</div>
							<div class="tree-border">
								<el-tree
									ref="menuTreeRef"
									:data="datas.menuTree"
									node-key="id"
									:props="defaultProps"
									:expand-on-click-node="false"
									:default-expand-all="false"
									class="permission-tree"
								>
									<template #default="{ node, data }">
										<div class="custom-tree-node">
											<!-- 菜单本身的 Checkbox -->
											<div class="node-label">
												<el-checkbox 
													v-model="data.isSelected" 
													:indeterminate="data._indeterminate"
													@change="(val) => handleMenuCheck(val, node, data)"
													@click.stop
												>
													{{ node.label }}
												</el-checkbox>
											</div>
											
											<!-- 权限资源列表 (横向排列) -->
											<div class="node-resources" v-if="data.resource && data.resource.length > 0">
												<el-checkbox 
													v-for="res in data.resource" 
													:key="res.name"
													v-model="res.isSelected"
													:label="res.title"
													@change="(val) => handleResourceCheck(val, node, data)"
													@click.stop
												/>
											</div>
										</div>
									</template>
								</el-tree>
							</div>
						</el-form-item>
					</div>
				</el-tab-pane>
			</form-box>
		</div>
		
		<div class="footer-box">
			<div class="footer-btn">
				<el-button type="primary" :loading="datas.loading" @click="submitForm">{{ $t('common.save') }}</el-button>
				<el-button plain @click="$common.back()">{{ $t('common.back') }}</el-button>
			</div>
		</div>
	</div>
</template>

<script setup>
	import { ref, reactive, getCurrentInstance, onMounted, computed } from "vue"
	import FormBox from '@/components/layout/FormBox.vue'
	import { ManagerApi } from '@/api/manager.js'
	import { useRoute } from "vue-router"
	import { useI18n } from 'vue-i18n'
	import * as TreeUtils from '@/utils/treeUtils.js'
	
	// 获取全局属性
	const { proxy } = getCurrentInstance()
	const { t } = useI18n()
	const route = useRoute()
	const menuTreeRef = ref(null)
	const formRef = ref(null)
	
	const defaultProps = {
		children: 'children',
		label: 'title'
	}
	
	// 定义页面属性
	const datas = reactive({
		loading: false,
		id: route.params.id || 0,
		roleName: '',
		model: {
			roleId: 0,
			dataScope: 1, // Default Self
			menuIds: []
		},
		menuTree: [],
		
		dataScopeOptions: computed(() => [
			{ value: 1, label: t('manager.role.dataScopes.all') },
			{ value: 2, label: t('manager.role.dataScopes.custom') },
			{ value: 3, label: t('manager.role.dataScopes.dept') },
			{ value: 4, label: t('manager.role.dataScopes.deptAndChild') },
			{ value: 5, label: t('manager.role.dataScopes.self') }
		]),
		
		rules: computed(() => ({
			dataScope: [{ required: true, message: t('manager.role.tips.selectDataScope'), trigger: 'change' }]
		}))
	})
	
	// 初始化
	const initData = async () => {
		datas.loading = true
		try {
			// 1. Load Role Info (to get name)
			const roleRes = await ManagerApi.getRole(datas.id)
			datas.roleName = roleRes.data.title
			datas.model.dataScope = roleRes.data.dataScope
			
			// 2. Load Menu Tree
			const menuRes = await ManagerApi.getMenuTree()
			const rawTree = menuRes.data || []
			
			// 3. Load Role Authorize Info (Menu Ids)
			const authRes = await ManagerApi.getAuthorize(datas.id)
			// authRes.data = { roleId, dataScope, menuIds: ["Controller.Action", ...] }
			const authorizedPerms = new Set(authRes.data.menuIds || [])
			
			// 4. 初始化树状态：根据 authorizedPerms 设置 isSelected
			// 先遍历一遍设置初始状态
			TreeUtils.walk(rawTree, node => {
				// 菜单本身通常没有直接对应的权限ID，主要是 Resource
				// 但如果 Resource 包含在权限列表中，将其设为选中
				if (node.resource && node.resource.length) {
					node.resource.forEach(res => {
						const permId = `${node.controller}.${res.name}`
						if (authorizedPerms.has(permId)) {
							res.isSelected = true
						} else {
							res.isSelected = false
						}
					})
				}
				// 菜单节点自身的 isSelected 先置为 false，依靠 normalizeTree 自底向上聚合
				node.isSelected = false 
			})

			// 5. 归一化树：计算聚合状态 (isSelected / _indeterminate)
			TreeUtils.normalizeTree(rawTree)
			
			datas.menuTree = rawTree
			
		} catch (e) {
			console.error(e)
		} finally {
			datas.loading = false
		}
	}
	
	// 向上更新父节点状态
	const updateParentState = (node) => {
		let p = node.parent
		while (p && p.level > 0) {
			TreeUtils.recalcSelf(p.data)
			p = p.parent
		}
	}

	// 菜单 Checkbox 变更
	const handleMenuCheck = (val, node, data) => {
		// 级联设置所有子孙和资源
		TreeUtils.setNodeAndDescendants(data, val)
		// 向上更新父级
		updateParentState(node)
	}

	// 资源 Checkbox 变更
	const handleResourceCheck = (val, node, data) => {
		// 重新计算当前菜单节点的聚合状态
		TreeUtils.recalcSelf(data)
		// 向上更新父级
		updateParentState(node)
	}

	// 全选/全不选
	const handleSelectAll = () => {
		datas.menuTree.forEach(node => TreeUtils.setNodeAndDescendants(node, true))
	}
	const handleUnselectAll = () => {
		datas.menuTree.forEach(node => TreeUtils.setNodeAndDescendants(node, false))
	}

	// 展开/收起
	const handleExpandAll = () => {
		const nodesMap = menuTreeRef.value.store.nodesMap
		for (let key in nodesMap) {
			nodesMap[key].expanded = true
		}
	}
	const handleCollapseAll = () => {
		const nodesMap = menuTreeRef.value.store.nodesMap
		for (let key in nodesMap) {
			nodesMap[key].expanded = false
		}
	}
	
	// 提交
	const submitForm = async () => {
		datas.loading = true
		try {
			const selectedPerms = []
			
			// 遍历整棵树收集选中的资源
			TreeUtils.walk(datas.menuTree, node => {
				if (node.resource && node.resource.length) {
					node.resource.forEach(res => {
						if (res.isSelected) {
							// 构造后端需要的 Controller.Action 格式
							selectedPerms.push(`${node.controller}.${res.name}`)
						}
					})
				}
			})
			
			datas.model.roleId = datas.id
			datas.model.menuIds = selectedPerms
			
			await ManagerApi.saveAuthorize(datas.id, datas.model)
			proxy.$message.success(t('common.tips.saveSuccess'))
			//proxy.$common.back()
		} catch (e) {
			// Error handled by interceptor usually
			console.error(e)
		} finally {
			datas.loading = false
		}
	}
	
	onMounted(() => {
		if (datas.id > 0) {
			initData()
		}
	})
</script>

<style scoped>
.tree-toolbar {
	margin-bottom: 10px;
}
.tree-border {
	border: 1px solid #dcdfe6;
	border-radius: 4px;
	padding: 10px;
	min-height: 500px;
	max-height: 70vh;
	overflow-y: auto;
	width: 100%; /* 确保占满容器宽度 */
}

/* 自定义节点布局 */
.custom-tree-node {
	display: flex;
	align-items: center;
	width: 100%; /* 占满行宽 */
	padding-right: 10px;
}

.node-label {
	min-width: 150px; /* 给菜单名称留出固定/最小宽度，保持对齐 */
	margin-right: 20px;
}

.node-resources {
	flex: 1; /* 占据剩余空间 */
	display: flex;
	flex-wrap: wrap; /* 超出换行 */
	gap: 15px; /* 按钮间距 */
}

/* 调整 el-tree 默认样式以适应自定义内容 */
:deep(.el-tree-node__content) {
	height: auto; /* 允许高度自适应（当资源换行时） */
	padding: 5px 0; /* 增加上下内边距 */
	align-items: flex-start; /* 顶部对齐，防止多行时菜单名跑偏 */
}

/* 修复 expand icon 位置，使其在多行时依然对齐顶部 */
:deep(.el-tree-node__expand-icon) {
	padding: 6px 6px 0 6px; /* 微调 expand icon 位置，减少顶部padding */
	color: #909399;
}
:deep(.el-tree-node__expand-icon.is-leaf) {
	color: transparent;
	cursor: default;
}
</style>