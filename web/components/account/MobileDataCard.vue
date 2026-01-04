<template>
	<div class="data-item">
		<div class="item-header" v-if="header || $slots.header || $slots['header-right']">
			<div class="left">
				<slot name="header">
					<span class="no" v-if="header">{{ header }}</span>
				</slot>
			</div>
			<div class="right" v-if="$slots['header-right']">
				<slot name="header-right"></slot>
			</div>
		</div>
		<div class="item-body">
			<slot></slot>
		</div>
		<div class="item-footer" v-if="$slots.footer">
			<slot name="footer"></slot>
		</div>
	</div>
</template>

<script setup>
	const props = defineProps({
		header: {
			type: String,
			default: ''
		}
	})
</script>

<style scoped>
	/* 
	Styles are primarily handled by global .mobile-data-list in _member.scss
	Adding basic flex layout here for safety
	*/
	.item-header {
		display: flex;
		justify-content: space-between;
		align-items: center;
	}
</style>