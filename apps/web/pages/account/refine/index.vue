<script setup>
definePageMeta({
  middleware: [
    function (to, from) {
      return navigateTo('/account/refine/create')
    },
  ],
})
</script>

<template>
  <div />
</template>
