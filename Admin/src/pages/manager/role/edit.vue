<template>
	<div class="mainbody">
		<dt-location :data="[{title:'系统用户'},{title:'编辑角色'}]"></dt-location>
		<div class="content-box">
			<dt-form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
				<el-tab-pane label="基本信息" name="info">
					<div class="tab-content">
						<el-form-item label="角色类型">
							<el-select v-model="datas.model.roleType" placeholder="请选择...">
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
			</dt-form-box>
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
	import DtFormBox from '../../../components/layout/DtFormBox.vue'
	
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
	// 深度遍历工具
	const walk = (nodes = [], cb) => {
		if (!Array.isArray(nodes)) return;
		nodes.forEach(n => {
			cb && cb(n)
			if (Array.isArray(n.children) && n.children.length) walk(n.children, cb)
		})
	}
	// 让一个节点及其所有后代（含资源）选中/取消
	const setNodeAndDescendants = (nodeData, val) => {
		nodeData.isSelected = !!val
		nodeData._indeterminate = false
		if (Array.isArray(nodeData.resource)) {
			nodeData.resource.forEach(r => r.isSelected = !!val)
		}
		if (Array.isArray(nodeData.children) && nodeData.children.length) {
			nodeData.children.forEach(ch => setNodeAndDescendants(ch, val))
		}
	}
	// 计算某节点的选中聚合状态（含资源与子节点）
	const computeNodeAggregate = (nodeData) => {
		let any = false
		let all = true
		// 资源项
		if (Array.isArray(nodeData.resource) && nodeData.resource.length) {
			const resAny = nodeData.resource.some(r => !!r.isSelected)
			const resAll = nodeData.resource.every(r => !!r.isSelected)
			any = any || resAny
			all = all && resAll
		}
		// 子节点
		if (Array.isArray(nodeData.children) && nodeData.children.length) {
			const childStates = nodeData.children.map(ch => {
				const st = computeNodeAggregate(ch)
				ch.isSelected = st.all
				ch._indeterminate = st.any && !st.all
				return st
			})
			const childAny = childStates.some(st => st.any)
			const childAll = childStates.every(st => st.all)
			any = any || childAny
			all = all && childAll
		} else {
			// 叶子节点若无资源，使用自身 isSelected（兼容接口初始态）
			if (!nodeData.resource || !nodeData.resource.length) {
				any = any || !!nodeData.isSelected
				all = all && !!nodeData.isSelected
			}
		}
		return { any, all }
	}
	// 仅重算当前节点（不级联后代），用于资源变化或子节点变化后回流
	const recalcSelf = (nodeData) => {
		const { any, all } = computeNodeAggregate(nodeData)
		nodeData.isSelected = all
		nodeData._indeterminate = any && !all
	}
	// 从当前 el-tree 节点一路向上重算祖先
	const updateAncestors = (elNode) => {
		let p = elNode && elNode.parent
		while (p) {
			recalcSelf(p.data)
			p = p.parent
		}
	}
	// 节点复选框变化（选父=选全子及资源；取消同理），并回流祖先
	const onNodeCheckChange = (val, elNode, data) => {
		setNodeAndDescendants(data, val)
		updateAncestors(elNode)
		applyFilter() // 可能影响“仅显示已选”的过滤
	}
	// 资源复选框变化，重算当前节点与祖先
	const onResourceChange = (elNode, data) => {
		recalcSelf(data)
		updateAncestors(elNode)
		applyFilter()
	}
	// 全选/全不选
	const toggleAll = (val) => {
		walk(datas.model.navigation, n => setNodeAndDescendants(n, val))
		applyFilter()
	}
	// 展开/收起全部（通过 key 强制重渲染以应用 default-expand-all）
	const toggleExpand = (val) => {
		datas.expandAll = !!val
		datas.treeKey++
	}
	// 初始化/编辑态下的树数据标准化：补齐布尔字段并计算半选
	const normalizeTree = () => {
		walk(datas.model.navigation, n => {
			if (typeof n.isSelected === 'undefined') n.isSelected = false
			if (typeof n._indeterminate === 'undefined') n._indeterminate = false
			if (Array.isArray(n.resource)) {
				n.resource.forEach(r => {
					if (typeof r.isSelected === 'undefined') r.isSelected = false
				})
			}
		})
		// 自底向上做一次聚合，确保初始状态正确
		walk(datas.model.navigation, n => {
			recalcSelf(n)
		})
	}
	// el-tree 过滤：结合关键字与“仅显示已选”
	const filterTreeNode = (value, data, node) => {
		const text = (value || '').toString().trim().toLowerCase()
		// 判断自身是否匹配关键字
		const selfMatch = !text || (data.title && data.title.toLowerCase().includes(text)) ||
			(Array.isArray(data.resource) && data.resource.some(r => (r.title || '').toLowerCase().includes(text)))
		// 判断选择条件
		const selfSelected = !!data.isSelected || (Array.isArray(data.resource) && data.resource.some(r => !!r.isSelected))
		// 若需要仅显示已选，则自身或后代必须有选中
		let passSelected = !datas.showCheckedOnly || selfSelected
		// 如果自身不满足已选条件，看看后代是否满足
		if (!passSelected && node && Array.isArray(node.childNodes)) {
			passSelected = node.childNodes.some(cn => filterTreeNode(value, cn.data, cn))
		}
		// 关键字匹配：自身或后代任一匹配即可
		let passKeyword = selfMatch
		if (!passKeyword && node && Array.isArray(node.childNodes)) {
			passKeyword = node.childNodes.some(cn => filterTreeNode(value, cn.data, cn))
		}
		return passSelected && passKeyword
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
					normalizeTree()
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
					normalizeTree()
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
