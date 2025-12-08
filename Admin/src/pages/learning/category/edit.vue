<template>
	<div class="mainbody">
		<dt-location :data="[{title:'教学管理'},{title:'编辑分类'}]"></dt-location>
		
		<div class="content-box">
			<dt-form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
				<el-tab-pane label="基本信息" name="info">
					<div class="tab-content">
						<div class="form-wrapper">
							<el-form-item prop="parentId" label="所属父类">
								<dt-dropdown-select v-model="datas.model.parentId" :data="datas.parentList" :props-options="{label:'name'}" :disabled-id="datas.model.id" placeholder="请选择"></dt-dropdown-select>
							</el-form-item>
							<el-row :gutter="20">
								<el-col :span="12">
									<el-form-item prop="name" label="分类名称">
										<el-input v-model="datas.model.name" placeholder="必填，100字符内"></el-input>
									</el-form-item>
								</el-col>
								<el-col :span="12">
									<el-form-item prop="code" label="分类编码">
										<el-input v-model="datas.model.code" placeholder="50个字符内"></el-input>
									</el-form-item>
								</el-col>
							</el-row>
							<el-row :gutter="20">
								<el-col :span="12">
									<el-form-item prop="sortOrder" label="排序数字">
										<el-input type="number" v-model="datas.model.sortOrder" placeholder="数字越小越排前"></el-input>
									</el-form-item>
								</el-col>
								<el-col :span="12">
									<el-form-item label="是否启用">
										<el-switch v-model="datas.model.enable"></el-switch>
									</el-form-item>
								</el-col>
							</el-row>
							<el-form-item label="分类描述">
								<el-input type="textarea" v-model="datas.model.description" placeholder="500个字符内" :rows="4"></el-input>
							</el-form-item>
							<el-form-item label="创建时间" v-if="datas.model.id>0">
								<div class="create-info">
									<span class="create-time">{{ datas.model.createdTime }}</span>
								</div>
							</el-form-item>
						</div>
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
	import DtFormBox from '@/components/layout/DtFormBox.vue'
	import DtDropdownSelect from '@/components/control/DtDropdownSelect.vue'
	
	//获取全局属性
	const { proxy } = getCurrentInstance()
	const editFormRef = ref(null)
	
	//接收props传值
	const props = defineProps({
		id: {
			type: Number,
			default: 0
		}
	})
	
	//定义页面属性
	const datas = reactive({
		loading: false,
		parentList: [], //父类别列表
		model: {
			id: props.id,
			parentId: null,
			name: '',
			code: '',
			description: '',
			sortOrder: 100,
			enable: true,
		},
		rules: {
			name: [
				{ required: true, message: '请输入分类名称', trigger: 'blur' },
			],
			code: [
				{ max: 50, message: '分类编码不可超出50字符', trigger: 'blur' },
			],
			sortOrder: [
				{ required: true, message: '请输入排序数字', trigger: 'blur' },
				{ pattern: /^[+]{0,1}(\d+)$/, message: '只能为正整数', trigger: 'blur' },
			],
		},
	})
	
	//初始化数据
	const initData = async() => {
		let parentId = proxy.$route.query.parentId //获取父ID
		//修改时赋值
		if (props.id) {
			await proxy.$api.request({
				url: `/admin/learning/category/${props.id}`,
				loading: true,
				success(res) {
					datas.model = res.data
				}
			})
		} else if (parentId) {
			datas.model.parentId = parseInt(parentId)
		}
		
		//加载父类列表
		await proxy.$api.request({
			url: `/admin/learning/category`,
			success(res) {
				datas.parentList = res.data
			}
		})
	}
	//提交表单
	const submitForm = () => {
		//调用组件验证表单
		editFormRef.value.form.validate((valid) => {
			if(valid) {
				//如果是数组则取最后一个值
				if (Array.isArray(datas.model.parentId)) {
					datas.model.parentId = datas.model.parentId[datas.model.parentId.length - 1]
				}
				//Id大于0则修改，否则添加
				if (datas.model.id > 0) {
					proxy.$api.request({
						method: 'put',
						url: `/admin/learning/category/${datas.model.id}`,
						data: datas.model,
						successMsg: '修改分类已成功',
						beforeSend() {
							datas.loading = true
						},
						success(res) {
							proxy.$common.linkUrl('/learning/category/list') //跳转加列表页
						},
						complete() {
							datas.loading = false
						}
					})
				} else {
					proxy.$api.request({
						method: 'post',
						url: `/admin/learning/category`,
						data: datas.model,
						successMsg: '新增分类已成功',
						beforeSend() {
							datas.loading = true
						},
						success(res) {
								proxy.$common.linkUrl('/learning/category/list') //跳转加列表页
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

<style scoped>
.tab-content {
  padding: 0 20px;
}

.form-wrapper {
  width: 60%;
  margin: 0; /* 靠左显示 */
  padding: 20px 0;
}

.footer-box .footer-btn {
  width: 60%;
  display: flex;
  justify-content: center; /* 按钮居中 */
}

.create-info .create-time {
	color: #909399;
	font-size: 14px;
}
</style>
