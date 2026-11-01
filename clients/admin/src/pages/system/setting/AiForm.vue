<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import { QuestionFilled } from '@element-plus/icons-vue'
import { reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import service from '@/request/http'

/** AI 设置配置子表单：默认模型 + 可选模型白名单（聊天/视觉、文生图两组），自包含 model/rules/load/save */
defineOptions({ name: 'AiForm' })

const { t } = useI18n()
const formRef = ref<FormInstance | null>(null)
const { formLabelWidth } = useFormLabelWidth()

interface AiModelGroup {
  defaultModel: string
  models: string[]
}

const emptyGroup = (): AiModelGroup => ({ defaultModel: '', models: [] })

const model = reactive<{
  chatSettings: AiModelGroup
  visionSettings: AiModelGroup
  imageSettings: AiModelGroup
  strictModelCheck: boolean
}>({
  chatSettings: emptyGroup(),
  visionSettings: emptyGroup(),
  imageSettings: emptyGroup(),
  strictModelCheck: false,
})

/** 校验模型组：默认模型必填且必须 ∈ 可选白名单（与后端 SaveAi 校验对齐） */
function validateGroup(group: AiModelGroup): boolean {
  if (!group.defaultModel || !group.models.includes(group.defaultModel)) {
    return false
  }
  return true
}

const rules: FormRules = {
  chatSettings: [
    {
      validator: (_rule, _value, callback) => {
        if (!validateGroup(model.chatSettings)) {
          callback(new Error(t('system.config.ai.validateDefaultInModels')))
          return
        }
        callback()
      },
      trigger: 'change',
    },
  ],
  visionSettings: [
    {
      validator: (_rule, _value, callback) => {
        if (!validateGroup(model.visionSettings)) {
          callback(new Error(t('system.config.ai.validateDefaultInModels')))
          return
        }
        callback()
      },
      trigger: 'change',
    },
  ],
  imageSettings: [
    {
      validator: (_rule, _value, callback) => {
        if (!validateGroup(model.imageSettings)) {
          callback(new Error(t('system.config.ai.validateDefaultInModels')))
          return
        }
        callback()
      },
      trigger: 'change',
    },
  ],
}

async function load() {
  // 端点 /api/admin/system/config/ai 为本版本新增，尚未重新执行 openapi 生成（pnpm gen:system）；
  // 此处经 http 层直调。注意：service 实例的响应拦截器已 return response.data 解包，
  // 直接拿 res 即业务数据，不能再取 res.data（generated API 返回的是 AxiosResponse 才需要 .data）。
  const res = await service.get('/api/admin/system/config/ai')
  const data = (res as unknown as Record<string, any>) || {}
  model.chatSettings = data.chatSettings ?? emptyGroup()
  model.visionSettings = data.visionSettings ?? emptyGroup()
  model.imageSettings = data.imageSettings ?? emptyGroup()
  model.strictModelCheck = !!data.strictModelCheck
}

async function save() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) {
    throw new Error(t('system.config.ai.formInvalid'))
  }
  await service.post('/api/admin/system/config/ai', {
    chatSettings: {
      defaultModel: model.chatSettings.defaultModel,
      models: model.chatSettings.models,
    },
    visionSettings: {
      defaultModel: model.visionSettings.defaultModel,
      models: model.visionSettings.models,
    },
    imageSettings: {
      defaultModel: model.imageSettings.defaultModel,
      models: model.imageSettings.models,
    },
    strictModelCheck: model.strictModelCheck,
  })
}

/** 白名单变化后，默认模型若已不在列表则重置（避免"默认不在可选项"） */
function onModelsChange(group: 'chat' | 'vision' | 'image') {
  const groupMap = {
    chat: model.chatSettings,
    vision: model.visionSettings,
    image: model.imageSettings,
  }
  const settings = groupMap[group]
  if (!settings.models.includes(settings.defaultModel)) {
    settings.defaultModel = settings.models[0] ?? ''
  }
}

defineExpose({ load, save })
</script>

