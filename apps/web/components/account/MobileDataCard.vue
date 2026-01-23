<script setup>
const props = defineProps({
  header: {
    type: String,
    default: '',
  },
})
</script>

<template>
  <div class="data-item">
    <div v-if="header || $slots.header || $slots['header-right']" class="item-header">
      <div class="left">
        <slot name="header">
          <span v-if="header" class="no">{{ header }}</span>
        </slot>
      </div>
      <div v-if="$slots['header-right']" class="right">
        <slot name="header-right" />
      </div>
    </div>
    <div class="item-body">
      <slot />
    </div>
    <div v-if="$slots.footer" class="item-footer">
      <slot name="footer" />
    </div>
  </div>
</template>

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
