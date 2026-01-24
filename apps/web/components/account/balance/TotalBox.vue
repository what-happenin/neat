<script setup>
// 接收props传值
const props = defineProps({
  // 标题
  title: {
    type: String,
    default: '账户余额',
  },
  // 链接地址
  to: {
    type: String,
    default: null,
  },
})
// 获取当前用户信息
const userInfo = useState('dtcms_web_user_info')
// 声明变量
const datas = reactive({
  loading: true,
})

// 页面完成后执行
onMounted(async () => {
  if (!userInfo.value) {
    try {
      await useUser('info')
    }
    catch (e) {
      console.error(e)
    }
  }
  datas.loading = false
})
</script>

<template>
  <div class="count-box marb-20 pad-20 radius-box">
    <el-skeleton :loading="datas.loading" animated>
      <template #template>
        <el-skeleton-item variant="h3" style="margin-top:0.5rem;width:60%;" />
        <el-skeleton-item variant="h3" style="margin:0.5rem 0;width:100%;" />
      </template>
      <NuxtLink :to="props.to" class="title">
        {{ props.title }}
        <i class="iconfont icon-right-arrow" />
      </NuxtLink>
      <div class="text">
        <div class="num">
          <b>{{ userInfo?.amount || 0 }}</b>元
        </div>
        <i class="icon iconfont icon-balance" />
      </div>
    </el-skeleton>
  </div>
</template>
