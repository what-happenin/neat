<script setup>
// 获取当前站点信息
const siteConfig = await useSite('site')
// 声明变量
const datas = reactive({
  contentList: [],
})
// 服务端获取方式
const { data: listRef } = await useAsyncData('footerContent', () => useHttp({
  url: `/client/article/channel/content/view/4/8?siteId=${siteConfig.id}`,
}))
if (listRef.value) {
  datas.contentList = listRef.value?.data
}
</script>

<template>
  <div class="footer">
    <div class="wrapper">
      <el-row :gutter="20" justify="space-between">
        <el-col :xs="8" :sm="5" :md="5" class="logo">
          <div class="logo-wrapper">
            <div class="logo-text">
              简序 · Neat
            </div>
          </div>
        </el-col>
        <el-col :xs="24" :sm="12" :md="11" class="hidden-xs-only">
          <el-row :gutter="20" justify="space-between">
            <el-col v-for="(item, index) in datas.contentList" :key="index" :span="8" class="list-box">
              <h4 class="title">
                {{ item.title }}
              </h4>
              <div v-for="(citem, cindex) in item.data" :key="cindex" class="text">
                <NuxtLink :to="`/content/show/${citem.callIndex ? citem.callIndex : citem.id}`">
                  {{ citem.title }}
                </NuxtLink>
              </div>
            </el-col>
          </el-row>
        </el-col>
        <el-col :xs="16" :sm="7" :md="8">
          <div class="list-box">
            <h4 class="title">
              联系我们
            </h4>
            <ClientOnly>
              <div class="text">
                <span>邮箱：</span>
                <span class="info">{{ siteConfig.email }}</span>
              </div>
            </ClientOnly>
          </div>
        </el-col>
      </el-row>
      <div class="icon-wrap" style="display: none;">
        <ClientOnly>
          <div class="icon-box">
            <el-popover placement="top" trigger="hover">
              <template #reference>
                <i class="iconfont icon-qq-full" />
              </template>
              <img src="~/assets/images/qq.jpg" width="120" height="120">
            </el-popover>
            <el-popover placement="top" trigger="hover">
              <template #reference>
                <i class="iconfont icon-weixin-full" />
              </template>
              <img src="~/assets/images/weixin.jpg" width="120" height="120">
            </el-popover>
            <el-popover placement="top" trigger="hover">
              <template #reference>
                <i class="iconfont icon-douyin-full" />
              </template>
              <img src="~/assets/images/douyin.jpg" width="120" height="120">
            </el-popover>
          </div>
        </ClientOnly>
        <div class="btn-box">
          <a target="_blank" href="https://neatu.com">
            <el-icon><ElIconDownload /></el-icon>
            <span>下载源码</span>
          </a>
        </div>
      </div>
      <ClientOnly>
        <div class="copyright">
          <span v-html="siteConfig.copyright" />
          <a target="_blank" href="https://beian.miit.gov.cn">{{ siteConfig.icpRecord }}</a>
        </div>
      </ClientOnly>
    </div>
  </div>
</template>

<style lang="scss">
	.footer {
		color: var(--footer-color);
		padding: 50px 0 10px;
		background: var(--footer-bg);
		.logo-text {
			font-size: 22px;
			font-weight: 800;
			color: #fff;
			margin-bottom: 20px;
			letter-spacing: -0.5px;
			opacity: 0.9;
		}
		.logo {
			img {
				width: 100%;
				max-width: 150px;
				max-height:32px;
				filter:brightness(100)
			}
		}
		.list-box {
			line-height: 2em;
			.title {
				margin: 0 0 24px 0;
				font-weight: 600;
				font-size: 1rem;
			}
			.text {
				display: flex;
				flex-direction: row;
				color: #fff;
				font-size: 0.92rem;
				a {
					color: #fff;
					&:hover {
						color: rgba(255, 255, 255, 0.8);
					}
				}
				.info {
					flex: 1 1 0%;
				}
			}
		}
		.icon-wrap {
			display: flex;
			justify-content: space-between;
			margin-top: 30px;
			.icon-box {
				display: flex;
				align-items: center;
				i {
					padding: 10px;
					font-size: 20px;
					cursor: pointer;
				}
			}
			.btn-box {
				.el-button {
					color: #fff;
					border: 1px solid #4c5059;
					background: none;
				}
				a {
					display: inline-block;
					padding: 8px 15px;
					color: #fff;
					font-size: 14px;
					line-height: 1em;
					border-radius: 3px;
					border: 1px solid #4c5059;
					align-items: center;
					overflow: hidden;
					&:hover {
						color: rgba(255, 255, 255, 0.8);
					}
					span {
						margin-left: 6px;
					}
				}
			}
		}
		.copyright {
			text-align: center;
			margin: 20px;
			color: #8e97ae;
			font-size: 0.875rem;
			font-weight: 400;
			a {
				color: #8e97ae;
				&:hover {
					color: #fff;
				}
			}
		}
	}
</style>
