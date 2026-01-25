<script setup>
console.log('=== App.vue Setup ===')
onMounted(() => {
  console.log('=== App.vue Mounted ===')
})
</script>

<template>
  <NuxtLoadingIndicator />
  <NuxtLayout>
    <NuxtPage />
  </NuxtLayout>
</template>

<style>
	@font-face {
		font-family: 'iconfont';
			src: url('~/assets/fonts/iconfont.woff2') format('woff2'),
			url('~/assets/fonts/iconfont.woff') format('woff'),
			url('~/assets/fonts/iconfont.ttf') format('truetype');
	}
</style>
