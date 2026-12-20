<script setup lang="ts">
import { QuestionFilled } from '@element-plus/icons-vue'
import { useI18n } from 'vue-i18n'

/** 基础信息模型（对应 CodeGenConfigDto 消费字段） */
export interface BasicInfo {
  entityName: string
  moduleName: string
  featureName: string
  chineseName: string
  generateService: boolean
  generateController: boolean
  generateVueApi: boolean
  generateVuePages: boolean
}

export interface EntityOption {
  name: string
  description?: string | null
  fullName?: string | null
}

defineOptions({ name: 'CodegenBasicStep' })

const props = defineProps<{
  model: BasicInfo
  entities: EntityOption[]
  /** true=已配置实体进来，实体锁定只读；false=新建，必须先选实体 */
  entityLocked: boolean
  entityDescription?: string | null
}>()

const emit = defineEmits<{
  (e: 'update:model', val: BasicInfo): void
  (e: 'selectEntity', name: string): void
}>()

const { t } = useI18n()

function update(patch: Partial<BasicInfo>) {
  emit('update:model', { ...props.model, ...patch })
}

/** 已选实体对象（用于展示命名空间提示） */
const selectedEntity = (name: string) => props.entities.find(e => e.name === name)
</script>

<template>
  <div class="basic-step">
    <!-- 顶部引导说明 -->
    <div class="step-hint">
      <el-icon class="hint-icon">
        <QuestionFilled />
      </el-icon>
      <el-text size="small" type="info">
        {{ t('system.devTool.codegen.emptyTip') }}
      </el-text>
    </div>

    <el-form label-width="0" class="basic-form">
      <!-- 实体选择：全宽显眼 -->
      <div class="form-header" :class="{ locked: entityLocked }">
        <span class="header-label">
          <span class="req-mark">*</span>{{ t('system.devTool.codegen.confirmEntity') }}
          <el-tooltip :content="t('system.devTool.codegen.tipEntity')" placement="top" effect="dark">
            <el-icon class="qicon"><QuestionFilled /></el-icon>
          </el-tooltip>
        </span>
        <div class="header-body">
          <el-select
            v-if="!entityLocked"
            :model-value="model.entityName"
            filterable
            :placeholder="t('system.devTool.codegen.entityPlaceholder')"
            class="entity-select"
            @change="(val: string) => emit('selectEntity', val)"
          >
            <el-option
              v-for="item in entities"
              :key="item.name"
              :label="item.description ? `${item.name}（${item.description}）` : item.name"
              :value="item.name"
            />
          </el-select>
          <template v-else>
            <el-input :model-value="model.entityName" disabled class="entity-input" />
            <div v-if="entityDescription" class="entity-desc">
              {{ entityDescription }}
            </div>
          </template>
          <div v-if="!entityLocked && model.entityName" class="entity-tip">
            <el-tag v-if="selectedEntity(model.entityName)?.fullName" size="small" type="info" effect="plain">
              {{ selectedEntity(model.entityName)?.fullName }}
            </el-tag>
          </div>
        </div>
      </div>

      <!-- 模块 / 功能 两列 -->
      <div class="form-grid">
        <div class="grid-item">
          <label class="grid-label">
            {{ t('system.devTool.codegen.confirmModule') }}
            <el-tooltip :content="t('system.devTool.codegen.tipModule')" placement="top" effect="dark">
              <el-icon class="qicon"><QuestionFilled /></el-icon>
            </el-tooltip>
          </label>
          <el-input :model-value="model.moduleName" placeholder="e.g. System" @input="(v: string) => update({ moduleName: v })" />
        </div>
        <div class="grid-item">
          <label class="grid-label">
            {{ t('system.devTool.codegen.confirmFeature') }}
            <el-tooltip :content="t('system.devTool.codegen.tipFeature')" placement="top" effect="dark">
              <el-icon class="qicon"><QuestionFilled /></el-icon>
            </el-tooltip>
          </label>
          <el-input :model-value="model.featureName" placeholder="e.g. Order" @input="(v: string) => update({ featureName: v })" />
        </div>
      </div>

      <!-- 中文名称 -->
      <div class="form-row">
        <label class="grid-label">
          {{ t('system.devTool.codegen.confirmChineseName') }}
          <el-tooltip :content="t('system.devTool.codegen.tipChineseName')" placement="top" effect="dark">
            <el-icon class="qicon"><QuestionFilled /></el-icon>
          </el-tooltip>
        </label>
        <el-input :model-value="model.chineseName" placeholder="e.g. 订单" @input="(v: string) => update({ chineseName: v })" />
      </div>

      <!-- 生成内容：横排多选卡 -->
      <div class="form-row">
        <label class="grid-label">
          {{ t('system.devTool.codegen.confirmContent') }}
          <el-tooltip :content="t('system.devTool.codegen.tipContent')" placement="top" effect="dark">
            <el-icon class="qicon"><QuestionFilled /></el-icon>
          </el-tooltip>
        </label>
        <div class="content-tiles">
          <el-checkbox
            v-for="item in [
              { key: 'generateService', label: 'Service' },
              { key: 'generateController', label: 'Controller' },
              { key: 'generateVueApi', label: 'Vue Api' },
              { key: 'generateVuePages', label: 'Vue Pages' },
            ]"
            :key="item.key"
            :model-value="model[item.key as keyof BasicInfo] as boolean"
            class="content-tile"
            @change="(v: boolean | string | number) => update({ [item.key]: Boolean(v) } as Partial<BasicInfo>)"
          >
            {{ item.label }}
          </el-checkbox>
        </div>
      </div>
    </el-form>
  </div>
</template>

<style scoped>
.basic-step {
  max-width: 720px;
}
.step-hint {
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 10px 14px;
  margin-bottom: 16px;
  background-color: var(--el-fill-color-lighter);
  border-radius: 6px;
}
.hint-icon {
  color: var(--el-color-primary);
  font-size: 15px;
  flex-shrink: 0;
}
.form-header {
  display: flex;
  flex-direction: column;
  gap: 8px;
  margin-bottom: 16px;
  padding: 16px;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
  background-color: var(--el-bg-color);
}
.form-header.locked {
  background-color: var(--el-fill-color-lighter);
}
.header-label,
.grid-label {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  font-size: 13px;
  font-weight: 600;
  color: var(--el-text-color-regular);
}
.req-mark {
  color: var(--el-color-danger);
  margin-right: 2px;
}
.qicon {
  font-size: 13px;
  color: var(--el-text-color-placeholder);
  cursor: help;
  transition: color 0.2s;
}
.qicon:hover {
  color: var(--el-color-primary);
}
.entity-select,
.entity-input {
  width: 100%;
}
.entity-desc {
  font-size: 13px;
  color: var(--el-text-color-secondary);
  margin-top: 4px;
}
.entity-tip {
  margin-top: 6px;
  display: flex;
}
.form-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px;
  margin-bottom: 16px;
}
.grid-item,
.form-row {
  display: flex;
  flex-direction: column;
  gap: 8px;
}
.form-row {
  margin-bottom: 16px;
}
.content-tiles {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}
.content-tile {
  margin-right: 0;
  flex: 1;
  min-width: 120px;
  justify-content: center;
  margin: 0;
  padding: 10px 0;
  border: 1px solid var(--el-border-color-light);
  border-radius: 6px;
  transition: all 0.2s;
}
.content-tile:hover {
  border-color: var(--el-color-primary-light-5);
}
.content-tile.is-checked {
  background-color: var(--el-color-primary-light-9);
  border-color: var(--el-color-primary-light-5);
}
</style>
