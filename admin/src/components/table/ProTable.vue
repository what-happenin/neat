<template>
  <div class="pro-table-container">
    <!-- Toolbar -->
    <div class="table-toolbar" v-if="showToolbar">
      <div class="left">
        <slot name="toolbar-left"></slot>
      </div>
      <div class="right">
        <slot name="toolbar-right">
          <el-button-group>
            <!-- 导出按钮 (仅当 showExport 为 true 时显示) -->
            <el-button icon="Download" circle v-if="showExport" />
          </el-button-group>
        </slot>
      </div>
    </div>

    <!-- 表格内容 -->
    <el-table
      ref="tableRef"
      v-bind="$attrs"
      v-loading="loading"
      :data="data"
      :border="border"
      :stripe="stripe"
          style="width: 100%"
          @selection-change="handleSelectionChange"
          @sort-change="(val) => emit('sort-change', val)"
        >
          <slot></slot>
        </el-table>

    <!-- Pagination -->
    <div class="pagination-box" v-if="pagination">
      <el-pagination
        v-model:current-page="pageInfo.pageIndex"
        v-model:page-size="pageInfo.pageSize"
        :page-sizes="[10, 20, 50, 100]"
        :background="true"
        layout="total, sizes, prev, pager, next, jumper"
        :total="total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
      />
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, watch } from 'vue';

/*
  组件名称：ProTable (高级表格组件)
  作用：封装 Element Plus Table 与 Pagination，统一处理分页、加载状态、工具栏布局。
  特点：
  1. 内置分页逻辑，通过 v-model:page 和 v-model:pageSize 双向绑定。
  2. 提供 toolbar 插槽，支持左/右侧自定义按钮。
  3. 统一 Loading 状态展示。
*/

const props = defineProps({
  // 表格数据源
  data: {
    type: Array,
    default: () => []
  },
  // 分页页码
  page: {
    type: Number,
    default: 1
  },
  // 分页大小
  pageSize: {
    type: Number,
    default: 10
  },
  // 加载状态 (Loading)
  loading: {
    type: Boolean,
    default: false
  },
  // 数据总条数 (用于分页)
  total: {
    type: Number,
    default: 0
  },
  // 是否显示分页组件
  pagination: {
    type: Boolean,
    default: true
  },
  // 是否显示顶部工具栏
  showToolbar: {
    type: Boolean,
    default: true
  },
  // 是否显示导出按钮 (默认关闭)
  showExport: {
    type: Boolean,
    default: false
  },
  // 是否显示表格边框
  border: {
    type: Boolean,
    default: true
  },
  // 是否显示斑马纹
  stripe: {
    type: Boolean,
    default: true
  }
});

// 定义事件
const emit = defineEmits(['update:page', 'update:pageSize', 'refresh', 'selection-change', 'sort-change']);

// 分页信息模型
const pageInfo = reactive({
  pageIndex: props.page,
  pageSize: props.pageSize
});

// 监听 props 变化同步到内部 state
watch(() => props.page, (val) => pageInfo.pageIndex = val);
watch(() => props.pageSize, (val) => pageInfo.pageSize = val);

// 处理每页条数变化 (Page Size Change)
const handleSizeChange = (val) => {
  emit('update:pageSize', val);
  emit('refresh'); // 触发刷新
};

// 处理页码变化 (Current Page Change)
const handleCurrentChange = (val) => {
  emit('update:page', val);
  emit('refresh'); // 触发刷新
};

// 处理多选框变化 (Selection Change)
const handleSelectionChange = (val) => {
  emit('selection-change', val);
};

// 暴露 Table 实例方法 (Expose Table Methods)
const tableRef = ref(null);

// 清除选中
const clearSelection = () => {
  tableRef.value?.clearSelection();
};

defineExpose({
  tableRef,
  clearSelection
});
</script>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.pro-table-container {
  /* 工具栏布局：Flex 弹性布局，两端对齐 */
  .table-toolbar {
    display: flex;
    justify-content: space-between; /* 左侧插槽靠左，右侧插槽靠右 */
    align-items: center;            /* 垂直居中 */
    margin-bottom: var(--app-margin); /* 使用 Token */
    
    .left {
      display: flex;
      gap: 10px; /* 按钮间距 */
    }

    .right {
      display: flex;
      gap: 10px;
      margin-left: auto; /* 强制靠右，确保 flex 布局下的位置 */
    }
  }

  /* 分页栏布局：靠左对齐 (还原旧版风格)，顶部留白 */
  .pagination-box {
    margin-top: var(--app-margin); /* 使用 Token */
    display: flex;
    justify-content: flex-end; /* 通常分页靠右更符合习惯，若需靠左可改为 flex-start */
  }
}
</style>