<template>
  <el-form ref="formRef" :model="model" :rules="rules" :label-width="formLabelWidth">
    <!-- 聊天 / 视觉理解模型组 -->
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.config.ai.chatGroup') }}</span>
      </template>
      <el-form-item prop="chatSettings">
        <template #label>
          <span class="label-help">
            <span>{{ $t('system.config.ai.models') }}</span>
            <el-tooltip :content="$t('system.config.ai.modelsAddTip')" placement="top" effect="dark">
              <el-icon class="qtip"><QuestionFilled /></el-icon>
            </el-tooltip>
          </span>
        </template>
        <el-select
          v-model="model.chatSettings.models"
          multiple
          filterable
          allow-create
          default-first-option
          :placeholder="$t('system.config.ai.modelsPlaceholder')"
          class="ai-model-select"
          @change="onModelsChange('chat')"
        >
          <el-option v-for="m in model.chatSettings.models" :key="m" :label="m" :value="m" />
        </el-select>
      </el-form-item>
      <el-form-item v-if="model.chatSettings.models.length > 0" prop="chatSettings">
        <template #label>
          <span class="label-help">
            <span>{{ $t('system.config.ai.defaultModel') }}</span>
            <el-tooltip :content="$t('system.config.ai.defaultTip')" placement="top" effect="dark">
              <el-icon class="qtip"><QuestionFilled /></el-icon>
            </el-tooltip>
          </span>
        </template>
        <el-radio-group v-model="model.chatSettings.defaultModel">
          <el-radio v-for="m in model.chatSettings.models" :key="m" :value="m">
            {{ m }}
          </el-radio>
        </el-radio-group>
      </el-form-item>
      <div v-else class="form-tip">
        {{ $t('system.config.ai.emptyModelsTip') }}
      </div>
    </el-card>

    <!-- 视觉理解模型组 -->
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.config.ai.visionGroup') }}</span>
      </template>
      <el-form-item prop="visionSettings">
        <template #label>
          <span class="label-help">
            <span>{{ $t('system.config.ai.models') }}</span>
            <el-tooltip :content="$t('system.config.ai.visionTip')" placement="top" effect="dark">
              <el-icon class="qtip"><QuestionFilled /></el-icon>
            </el-tooltip>
          </span>
        </template>
        <el-select
          v-model="model.visionSettings.models"
          multiple
          filterable
          allow-create
          default-first-option
          :placeholder="$t('system.config.ai.modelsPlaceholder')"
          class="ai-model-select"
          @change="onModelsChange('vision')"
        >
          <el-option v-for="m in model.visionSettings.models" :key="m" :label="m" :value="m" />
        </el-select>
      </el-form-item>
      <el-form-item v-if="model.visionSettings.models.length > 0" prop="visionSettings">
        <template #label>
          <span class="label-help">
            <span>{{ $t('system.config.ai.defaultModel') }}</span>
            <el-tooltip :content="$t('system.config.ai.defaultTip')" placement="top" effect="dark">
              <el-icon class="qtip"><QuestionFilled /></el-icon>
            </el-tooltip>
          </span>
        </template>
        <el-radio-group v-model="model.visionSettings.defaultModel">
          <el-radio v-for="m in model.visionSettings.models" :key="m" :value="m">
            {{ m }}
          </el-radio>
        </el-radio-group>
      </el-form-item>
      <div v-else class="form-tip">
        {{ $t('system.config.ai.emptyModelsTip') }}
      </div>
    </el-card>

    <!-- 文生图模型组 -->
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.config.ai.imageGroup') }}</span>
      </template>
      <el-form-item prop="imageSettings">
        <template #label>
          <span class="label-help">
            <span>{{ $t('system.config.ai.models') }}</span>
          </span>
        </template>
        <el-select
          v-model="model.imageSettings.models"
          multiple
          filterable
          allow-create
          default-first-option
          :placeholder="$t('system.config.ai.modelsPlaceholder')"
          class="ai-model-select"
          @change="onModelsChange('image')"
        >
          <el-option v-for="m in model.imageSettings.models" :key="m" :label="m" :value="m" />
        </el-select>
      </el-form-item>
      <el-form-item v-if="model.imageSettings.models.length > 0" prop="imageSettings">
        <template #label>
          <span class="label-help">
            <span>{{ $t('system.config.ai.defaultModel') }}</span>
          </span>
        </template>
        <el-radio-group v-model="model.imageSettings.defaultModel">
          <el-radio v-for="m in model.imageSettings.models" :key="m" :value="m">
            {{ m }}
          </el-radio>
        </el-radio-group>
      </el-form-item>
      <div v-else class="form-tip">
        {{ $t('system.config.ai.emptyModelsTip') }}
      </div>
    </el-card>

    <!-- 白名单严格校验 -->
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.config.ai.checkPolicy') }}</span>
      </template>
      <el-form-item>
        <template #label>
          <span class="label-help">
            <span>{{ $t('system.config.ai.strictCheck') }}</span>
            <el-tooltip :content="$t('system.config.ai.strictCheckTip')" placement="top" effect="dark">
              <el-icon class="qtip"><QuestionFilled /></el-icon>
            </el-tooltip>
          </span>
        </template>
        <el-switch v-model="model.strictModelCheck" />
      </el-form-item>
    </el-card>
  </el-form>
</template>

<style scoped>
.form-tip {
  font-size: 12px;
  color: #999;
  margin-top: 5px;
  line-height: 1.4;
}
.label-help {
  display: inline-flex;
  align-items: center;
}
.setting-card {
  margin-bottom: 16px;
}
.setting-card :deep(.el-card__header) {
  font-weight: 600;
}
.ai-model-select {
  width: 100%;
}
</style>
