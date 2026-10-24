<script setup lang="ts">
import { MagicStick } from '@element-plus/icons-vue'

/**
 * 生图提示词表单：提示词输入 + 尺寸选择 + 示例快捷填充 + 生成。
 * 数据由父组件持有（v-model 双向），生成动作向上抛。
 */
defineProps<{
  modelValue: string
  size: string
  sizes: Array<{ label: string, value: string }>
  generating: boolean
  /** 示例提示词（快捷填充） */
  presets: Array<{ title: string, prompt: string }>
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: string): void
  (e: 'update:size', value: string): void
  (e: 'generate'): void
}>()
</script>

<template>
  <div class="prompt-form">
    <el-input
      :model-value="modelValue"
      type="textarea"
      :rows="6"
      resize="none"
      placeholder="描述你想生成的画面，例如：现代 SaaS 产品海报，明亮背景，品牌蓝主色调，极简排版"
      :disabled="generating"
      class="prompt-input"
      @update:model-value="emit('update:modelValue', $event)"
    />

    <div class="prompt-options">
      <div class="size-select">
        <span class="label">尺寸</span>
        <el-radio-group :model-value="size" @update:model-value="emit('update:size', $event as string)">
          <el-radio-button v-for="item in sizes" :key="item.value" :value="item.value">
            {{ item.label }}
          </el-radio-button>
        </el-radio-group>
      </div>

      <el-button
        type="primary"
        :icon="MagicStick"
        :loading="generating"
        :disabled="!modelValue.trim()"
        class="generate-btn"
        @click="emit('generate')"
      >
        {{ generating ? '生成中…' : '生成图片' }}
      </el-button>
    </div>

    <div v-if="presets.length > 0" class="presets">
      <span class="presets-label">示例：</span>
      <el-tag
        v-for="preset in presets"
        :key="preset.title"
        class="preset-tag"
        size="small"
        :disable-transitions="true"
        @click="emit('update:modelValue', preset.prompt)"
      >
        {{ preset.title }}
      </el-tag>
    </div>
  </div>
</template>

<style scoped lang="scss">
.prompt-form {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.prompt-options {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  flex-wrap: wrap;
}

.size-select {
  display: flex;
  align-items: center;
  gap: 8px;

  .label {
    font-size: 13px;
    color: var(--el-text-color-secondary);
    white-space: nowrap;
  }
}

.generate-btn {
  flex-shrink: 0;
  min-width: 140px;
}

.presets {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 6px;

  .presets-label {
    font-size: 12px;
    color: var(--el-text-color-secondary);
  }

  .preset-tag {
    cursor: pointer;
  }
}
</style>
