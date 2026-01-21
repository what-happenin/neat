<template>
  <div class="search-form-container">
    <el-form ref="formRef" :model="modelValue" :inline="true" class="search-form">
      <template v-for="(item, index) in columns" :key="item.prop">
        <el-form-item
          v-if="index < showCount || isExpand"
          :label="item.label"
          :prop="item.prop"
        >
          <!-- 自定义插槽 -->
          <slot v-if="item.slot" :name="item.slot" :row="item"></slot>

          <!-- 下拉选择 -->
          <el-select
            v-else-if="item.type === 'select'"
            v-model="modelValue[item.prop]"
            :placeholder="item.placeholder || '请选择'"
            clearable
            :style="{ width: item.width || '180px' }"
            @change="handleSearch"
          >
            <el-option
              v-for="opt in item.options"
              :key="opt.value"
              :label="opt.label"
              :value="opt.value"
            />
          </el-select>

          <!-- 文本输入 (默认) -->
          <el-input
            v-else
            v-model="modelValue[item.prop]"
            :placeholder="item.placeholder || '请输入'"
            clearable
            :style="{ width: item.width || '180px' }"
            @keyup.enter="handleSearch"
            @clear="handleSearch"
          />
        </el-form-item>
      </template>

      <!-- 操作按钮 -->
      <el-form-item class="search-operation">
        <el-button type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button icon="Refresh" @click="handleReset">重置</el-button>
        <el-button
          v-if="columns.length > showCount"
          type="primary"
          link
          class="expand-btn"
          @click="isExpand = !isExpand"
        >
          {{ isExpand ? '收起' : '展开' }}
          <el-icon class="el-icon--right">
            <component :is="isExpand ? 'ArrowUp' : 'ArrowDown'" />
          </el-icon>
        </el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue';

const props = defineProps({
  modelValue: {
    type: Object,
    required: true
  },
  columns: {
    type: Array,
    default: () => []
  },
  showCount: {
    type: Number,
    default: 8
  }
});

const emit = defineEmits(['update:modelValue', 'search', 'reset']);

const isExpand = ref(false);

const handleSearch = () => {
  emit('search');
};

const handleReset = () => {
  emit('reset');
};
</script>

<style scoped lang="scss">
.search-form-container {
  :deep(.el-form-item) {
    margin-bottom: 0px;
    margin-top: 5px;
    margin-right: 10px;
  }
  .search-operation {
    margin-right: 0;
  }
}
</style>
