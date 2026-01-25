<script setup>
// 接收props传值
const props = defineProps({
  // 标题
  title: {
    type: String,
    default: '登录',
  },
  // 成功后是否跳转
  redirect: {
    type: Boolean,
    default: () => {
      return true
    },
  },
})
// 通知父组件响应
const emit = defineEmits(['change'])
const route = useRoute()
const tokenObj = useToken()
const loginFormRef = ref(null)
const phoneFormRef = ref(null)
// 获取当前站点信息
const siteConfig = await useSite('site')
// 声明变量
const datas = reactive({
  activeName: 'name',
  btnLoading: false,
  imgSrc: '',
  timer: 0, // 计时器
  oauthList: [],
  loginForm: {
    userName: 'test',
    password: 'test888',
    codeKey: null,
    codeValue: null,
  },
  phoneForm: {
    phone: null,
    codeKey: null,
    codeValue: null,
  },
  rules: {
    userName: [
      { required: true, message: '请输入登录用户名', trigger: 'blur' },
      { min: 3, max: 20, message: '长度在 3 到 20 个字符', trigger: 'blur' },
    ],
    password: [
      { required: true, message: '请输入登录密码', trigger: 'blur' },
      { min: 6, max: 20, message: '长度在 6 到 20 个字符', trigger: 'blur' },
    ],
    phone: [
      { required: true, message: '请输入手机号码', trigger: 'blur' },
      { pattern: /^1[3-9]\d{9}$/, message: '手机号码格式不正确', trigger: 'blur' },
    ],
    codeValue: [
      { required: true, message: '请输入验证码', trigger: 'blur' },
      { min: 4, max: 8, message: '请输入 4 到 8 位的验证码', trigger: 'blur' },
    ],
  },
})

// 初始化数据
function initData() {
  // 验证码
  useHttp({
    url: '/verifycode',
    success(res) {
      datas.loginForm.codeKey = res.data.key
      datas.imgSrc = res.data.data
    },
  })
  // 授权登录
  useHttp({
    url: `/client/site/oauth/view/0?siteId=${siteConfig.id}&types=web`,
    success(res) {
      datas.oauthList = res.data
    },
  })
}
// 提交表单
function submitForm() {
  let formObj = null
  let model = null
  let sendUrl = null
  // 判断普通或验证码登录
  if (datas.activeName === 'name') {
    formObj = loginFormRef.value
    model = datas.loginForm
    sendUrl = '/auth/login'
  }
  else {
    formObj = phoneFormRef.value
    model = datas.phoneForm
    sendUrl = '/auth/login/phone'
  }
  // 表单验证
  formObj.validate((valid) => {
    if (valid) {
      useHttp({
        method: 'post',
        url: sendUrl,
        data: model,
        beforeSend() {
          datas.btnLoading = true
        },
        success(res) {
          console.log('=== Login Debug Info ===')
          console.log('1. Full Response:', res)
          console.log('2. res.data:', res.data)
          const tokenData = res.data?.data || res.data || {}
          console.log('3. Resolved TokenData:', tokenData)
          
          const accessToken = tokenData.accessToken || tokenData.AccessToken
          const refreshToken = tokenData.refreshToken || tokenData.RefreshToken
          console.log('4. Extracted AccessToken:', accessToken)
          console.log('5. Extracted RefreshToken:', refreshToken)
          
          tokenObj.set(accessToken, refreshToken)
          console.log('6. Token set to cookie')

          if (props.redirect) {
            console.log('7. Preparing to redirect...')
            // 使用 nextTick 确保 Cookie 写入完成后再跳转
            nextTick(async () => {
              console.log('8. Inside nextTick')
              if (route.query.url) {
                console.log('9. Redirecting to query url:', route.query.url)
                await navigateTo(decodeURIComponent(route.query.url))
              }
              else {
                console.log('9. Redirecting to /account')
                await navigateTo('/account')
              }
              console.log('10. Navigation called')
            })
          }
          else {
            // 通知回调
            emit('change')
          }
        },
        complete() {
          datas.btnLoading = false
        },
      })
    }
    else {
      return false
    }
  })
}
// 切换Tab事件
function handleTabChange() {
  // 清除其它表单验证
  if (datas.activeName === 'name') {
    phoneFormRef.value.clearValidate()
  }
  else {
    loginFormRef.value.clearValidate()
  }
}
// 获取手机验证码
function sendPhoneCode() {
  if (!/^1[3-9]\d{9}$/.test(datas.phoneForm.phone)) {
    ElMessage({
      message: '提示，请输入正确的手机号码',
      type: 'warning',
    })
    return
  }
  // 发送短信
  useHttp({
    url: `/verifycode/mobile/${datas.phoneForm.phone}`,
    success(res) {
      datas.timer = 120 // 设置120秒
      countDown() // 开始倒计时
      datas.phoneForm.codeKey = res.data.codeKey
    },
  })
}
// 获取验证码计时器
function countDown() {
  if (datas.timer > 0) {
    datas.timer--
    setTimeout(() => {
      countDown()
    }, 1000)
  }
}
// 跳转授权登录
function redirectUrl(provider) {
  const href = `${window.location.protocol}//${window.location.host}/account/login?provider=${provider}`
  const uri = encodeURIComponent(href)
  // 发送请求
  useHttp({
    url: `/oauth/redirect?siteId=${siteConfig.id}&provider=${provider}&redirectUri=${uri}`,
    success(res) {
      navigateTo(res.data)
    },
  })
}
// 授权登录
function submitOAuth(provider, code) {
  const href = `${window.location.protocol}//${window.location.host}/account/login?provider=${provider}`
  const uri = encodeURIComponent(href)
  // 发送请求
  useHttp({
    url: `/oauth/login`,
    method: 'post',
    loading: true,
    data: {
      siteId: siteConfig.id,
      provider,
      code,
      redirectUri: uri,
    },
    success(res) {
      const tokenData = res.data?.data || res.data || {}
      const accessToken = tokenData.accessToken || tokenData.AccessToken
      const refreshToken = tokenData.refreshToken || tokenData.RefreshToken
      tokenObj.set(accessToken, refreshToken)
      if (props.redirect) {
        if (route.query.url) {
          navigateTo(route.query.url)
        }
        else {
          navigateTo('/account')
        }
      }
      else {
        // 通知回调
        emit('change')
      }
    },
  })
}

