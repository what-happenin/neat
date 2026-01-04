<template>
    <el-config-provider :locale="zhCn">
        <StepBaseLayout>
            <div class="step-result">
                <div class="step-result__module">
                    <!-- Success icon area -->
                    <div class="step-result__success-icon">
                        <el-icon class="icon-success"><CircleCheckFilled /></el-icon>
                        <h2 class="result-title">数据整理完成</h2>
                        <p class="result-desc">您的数据已成功整理并生成标准格式，请下载确认。</p>
                    </div>

                    <!-- Statistics (Optional) -->
                    <div class="step-result__stats" v-if="data">
                         <div class="stat-item">
                            <span class="value">{{ data.success || 0 }}</span>
                            <span class="label">成功条数</span>
                         </div>
                         <div class="stat-item">
                            <span class="value error">{{ data.failed || 0 }}</span>
                            <span class="label">失败条数</span>
                         </div>
                         <div class="stat-item">
                            <span class="value">{{ data.total || 0 }}</span>
                            <span class="label">总条数</span>
                         </div>
                    </div>
                </div>
            </div>

            <template #footer>
                <el-button @click="$emit('retry')">返回首页</el-button>
                <el-button type="primary" size="large" @click="$emit('download')">下载结果文件</el-button>
            </template>
        </StepBaseLayout>
    </el-config-provider>
</template>

<script setup>
import StepBaseLayout from './StepBaseLayout.vue'
import { CircleCheckFilled } from '@element-plus/icons-vue'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'

defineProps({
  data: Object
})

defineEmits(['download', 'retry', 'refresh'])
</script>

<style scoped lang="scss">
// 样式已迁移至 assets/scss/_smart-refine.scss
</style>
