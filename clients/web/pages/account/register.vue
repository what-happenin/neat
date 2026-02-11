<script setup>
// 不使用布局
definePageMeta({ layout: false })

// 获取当前站点信息
const siteConfig = await useSite('site')
// 页面SEO设置
useSeoMeta({
  title: `用户注册 - ${siteConfig.seoTitle}`,
  description: siteConfig.seoDescription,
})
</script>

<template>
  <div class="login-page-container">
    <div class="login-brand-side hidden-xs-only">
      <common-login-brand />
    </div>
    <div class="login-form-side">
      <NuxtLink to="/" class="top-home-link">
        <i class="iconfont icon-home" /> 返回首页
      </NuxtLink>
      <div class="mobile-header hidden-sm-and-up">
        <i class="iconfont icon-shujuhuitong" />
        <span>简序 · Neat</span>
      </div>
      <common-page-register title="注册" />
      <div class="login-footer-copyright">
        <p>© 2024 简序 · Neat. All rights reserved.</p>
      </div>
    </div>
  </div>
</template>

<style lang="scss" scoped>
/* =========================================
   登录/注册页布局样式
   从 _login.scss 迁移 (Scoped)
   ========================================= */
.login-page-container {
	display: flex;
	width: 100%;
	min-height: 100vh;
	background: #fff;
	overflow-x: hidden;

	// 左侧品牌区 (仅PC显示)
	.login-brand-side {
		width: 55%;
		background: #f0f2f5;
		position: relative;
	}

	// 右侧表单区
	.login-form-side {
		flex: 1;
		display: flex;
		flex-direction: column;
		justify-content: center;
		align-items: center;
		position: relative;
		padding: 2rem;
		background: #fff;
	}

	// 底部版权
	.login-footer-copyright {
		position: absolute;
		bottom: 20px;
		text-align: center;
		width: 100%;
		p {
			color: #999;
			font-size: 12px;
		}
	}

	// 右上角返回首页链接
	.top-home-link {
		position: absolute;
		top: 20px;
		right: 30px;
		z-index: 10;
		font-size: 14px;
		color: #909399;
		text-decoration: none;
		display: flex;
		align-items: center;
		transition: all 0.3s;

		i { margin-right: 4px; font-size: 14px; }

		&:hover {
			color: var(--primary-color);
			transform: translateX(-3px);
		}
	}

	// 移动端顶部Logo (仅移动端显示)
	.mobile-header {
		text-align: center;
		margin-bottom: 30px;
		animation: fadeIn 0.8s ease-out;

		i {
			font-size: 36px;
			color: var(--primary-color);
			vertical-align: middle;
			margin-right: 10px;
		}

		span {
			font-size: 26px;
			font-weight: 800;
			color: #303133;
			vertical-align: middle;
			letter-spacing: 1px;
		}
	}
}

// 动画定义
@keyframes fadeIn {
	from { opacity: 0; transform: translateY(10px); }
	to { opacity: 1; transform: translateY(0); }
}

@include respond-to('tablet') {
	.login-page-container {
		background: linear-gradient(135deg, #eef2f8 0%, #d4dbe9 100%);

		.login-brand-side {
			display: none; // 确保移动端隐藏
		}

		.login-form-side {
			padding: 1.5rem;
			justify-content: center;
			background: transparent !important; // 关键修复：背景透明，透出容器渐变
			min-height: 100vh;
			box-shadow: none;
		}

		.login-footer-copyright {
			bottom: 15px;
			p {
				font-size: 11px;
				opacity: 0.6;
			}
		}
	}
}
</style>