// 初始化数据
initData()
</script>

<template>
  <div class="login-box">
    <div class="head-box">
      <h3>{{ props.title }}</h3>
      <NuxtLink :to="{ path: '/account/register', query: route.query }">
        没有账号？立即注册
        <i class="iconfont icon-arrow-right" />
      </NuxtLink>
    </div>
    <el-tabs v-model="datas.activeName" @tab-change="handleTabChange">
      <el-tab-pane label="密码登录" name="name">
        <el-form ref="loginFormRef" :model="datas.loginForm" :rules="datas.rules" @submit.prevent>
          <el-form-item prop="userName" class="input-box">
            <el-input v-model="datas.loginForm.userName" type="text" placeholder="请输入账户名" :prefix-icon="ElIconUser" />
          </el-form-item>
          <el-form-item prop="password" class="input-box">
            <el-input v-model="datas.loginForm.password" type="password" placeholder="请输入密码" :prefix-icon="ElIconLock" />
          </el-form-item>
          <el-form-item prop="codeValue" class="input-box">
            <el-input v-model="datas.loginForm.codeValue" type="text" placeholder="请输入验证码" :prefix-icon="ElIconCellphone">
              <template #append>
                <el-image class="code" :src="datas.imgSrc" alt="点击切换验证码" @click="initData" />
              </template>
            </el-input>
          </el-form-item>
          <div class="foot-box">
            <NuxtLink to="/account/repassword">
              忘记密码？立即找回
            </NuxtLink>
          </div>
          <el-form-item class="button-box">
            <el-button type="primary" native-type="submit" :loading="datas.btnLoading" @click="submitForm">
              点击登录
            </el-button>
          </el-form-item>
        </el-form>
      </el-tab-pane>
      <el-tab-pane label="验证码登录" name="mobile">
        <el-form ref="phoneFormRef" :model="datas.phoneForm" :rules="datas.rules" @submit.prevent>
          <el-form-item prop="phone" class="input-box">
            <el-input v-model="datas.phoneForm.phone" type="text" placeholder="请输入手机号码" :prefix-icon="ElIconUser" />
          </el-form-item>
          <el-form-item prop="codeValue" class="input-box">
            <el-input v-model="datas.phoneForm.codeValue" type="text" placeholder="请输入手机验证码" :prefix-icon="ElIconCellphone">
              <template #append>
                <el-button v-if="datas.timer > 0">
                  重新获取({{ datas.timer }}s)
                </el-button>
                <el-button v-else @click="sendPhoneCode">
                  获取验证码
                </el-button>
              </template>
            </el-input>
          </el-form-item>
          <div class="foot-box">
            <NuxtLink to="/account/repassword">
              忘记密码？立即找回
            </NuxtLink>
          </div>
          <el-form-item class="button-box">
            <el-button type="primary" native-type="submit" :loading="datas.btnLoading" @click="submitForm">
              点击登录
            </el-button>
          </el-form-item>
        </el-form>
      </el-tab-pane>
    </el-tabs>
    <template v-if="datas.oauthList.length > 0">
      <div class="line-box">
        社交账号登录
      </div>
      <div class="oauth-box">
        <a v-for="(item, index) in datas.oauthList" :key="index" @click="redirectUrl(item.provider)">
          <img :src="common.loadFile(item.imgUrl)">
        </a>
      </div>
    </template>
  </div>
</template>

