<template>
    <div class="layout-default">
        <CommonPageHeader></CommonPageHeader>
        <div class="main-content">
            <div class="wrapper">
                <div class="location">
                    <!-- 优先使用 Slot (兼容旧模式) -->
                    <slot name="location">
                        <!-- 否则渲染动态面包屑 (新模式) -->
                        <el-breadcrumb :separator-icon="ElIconArrowRight" v-if="breadcrumbs && breadcrumbs.length">
                            <el-breadcrumb-item :to="{ path: '/' }">首页</el-breadcrumb-item>
                            <el-breadcrumb-item :to="{ path: '/account' }">会员中心</el-breadcrumb-item>
                            <el-breadcrumb-item v-for="(item, index) in breadcrumbs" :key="index" :to="item.to">
                                {{ item.text }}
                            </el-breadcrumb-item>
                        </el-breadcrumb>
                    </slot>
                </div>

                <!-- Mobile Navigation Bar -->
                <div class="account-mobile-header hidden-sm-and-up mb-4">
                    <div class="menu-trigger" @click="drawer = true">
                        <el-icon :size="20"><ElIconMenu /></el-icon>
                        <span class="ml-2">功能菜单</span>
                    </div>
                    <div class="page-title">
                        会员中心
                    </div>
                </div>

                <!-- Mobile Navigation Drawer -->
                <client-only>
                    <el-drawer
                        v-model="drawer"
                        title="会员菜单"
                        direction="ltr"
                        size="70%"
                        :with-header="true"
                    >
                        <div class="account-box">
                            <div class="navbar" style="box-shadow: none; padding: 0;">
                                <AccountNavbar />
                            </div>
                        </div>
                    </el-drawer>
                </client-only>

                <el-row :gutter="20" justify="space-between" class="account-box">
                    <el-col :xs="24" :sm="6" :md="5" class="hidden-xs-only">
                        <AccountNavbar />
                    </el-col>
                    <el-col :xs="24" :sm="18" :md="19">
                        <div class="container">
                            <slot name="default" />
                        </div>
                    </el-col>
                </el-row>
            </div>
        </div>
        <CommonPageFooter></CommonPageFooter>
        <el-backtop :right="30" :bottom="30" />
    </div>
</template>

<script setup>
const drawer = ref(false)
const route = useRoute()

// 动态面包屑状态 (由子页面通过 useState 注入)
const breadcrumbs = useState('account-breadcrumbs', () => [])

// Close drawer on route change
watch(() => route.path, () => {
    drawer.value = false
})
</script>

<style lang="scss" scoped>
.account-box {
	// Min-Height Strategy from Refactoring Plan 4.1
    // Modified: PC uses Flexbox in default layout now, but we keep this for structure stability
	min-height: calc(100vh - 380px);
	
	@media (max-width: 768px) {
		min-height: auto;
	}
}

// 移动端间距辅助
.mb-4 {
    margin-bottom: 1rem;
}

// 移动端头部样式
.account-mobile-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    background: #fff;
    padding: 1rem 1.25rem;
    border-radius: var(--main-radius);
    box-shadow: 0 0 10px var(--main-shadow);
    
    .menu-trigger {
        display: flex;
        align-items: center;
        color: var(--main-color);
        cursor: pointer;
        
        .ml-2 {
            margin-left: 0.5rem;
            font-size: 0.95rem;
            font-weight: 500;
        }
    }
    
    .page-title {
        font-size: 0.95rem;
        color: var(--muted-color);
        font-weight: normal;
    }
}
</style>