<script setup lang="ts">
import type { AiStylePresetItem } from '../data'
import { computed } from 'vue'

interface SizeOption {
  label: string
  value: string
}

const props = defineProps<{
  prompt: string
  size: string
  generating: boolean
  images: string[]
  sizeOptions: SizeOption[]
  stylePresets: AiStylePresetItem[]
}>()

const emit = defineEmits<{
  'generate': []
  'usePreset': [preset: AiStylePresetItem]
  'update:prompt': [value: string]
  'update:size': [value: string]
}>()

const promptValue = computed({
  get: () => props.prompt,
  set: value => emit('update:prompt', value),
})

const sizeValue = computed({
  get: () => props.size,
  set: value => emit('update:size', value),
})
</script>

<template>
  <el-card shadow="never" class="image-card">
    <template #header>
      <div class="header-row">
        <div>
          <div class="section-title">
            生图工坊
          </div>
          <div class="section-desc">
            保留现有文生图能力，并补上风格预设、尺寸选择和更稳定的结果区。
          </div>
        </div>
        <el-tag type="success" effect="light">
          已有接口可用
        </el-tag>
      </div>
    </template>

    <el-row :gutter="16">
      <el-col :xs="24" :xl="9">
        <div class="form-panel">
          <div class="preset-section">
            <div class="label">
              风格预设
            </div>
            <div class="preset-list">
              <button
                v-for="preset in props.stylePresets"
                :key="preset.title"
                type="button"
                class="preset-item"
                @click="emit('usePreset', preset)"
              >
                <span>{{ preset.title }}</span>
              </button>
            </div>
          </div>

          <div class="label">
            图片描述
          </div>
          <el-input
            v-model="promptValue"
            type="textarea"
            :rows="8"
            resize="none"
            placeholder="描述你想生成的图片，例如：管理后台首页插图，现代 SaaS 风格，蓝灰配色"
          />

          <div class="action-row">
            <el-select v-model="sizeValue">
              <el-option
                v-for="option in props.sizeOptions"
                :key="option.value"
                :label="option.label"
                :value="option.value"
              />
            </el-select>
            <el-button type="primary" :loading="props.generating" :disabled="!props.prompt.trim()" @click="emit('generate')">
              生成图片
            </el-button>
          </div>
        </div>
      </el-col>

      <el-col :xs="24" :xl="15">
        <div class="result-panel">
          <el-empty v-if="props.images.length === 0 && !props.generating" description="生成结果会显示在这里" :image-size="72" />
          <div v-else class="image-grid">
            <el-image
              v-for="(url, index) in props.images"
              :key="index"
              :src="url"
              :preview-src-list="props.images"
              :initial-index="index"
              fit="cover"
              class="image-item"
            />
          </div>
        </div>
      </el-col>
    </el-row>
  </el-card>
</template>

<style scoped lang="scss">
.image-card {
  border-radius: 12px;
}

.header-row,
.action-row {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  align-items: center;
}

.section-title,
.label {
  font-size: 16px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.section-desc {
  margin-top: 6px;
  font-size: 13px;
  line-height: 1.7;
  color: var(--el-text-color-secondary);
}

.form-panel,
.preset-section {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.preset-list {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.preset-item {
  padding: 8px 12px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 999px;
  background: var(--el-fill-color-blank);
  cursor: pointer;
}

.result-panel {
  min-height: 440px;
  padding: 16px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 12px;
  background: var(--el-fill-color-blank);
  box-sizing: border-box;
}

.image-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  gap: 12px;
}

.image-item {
  width: 100%;
  height: 220px;
  border-radius: 10px;
}

@media only screen and (max-width: 768px) {
  .header-row,
  .action-row {
    flex-direction: column;
    align-items: stretch;
  }

  .result-panel {
    min-height: 320px;
    margin-top: 16px;
  }
}
</style>
