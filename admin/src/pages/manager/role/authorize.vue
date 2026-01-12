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
							<div class="tree-border">
								<el-tree
									ref="menuTreeRef"
									:data="datas.menuTree"
									show-checkbox
									node-key="name"
									:props="defaultProps"
									:default-checked-keys="datas.defaultCheckedKeys"
									:check-strictly="datas.checkStrictly"
								>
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
				<el-button plain @click="$common.back()">{{ $t('common.cancel') }}</el-button>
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
		defaultCheckedKeys: [],
		checkStrictly: true, // Initially true to avoid auto-parent-selection issues during load
		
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
			datas.menuTree = menuRes.data
			
			// 3. Load Role Menu Ids
			const roleMenuRes = await ManagerApi.getRoleMenus(datas.id)
			datas.defaultCheckedKeys = roleMenuRes.data
			
			datas.checkStrictly = false // Enable linkage after load
		} catch (e) {
			console.error(e)
		} finally {
			datas.loading = false
		}
	}
	
	// 提交
	const submitForm = async () => {
		datas.loading = true
		try {
			// Get checked keys
			const checkedKeys = menuTreeRef.value.getCheckedKeys()
			const halfCheckedKeys = menuTreeRef.value.getHalfCheckedKeys()
			const finalKeys = [...checkedKeys, ...halfCheckedKeys]
			
			datas.model.roleId = datas.id
			datas.model.menuIds = finalKeys
			
			await ManagerApi.saveRoleAuthorize(datas.model)
			proxy.$common.message(t('common.tips.saveSuccess'))
			proxy.$common.back()
		} catch (e) {
			// Error handled by interceptor usually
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
.tree-border {
	border: 1px solid #dcdfe6;
	border-radius: 4px;
	padding: 10px;
	min-height: 500px;
	overflow-y: auto;
}
</style>