<style lang="scss" scoped>
// 复用原有 .login-box 逻辑，但去除固定定位和阴影（在分栏模式下）
.login-box {
	width: 100%;
	max-width: 420px; // PC端最大宽度
	margin: 0 auto;
	padding: 0;
	background: transparent;
	border-radius: 0;
	box-shadow: none; // PC端分栏布局下移除卡片阴影，更简洁

	:deep(.el-tabs__header) {
		margin: 0 0 25px 0;
		.el-tabs__item {
			font-size: 16px;
			height: 44px;
			line-height: 44px;
		}
	}

	.head-box {
		display: flex;
		justify-content: space-between;
		align-items: flex-end; // 对齐底部
		padding-bottom: 30px;

		h3 {
			margin-bottom: 0;
			font-size: 2rem;
			font-weight: 600;
			color: var(--text-color);
			line-height: 1.2;
		}

		a {
			color: var(--primary-color);
			font-size: 0.95rem;
			text-decoration: none;
			transition: all 0.3s;

			&:hover {
				opacity: 0.8;
				transform: translateX(2px);
			}

			i {
				font-size: 0.9rem;
				margin-left: 2px;
			}
		}
	}

	.input-box {
		margin-bottom: 24px;

		// 修复 Focus 状态下边框消失的问题
		// 提高权重，确保覆盖默认样式
		:deep(.el-input) {
			&.is-focus {
				.el-input__wrapper {
					box-shadow: 0 0 0 1px var(--primary-color) inset, 0 0 0 3px rgba(var(--primary-color-rgb), 0.1) inset !important;
				}
			}
		}

		:deep(.el-input__wrapper) {
			padding: 1px 11px;
			box-shadow: 0 0 0 1px #dcdfe6 inset;
			transition: all 0.3s cubic-bezier(0.645, 0.045, 0.355, 1);

			&:hover {
				box-shadow: 0 0 0 1px #c0c4cc inset;
			}

			&.is-focus {
				// 强化 Focus 状态，使用双层阴影 (内圈主色，外圈扩散)
				box-shadow: 0 0 0 1px var(--primary-color) inset, 0 0 0 3px rgba(var(--primary-color-rgb), 0.1) inset !important;
			}
		}

		:deep(.el-input__inner) {
			height: 40px; // 增加输入框高度
			// 确保 focus 时 outline 不会干扰，且不隐藏 wrapper 的阴影
			&:focus {
				outline: none;
				border: none;
			}
		}

		:deep(.el-icon) {
			font-size: 18px;
		}
	}

	.foot-box {
		display: flex;
		justify-content: space-between;
		align-items: center;
		margin-top: -5px;
		margin-bottom: 20px;

		a {
			color: var(--muted-color);
			font-size: 0.87rem;
			cursor: pointer;
			&:hover {
				color: var(--primary-color);
			}
		}
	}

	.button-box {
		margin: 30px 0 0;
		:deep(.el-button) {
			width: 100%;
			height: 44px; // PC端按钮也加大
			font-size: 16px;
			border-radius: 4px;
			font-weight: 500;
			box-shadow: 0 4px 12px rgba(var(--primary-color-rgb), 0.2); // 增加阴影
			transition: all 0.3s;

			&:hover {
				transform: translateY(-1px);
				box-shadow: 0 6px 16px rgba(var(--primary-color-rgb), 0.3);
			}
		}
	}

	.code {
		display: flex;
		justify-content: center;
		align-items: center;
		cursor: pointer;
		height: 38px;
		img, :deep(.el-image) {
			height: 100%;
			border-radius: 0 4px 4px 0;
		}
	}

	.line-box {
		display: flex;
		justify-content: center;
		padding: 30px 0 20px 0;
		align-items: center;
		text-align: center;
		color: var(--muted-3-color);
		font-size: .85rem;

		&:before, &:after {
			content: '';
			background: #eee;
			max-width: 20%;
			height: 1px;
			margin: 0 1em;
			flex: 1;
		}
	}

	.oauth-box {
		display: flex;
		justify-content: center;
		align-items: center;
		gap: 20px;

		a {
			display: flex;
			justify-content: center;
			align-items: center;
			width: 40px;
			height: 40px;
			border-radius: 50%;
			background: #f5f7fa;
			cursor: pointer;
			transition: all 0.3s;

			&:hover {
				background: #ecf5ff;
				transform: scale(1.1);

				img {
					transform: scale(1.1);
				}
			}

			img {
				width: 20px;
				height: 20px;
				transition: transform 0.3s;
			}
		}
	}
}

// 移动端卡片样式
@include respond-to('tablet') {
	.login-box {
		background: #fff;
		padding: 30px 20px;
		border-radius: 12px;
		box-shadow: 0 4px 20px rgba(0, 0, 0, 0.05) !important; // 强制显示阴影
		width: 100%;

		.head-box {
			h3 {
				font-size: 1.75rem; // 移动端标题稍小
			}
		}

		.button-box :deep(.el-button) {
			height: 42px;
			font-size: 15px;
		}
	}
}
</style>
