<template>
	<div class="loginbody">
		<div class="bg-blur"></div>
		<div class="login-box">
			<el-card>
				<div class="title">EDUA 教学助手</div>
				<el-form ref="loginForm" :model="datas.model" :rules="datas.rules" @submit.native.prevent>
					<el-form-item prop="username">
						<el-input type="text" v-model="datas.model.username" placeholder="请输入账户名" prefix-icon="User"></el-input>
					</el-form-item>
					<el-form-item prop="password">
						<el-input type="password" v-model="datas.model.password" placeholder="请输入密码" prefix-icon="Lock"></el-input>
					</el-form-item>
					<el-form-item prop="codeValue">
						<el-input type="text" v-model="datas.model.codeValue" placeholder="请输入验证码" prefix-icon="Postcard">
							<template #append>
								<el-image @click="toggleCode" class="code" :src="datas.imgSrc" alt="点击切换验证码" />
							</template>
						</el-input>
					</el-form-item>
					<el-form-item>
	                <el-button :loading="datas.btnLoading" type="primary" native-type="submit" @click="submitForm">登 录</el-button>
					</el-form-item>
				</el-form>
				<div class="helper-links">
					<router-link to="/account/register">没有账号？去注册</router-link>
					<router-link to="/account/forgot-password">忘记密码？</router-link>
				</div>
			</el-card>
		</div>
	</div>
</template>

<script setup>
	import { ref,reactive,getCurrentInstance } from 'vue'
	import { useUserStore } from '../../stores/userStore.js'
	
	const { proxy } = getCurrentInstance()
	const userStore  = useUserStore()
	const loginForm = ref(null)
	
	const datas = reactive({
		btnLoading: false,
		imgSrc: '',
		model: {
			username: 'admin',
			password: 'admin888',
			codeKey: null,
			codeValue: null,
		},
		rules: {
			username: [
				{ required: true, message: '请输入登录用户名', trigger: 'blur' },
				{ min: 3, max: 20, message: '长度在 3 到 20 个字符', trigger: 'blur' },
			],
			password: [
				{ required: true, message: '请输入登录密码', trigger: 'blur' },
				{ min: 6, max: 20, message: '长度在 6 到 20 个字符', trigger: 'blur' },
			],
			codeValue: [
				{ required: true, message: '请输入验证码', trigger: 'blur' },
				{ len: 4, message: '请输入 4 位的验证码', trigger: 'blur' },
			],
		},
	})
	//初始化数据
	const initData = () => {
		proxy.$api.request({
			url: '/verifycode',
			success(res) {
				datas.model.codeKey = res.data.key
				datas.imgSrc = res.data.data
			}
		});
	}
	//提交表单
	const submitForm = (formName) => {
		if (!loginForm.value) return
		//表单验证
		loginForm.value.validate((valid) => {
			if (valid) {
				proxy.$api.request({
					method: 'post',
					url: '/auth/login',
					data: datas.model,
					beforeSend() {
						datas.btnLoading = true
					},
					success(res) {
						//保存Token，以及跳转
						let tokenObj = {'accessToken': res.data.accessToken, 'refreshToken': res.data.refreshToken};
						userStore.login(tokenObj);
					},
					complete() {
						datas.btnLoading = false
					}
				})
			} else {
				return false;
			}
		})
	}
	//切换验证码
	const toggleCode = () => {
		initData()
	}
	
	//初始化数据
	initData()
	
</script>

<style lang="scss">
	.loginbody {
		/* 品牌化蓝色渐变背景，无外部图片 */
		min-height: 100vh;
		background: linear-gradient(135deg, #0e73dc 0%, #0f78e5 60%, #0a58b5 100%);
		display: flex;
		align-items: center;
		justify-content: center;
		position: relative;
		text-align: center;
		overflow: hidden;
	}
	.bg-blur {
		position: absolute;
		left: 10%;
		top: 18%;
		width: 360px;
		height: 360px;
		border-radius: 50%;
		filter: blur(140px);
		opacity: 0.5;
		background: #fff;
	}
	
	.login-box {
		/* 居中容器，放大整体尺寸 */
		width: 420px;
		max-width: 92vw;
		opacity: 0.98;

		.el-card__body {
			padding: 28px 28px 6px;
		}
		.title {
			margin: -20px -20px 20px;
			height: 56px;
			line-height: 56px;
			color: #136fbe;
			font-size: 20px;
			font-weight: 600;
			letter-spacing: 0.5px;
			text-shadow: 0 1px #fff;
			background: #f8fbff;
			box-shadow: 0 1px 4px rgba(0,0,0,0.06),0 0 60px rgba(0,0,0,0.01) inset;
			border-bottom: 1px solid #eef3f9;
		}
		.logo {
			margin-bottom: 20px;
			height: 40px;
		}
		.el-input {
			height: 46px;
			font-size: 14px;
		}
		.el-form-item {
			margin-bottom: 16px;
		}
		.el-button {
			display: block;
			width: 100%;
			height: 46px;
			font-size: 15px;
			letter-spacing: 1px;
		}
		.code {
			width: 96px;
			height: 34px;
			vertical-align: middle;
			cursor: pointer;
		}
		.helper-links {
			display: flex;
			justify-content: space-between;
			margin-top: 10px;
			font-size: 13px;
		}
	}
</style>

