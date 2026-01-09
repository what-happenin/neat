<template>
    <div></div>
</template>
<script setup>
definePageMeta({
    middleware: [
        function (to, from) {
            return navigateTo('/account/refine/create')
        }
    ]
})
</script>