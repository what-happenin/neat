<template>
    <div class="list-search-panel bg-white">
        <!-- 顶部标题/说明区域 -->
        <div class="panel-header" v-if="title || $slots.title">
            <div class="left-title">
                <slot name="title">
                    <h3 class="title-text">{{ title }}</h3>
                    <span class="sub-text text-gray" v-if="subtitle">{{ subtitle }}</span>
                </slot>
            </div>
            <div class="right-extra" v-if="$slots.extra">
                <slot name="extra"></slot>
            </div>
        </div>

        <!-- 搜索与操作区域 -->
        <div class="panel-toolbar" :class="{ 'mart-20': title || $slots.title }">
            <!-- 左侧：筛选条件 -->
            <div class="filters">
                <slot></slot>
            </div>
            <!-- 右侧：操作按钮 -->
            <div class="actions">
                <slot name="actions"></slot>
            </div>
        </div>
    </div>
</template>

<script setup>
/**
 * 通用列表搜索面板组件
 * 
 * Slots:
 * - title: 自定义标题区域
 * - extra: 标题右侧额外内容
 * - default: 搜索筛选表单项 (左侧)
 * - actions: 操作按钮 (右侧)
 * 
 * Props:
 * - title: 标题文本
 * - subtitle: 副标题/说明文本
 */
defineProps({
    title: String,
    subtitle: String
})
</script>

<style scoped lang="scss">
.list-search-panel {
    margin-bottom: 20px;
}

.panel-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
}

.panel-toolbar {
    display: flex;
    flex-direction: column; /* 改为垂直布局 */
    align-items: stretch;   /* 子元素宽度占满 */
    gap: 15px; /* 上下间距 */
}

.title-text {
    margin: 0;
    font-size: 18px;
    font-weight: 600;
    display: inline-block;
    margin-right: 10px;
}

.sub-text {
    font-size: 13px;
}

.filters {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 15px;
}

.actions {
    display: flex;
    align-items: center;
    justify-content: flex-end; /* 操作按钮靠右 */
    gap: 10px;
    background-color: #fffffff7; /* 增加背景色 */
    padding: 10px 15px; /* 增加内边距 */
    border-radius: var(--main-radius);
}

/* 适配移动端 */
@media (max-width: 768px) {
    /* 移动端保持垂直布局，但调整一些间距 */
    .panel-toolbar {
        gap: 10px;
    }
    
    .actions {
        width: 100%;
        justify-content: flex-start; /* 移动端操作按钮靠左或铺满 */
    }
    
    .actions .el-button {
        flex: 1; /* 按钮均分宽度 */
    }
}
        
     
</style>
