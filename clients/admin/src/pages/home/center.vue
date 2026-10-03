<script setup>
import SiteConfig from '../../components/certer/SiteConfig.vue'

// 本文件是【模板产物版本】的工作台：只呈现系统/权限内核的能力入口。
// 主项目版本见 clients/admin/src/pages/home/center.vue（含站点/会员等业务统计）。
// 由 scripts/template/prune_template.py 的 ARTIFACT_VARIANTS 替换，不要手工修改产物。
const props = defineProps({
  config: {
    type: Object,
    default: () => ({}),
  },
  user: {
    type: Object,
    default: () => ({}),
  },
})

// 入口清单与后端菜单种子（MenuSeeder.System.cs）保持一致，只列内核功能
const entries = [
  { title: '管理员', icon: 'User', path: '/manager/list' },
  { title: '角色管理', icon: 'Avatar', path: '/manager/role/list' },
  { title: '组织架构', icon: 'OfficeBuilding', path: '/manager/org/list' },
  { title: '后台菜单', icon: 'Menu', path: '/manager/menu/list' },
  { title: '三方应用', icon: 'Connection', path: '/setting/app/list' },
  { title: '授权管理', icon: 'Key', path: '/setting/oauth/list' },
  { title: '授权记录', icon: 'Tickets', path: '/setting/oauth/login' },
  { title: '任务中心', icon: 'AlarmClock', path: '/setting/jobs/list' },
  { title: '文件资产', icon: 'Folder', path: '/setting/file/list' },
  { title: '地区管理', icon: 'Location', path: '/setting/area/list' },
  { title: '审计日志', icon: 'Document', path: '/manager/log/list' },
  { title: '系统设置', icon: 'Setting', path: '/setting/config' },
]
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: $t('menu.home') }]" />
    <div class="content-box">
      <el-row :gutter="20">
        <el-col :span="16" :xs="24">
          <el-card class="entry-card">
            <template #header>
              <div class="card-header clearfix">
                <el-icon><Grid /></el-icon>
                <span>内核功能入口</span>
              </div>
            </template>
            <el-row :gutter="20" class="entry-box">
              <el-col v-for="item in entries" :key="item.path" :xs="12" :sm="8" :md="6">
                <a class="entry-item" @click="$common.linkUrl(item.path)">
                  <el-icon><component :is="item.icon" /></el-icon>
                  <span>{{ item.title }}</span>
                </a>
              </el-col>
            </el-row>
          </el-card>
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
	.entry-card {
		.entry-box {
			.el-col {
				margin-bottom: 20px;
			}
		}
	}
	.entry-item {
		display: block;
		padding: 12px 8px;
		border-radius: 4px;
		text-align: center;
		background: var(--el-fill-color-light);
		cursor: pointer;
		transition: background 0.3s;
		&:hover {
			background: var(--el-color-primary-light-8);
		}
		i {
			color: var(--el-color-primary);
			font-size: 24px;
		}
		span {
			display: block;
			margin-top: 6px;
			color: var(--el-text-color-regular);
			font-size: 13px;
			line-height: 20px;
		}
	}
</style>
