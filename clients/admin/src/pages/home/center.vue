<script setup>
import { getCurrentInstance } from 'vue'
import SiteConfig from '../../components/certer/SiteConfig.vue'
import SiteCount from '../../components/certer/SiteCount.vue'
import SiteNeed from '../../components/certer/SiteNeed.vue'
import UserChart from '../../components/certer/UserChart.vue'

// 接收props传值
const props = defineProps({
  config: {
    type: Object,
    default: {},
  },
  user: {
    type: Object,
    default: {},
  },
})

const { proxy } = getCurrentInstance()

// 获取今日日期
function getToday() {
  const day = new Date()
  const year = day.getFullYear()
  const month = (day.getMonth() + 1).toString().padStart(2, '0')
  const date = day.getDate().toString().padStart(2, '0')
  return `${year}-${month}-${date}`
}
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: $t('menu.home') }]" />
    <div class="content-box">
      <el-row :gutter="20">
        <el-col :span="16" :xs="24">
          <el-row :gutter="20">
            <el-col :xs="24" :md="10">
              <!-- 统计信息 -->
              <el-row :gutter="20" class="count-box">
                <SiteCount :title="$t('dashboard.siteCount')" :unit="$t('dashboard.unit.ge')" uri="/api/admin/system/sites/view/count" />
                <SiteCount :title="$t('dashboard.memberCount')" :unit="$t('dashboard.unit.wei')" uri="/api/admin/member/members/view/count?status=0" />
                <SiteCount :title="$t('dashboard.todayRecharge')" :unit="$t('dashboard.unit.tiao')" :uri="`/api/admin/member/members/recharge/view/count?status=1&startTime=${getToday()}`" />
                <SiteCount :title="$t('dashboard.todayIncome')" :unit="$t('dashboard.unit.yuan')" :uri="`/api/admin/member/members/recharge/view/amount?status=1&startTime=${getToday()}`" />
              </el-row>
              <!-- /统计信息 -->
            </el-col>
            <el-col :xs="24" :md="14" class="mab-20">
              <!-- 待办事件 -->
              <el-card>
                <template #header>
                  <div class="card-header clearfix">
                    <el-icon><Timer /></el-icon>
                    <span>{{ $t('dashboard.todo') }}</span>
                  </div>
                </template>
                <div class="ibtn-box">
                  <el-row :gutter="20">
                    <SiteNeed :title="$t('dashboard.pendingMember')" icon="User" link="/member/audit" uri="/api/admin/member/members/view/count?status=2" />
                    <SiteNeed :title="$t('dashboard.pendingArticle')" icon="Memo" uri="/api/admin/article/articles/view/count?status=1" />
                    <SiteNeed :title="$t('dashboard.pendingContribute')" icon="ChatDotSquare" uri="/api/admin/article/articles/contribute/view/count?status=0" />
                    <SiteNeed :title="$t('dashboard.pendingPay')" icon="CreditCard" link="/member/recharge/list" uri="/api/admin/member/members/recharge/view/count?status=0" />
                  </el-row>
                </div>
              </el-card>
              <!-- /待办事件 -->
            </el-col>
            <UserChart type="bar" />
          </el-row>
        </el-col>
        <el-col :span="8" :xs="24">
          <el-row>
            <SiteConfig :user="props.user" :config="props.config" />
          </el-row>
        </el-col>
      </el-row>
    </div>
  </div>
</template>

<style lang="scss">
	.count-box {
		&>:nth-child(1),
		&>:nth-child(4) {
			.el-card__body {
				background: var(--el-color-primary);
				h1 {
					color: #fff;
					span {
						color: #fff;
					}
				}
			}
		}
		.el-col {
			margin-bottom: 20px;
		}
		.el-card__body {
			h1 {
				padding: 13px 0;
				text-align: center;
				color: var(--el-text-color-primary);
				font-size: 24px;
				font-weight: normal;
				white-space: nowrap;
				text-overflow: ellipsis;
				overflow: hidden;
				span {
					margin-left: 5px;
					color: var(--el-text-color-secondary);
					font-size: 12px;
				}
			}
			p {
				padding-bottom: 10px;
				text-align: center;
				color: var(--el-text-color-placeholder);
				font-size: 12px;
			}
		}
	}
	.ibtn-box {
		margin-top: -20px;
		.el-col {
			margin-top: 20px;
		}
		.el-badge {
			width: 100%;
			a {
				display: block;
				padding: 10px;
				text-decoration: none;
				border-radius: 4px;
				text-align: center;
				background: var(--el-color-warning);
				cursor: pointer;
				-webkit-transition-duration: 0.4s;
				transition-duration: 0.4s;
				box-sizing: border-box;
				height: 73px;
				&:hover {
					background: var(--el-color-primary);

				}
				i {
					color: #fff;
					font-size: 28px;
				}
				span {
					display: block;
					margin-top: 5px;
					color: #fff;
					font-size: 12px;
					line-height: 20px;
				}
			}
		}
	}
	.cinfo-box {
		.el-divider {
			margin: 0 0 20px 0;
		}
		.dl-box {
			dl {
				clear: both;
				padding: 4px 0;
				height: 24px;
				line-height: 24px;
				font-size: 13px;
				dt {
					display: block;
					float: left;
					width: 60px;
				}
				dd {
					margin-left: 70px;
					color: var(--el-text-color-secondary);
					white-space: nowrap;
					text-overflow: ellipsis;
					overflow: hidden;
				}
			}
		}
	}
	.store-box {
		dl {
			display: flex;
			flex-flow: row nowrap;
			justify-content: space-between;
			align-items: center;
			padding: 5px 0;
			height: 26px;
			line-height: 26px;
			color: var(--el-text-color-regular);
			dt {
				display: flex;
				flex-flow: row nowrap;
				align-items: center;
				white-space: nowrap;
				text-overflow: ellipsis;
				overflow: hidden;
				.number {
					flex-shrink: 0;
					display: block;
					margin-right: 5px;
					color: #fff;
					font-size: 12px;
					font-weight: 600;
					border-radius: 2px;
					background: var(--el-color-warning);
					width: 20px;
					height: 20px;
					line-height: 20px;
					text-align: center;
				}
				.title {
					flex-grow: 1;
					color: var(--el-text-color-secondary);
					white-space: nowrap;
					text-overflow: ellipsis;
					overflow: hidden;
				}
			}
			dd {
				flex-shrink: 0;
				margin-left: 5px;
				.count {
					color: var(--el-text-color-secondary);
					font-weight: 600;
					white-space: nowrap;
				}
			}
		}
	}
</style>
