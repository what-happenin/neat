<template>
	<div class="layout-default">
		<CommonPageHeader></CommonPageHeader>
		<div class="main-content">
			<slot />
		</div>
		<CommonPageFooter></CommonPageFooter>
		<el-backtop :right="30" :bottom="30" />
	</div>
</template>

<style lang="scss" scoped>
.layout-default {
	display: flex;
	flex-direction: column;
	min-height: 100vh;
	
	.main-content {
		flex: 1;
		width: 100%;
	}
}
</style>