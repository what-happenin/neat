<template>
  <div class="login-brand-box">
    <div class="brand-content">
      <div class="logo">
        <!-- 可以在这里放Logo图片 -->
        <i class="iconfont icon-shujuhuitong" />
      </div>
      <h1>简序·Neat</h1>
      <p class="slogan">
        让数据精炼更简单
      </p>
      <div class="features">
        <div class="feature-item">
          <i class="iconfont icon-zhitongche" />
          <span>智能清洗</span>
        </div>
        <div class="feature-item">
          <i class="iconfont icon-yunyingzhongxin" />
          <span>格式转换</span>
        </div>
        <div class="feature-item">
          <i class="iconfont icon-shujuwajue" />
          <span>批量处理</span>
        </div>
      </div>
    </div>
    <div class="brand-bg" />
  </div>
</template>

<style lang="scss" scoped>
.login-brand-box {
	position: relative;
	height: 100%;
	width: 100%;
	background: linear-gradient(135deg, var(--primary-color) 0%, #2c3e50 100%);
	color: #fff;
	display: flex;
	flex-direction: column;
	justify-content: center;
	align-items: center;
	overflow: hidden;

	.brand-bg {
		position: absolute;
		top: 0;
		left: 0;
		width: 100%;
		height: 100%;
		// 使用稳定的 Unsplash 源图 (科技/数据主题)
		background-image: url('https://images.unsplash.com/photo-1518770660439-4636190af475?ixlib=rb-4.0.3&auto=format&fit=crop&w=1740&q=80');
		background-size: cover;
		background-position: center;
		background-color: transparent; // 背景图片加载失败时显示底层渐变
		opacity: 0.65; // 降低背景图片/颜色的不透明度，让底层的渐变色和文字更突出
		z-index: 1;
		transition: opacity 0.5s;

		// 添加一个深色遮罩层，确保文字在亮色图片上也能看清
		&::after {
			content: '';
			position: absolute;
			top: 0;
			left: 0;
			width: 100%;
			height: 100%;
			background: rgba(0, 0, 0, 0.4);
		}
	}

	.brand-content {
		position: relative;
		z-index: 2;
		text-align: center;
		padding: 40px;
		// 增加文字阴影，提高对比度
		text-shadow: 0 2px 4px rgba(0,0,0,0.5);

		.logo {
			margin-bottom: 30px; // 增加间距
			i {
				font-size: 80px; // 放大 Logo
				color: #fff;
				filter: drop-shadow(0 4px 6px rgba(0,0,0,0.3));
			}
		}

		h1 {
			font-size: 3.5rem; // 放大标题
			font-weight: 800;
			margin-bottom: 15px;
			letter-spacing: 4px;
		}

		.slogan {
			font-size: 1.6rem;
			opacity: 1; // 提高不透明度
			color: #e6e6e6;
			margin-top: 60px; // 增加间距
			margin-bottom: 60px; // 增加间距
			font-weight: 400;
			letter-spacing: 2px;
		}

		.features {
			display: flex;
			justify-content: center;
			gap: 40px; // 增加间距

			.feature-item {
				display: flex;
				flex-direction: column;
				align-items: center;
				gap: 15px;
				transition: transform 0.3s;

				&:hover {
					transform: translateY(-5px);
				}

				i {
					font-size: 32px; // 放大图标
					background: rgba(255,255,255,0.15);
					padding: 15px;
					border-radius: 50%;
					backdrop-filter: blur(5px);
					border: 1px solid rgba(255,255,255,0.2);
				}

				span {
					font-size: 16px;
					font-weight: 500;
				}
			}
		}
	}
}
</style>
