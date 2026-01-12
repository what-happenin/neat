<template>
	<div class="dialog-box">
		<el-dialog
			:title="dialogTitle"
			v-model="dialogVisible"
			width="600px"
			append-to-body
			destroy-on-close
			@closed="handleClosed"
		>
			<form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
				<el-tab-pane :label="$t('manager.role.basicInfo')" name="info">
					<div class="tab-content">
						<el-form-item prop="name" :label="$t('manager.role.name')">
							<el-input v-model="datas.model.name" :placeholder="$t('manager.role.namePlaceholder')" :disabled="datas.model.isSystem===1"></el-input>
						</el-form-item>
						<el-form-item prop="title" :label="$t('manager.role.displayName')">
							<el-input v-model="datas.model.title" :placeholder="$t('manager.role.displayNamePlaceholder')" :disabled="datas.model.isSystem===1"></el-input>
						</el-form-item>
						<el-form-item prop="sortOrder" :label="$t('manager.role.sortOrder')">
							<el-input-number v-model="datas.model.sortOrder" :min="0" :max="9999"></el-input-number>
						</el-form-item>
						<el-form-item prop="isActive" :label="$t('manager.role.isActive')">
							<el-switch v-model="datas.model.isActive"></el-switch>
						</el-form-item>
						<el-form-item prop="description" :label="$t('manager.role.description')">
							<el-input type="textarea" v-model="datas.model.description" :rows="3" :placeholder="$t('manager.role.descriptionPlaceholder')"></el-input>
						</el-form-item>
					</div>
				</el-tab-pane>
			</form-box>
			<template #footer>
				<div class="dialog-footer">
					<el-button @click="closeDialog">{{ $t('common.cancel') }}</el-button>
					<el-button type="primary" :loading="datas.loading" @click="submitForm">{{ $t('common.save') }}</el-button>
				</div>
			</template>
		</el-dialog>
	</div>
</template>

<script setup>
	import { ref,reactive,getCurrentInstance,onMounted,computed,watch,nextTick } from "vue"
	import FormBox from '@/components/layout/FormBox.vue'
	import { ManagerApi } from '@/api/manager.js'
	import { useI18n } from 'vue-i18n'
	
	//获取全局属性
	const { proxy } = getCurrentInstance()
	const { t } = useI18n()
	const editFormRef = ref(null)

	const props = defineProps({
		modelValue: { type: Boolean, default: false },
		id: { type: Number, default: 0 }
	})
	const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
	
	//定义页面属性
	const datas = reactive({
		loading: false,
		model: {
			name: '',
			title: '',
			sortOrder: 99,
			isActive: true,
			description: '',
			isSystem: 0
		},
		rules: computed(() => ({
			name: [{ required: true, message: t('manager.role.tips.inputName'), trigger: 'blur' }],
			title: [{ required: true, message: t('manager.role.tips.inputDisplayName'), trigger: 'blur' }]
		}))
	})

	const dialogVisible = computed({
		get: () => props.modelValue,
		set: (val) => emits('update:modelValue', val)
	})

	const dialogTitle = computed(() => props.id > 0 ? t('manager.role.editTitle') : t('manager.role.title'))

	// Watch for dialog open to init data
	watch(() => props.modelValue, (val) => {
		if (val) {
			initData()
		}
	})
	
	//初始化
	const initData = async () => {
		// Reset model
		datas.model = {
			name: '',
			title: '',
			sortOrder: 99,
			isActive: true,
			description: '',
			isSystem: 0
		}
		
		if (props.id > 0) {
			datas.loading = true
			try {
				const res = await ManagerApi.getRole(props.id)
				Object.assign(datas.model, res.data)
			} finally {
				datas.loading = false
			}
		}
	}
	
	const closeDialog = () => {
		dialogVisible.value = false
		emits('closed')
	}

	const handleClosed = () => {
		emits('closed')
	}
	
	//提交表单
	const submitForm = () => {
		editFormRef.value.form.validate(async (valid) => {
			if (!valid) return
			
			datas.loading = true
			try {
				if (props.id > 0) {
					await ManagerApi.updateRole(props.id, datas.model)
					proxy.$message.success(t('manager.role.tips.saveSuccess'))
				} else {
					await ManagerApi.createRole(datas.model)
					proxy.$message.success(t('manager.role.tips.addSuccess'))
				}
				emits('saved')
				nextTick(() => {
					closeDialog()
				})
			} finally {
				datas.loading = false
			}
		})
	}
</script>
<style scoped>
</style>