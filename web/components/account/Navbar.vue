<template>
	<div class="navbar">
		<div class="head-box">
			<el-skeleton :loading="datas.headLoading" animated>
				<template #template>
					<div class="img-box">
						<el-skeleton-item variant="image" style="width:54px; height:54px" />
					</div>
					<div class="txt-box">
						<el-skeleton-item variant="h3" style="display:block;width:50%" />
						<el-skeleton-item variant="p" style="display:block;margin-top:10px;width:80%" />
					</div>
				</template>
				<template #default>
					<div class="img-box">
						<img v-if="userInfo.avatar" :src="common.loadFile(userInfo.avatar)" />
						<i v-else class="iconfont icon-user-full"></i>
					</div>
					<div class="txt-box">
						<div class="item">
							<span class="text">用户名</span>
							<span class="title">{{userInfo.userName}}</span>
						</div>
						<div class="item">
							<span class="text">用户组</span>
							<span class="title">{{userInfo.groupTitle}}</span>
						</div>
					</div>
				</template>
			</el-skeleton>
		</div>
		<div class="nav-box">
			<el-skeleton :rows="5" :loading="datas.menuLoading" animated>
				<client-only>
					<el-menu
						mode="vertical"
						:unique-opened="true"
						:default-active="datas.defaultActive"
						active-text-color="#ffd04b"
						background-color="#fff"
						text-color="unset"
						router>
						
						<!-- Dynamic Menu Rendering -->
						<template v-for="menu in menuItems" :key="menu.id">
							<el-sub-menu v-if="menu.children && menu.children.length" :index="menu.index">
								<template #title>
									<el-icon><component :is="menu.icon" /></el-icon>
									<span>{{ menu.title }}</span>
								</template>
								<el-menu-item v-for="child in menu.children" :key="child.path" :index="child.path">
									{{ child.title }}
								</el-menu-item>
							</el-sub-menu>
							<el-menu-item v-else :index="menu.path">
								<el-icon><component :is="menu.icon" /></el-icon>
								<span>{{ menu.title }}</span>
							</el-menu-item>
						</template>

						<el-menu-item index="/account/login" @click="exit">
							<el-icon><ElIconSwitchButton /></el-icon>
							<span>退出登录</span>
						</el-menu-item>
					</el-menu>
				</client-only>
			</el-skeleton>
		</div>
	</div>
</template>

<script setup>
	import { useAccountMenu } from '@/composables/account/useAccountMenu'

	//获取当前用户信息
	const userInfo = await useUser('info')
	//获取菜单配置
	const { menuItems } = useAccountMenu()
	
	//定义页面属性
	const datas = reactive({
		headLoading: true,
		menuLoading: true,
		defaultActive: '',
	})
	
	//退出登录
	const exit = () => {
		useToken().remove()
	}
	
	//页面完成后执行
	onMounted(() => {
		datas.headLoading = false
		datas.menuLoading = false
		datas.defaultActive = useRoute().path
	})
</script>