<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { StorageConfig } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { ConfigApi } from '@/api/generated/system'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

/** 上传设置配置子表单：文件类型/大小/尺寸/缩略图/水印（存储介质由服务器静态配置决定，不在此设置） */
defineOptions({ name: 'StorageForm' })

const configApi = createApi(ConfigApi)
const formRef = ref<FormInstance | null>(null)
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()

const rules: FormRules = {
  filePath: [{ required: true, message: t('system.setting.storage.validate.enterFilePath'), trigger: 'blur' }],
  fileExtension: [{ required: true, message: t('system.setting.storage.validate.enterFileExtension'), trigger: 'blur' }],
}

const model = reactive<Partial<StorageConfig>>({
  fileSave: 2,
  fileRemote: 0,
  watermarkType: 0,
})

async function load() {
  const res = await configApi.apiAdminSystemConfigStorageGet()
  const data = (res.data as unknown as StorageConfig) || {}
  Object.assign(model, data)
}

async function save() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) {
    throw new Error(t('system.setting.storage.validate.formInvalid'))
  }
  const {
    filePath,
    fileSave,
    fileRemote,
    fileExtension,
    videoExtension,
    attachSize,
    videoSize,
    imgSize,
    imgMaxHeight,
    imgMaxWidth,
    thumbnailHeight,
    thumbnailWidth,
    thumbnailMode,
    watermarkType,
    watermarkPosition,
    watermarkPic,
    watermarkImgQuality,
    watermarkTransparency,
    watermarkFont,
    watermarkText,
    watermarkFontSize,
  } = model
  const payload = {
    filePath,
    fileSave,
    fileRemote,
    fileExtension,
    videoExtension,
    attachSize,
    videoSize,
    imgSize,
    imgMaxHeight,
    imgMaxWidth,
    thumbnailHeight,
    thumbnailWidth,
    thumbnailMode,
    watermarkType,
    watermarkPosition,
    watermarkPic,
    watermarkImgQuality,
    watermarkTransparency,
    watermarkFont,
    watermarkText,
    watermarkFontSize,
  }
  await configApi.apiAdminSystemConfigStoragePost(payload)
}

defineExpose({ load, save })
</script>

<template>
  <el-form ref="formRef" :model="model" :rules="rules" :label-width="formLabelWidth">
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.setting.storage.title') }}</span>
      </template>
      <el-row :gutter="16">
        <!-- 存储介质说明：由服务器静态配置决定，后台不可切换 -->
        <el-col :span="24">
          <el-alert
            type="info"
            :closable="false"
            show-icon
            :title="$t('system.setting.storage.alert.fileServer')"
            style="margin-bottom: 8px;"
          />
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="fileSave">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.storage.fileSave') }}</span>
                <el-tooltip :content="$t('system.setting.storage.tips.fileSave')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-select v-model="model.fileSave" :placeholder="$t('common.placeholder.select')" style="width: 100%;">
              <el-option :label="t('system.setting.storage.dailyDir')" :value="1" />
              <el-option :label="t('system.setting.storage.ymdDir')" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>

        <el-col :xs="24" :sm="12">
          <el-form-item prop="filePath" :label="$t('system.setting.storage.filePath')">
            <el-input v-model="model.filePath" :placeholder="$t('system.setting.storage.placeholder.filePath')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.storage.editorImage') }}</span>
                <el-tooltip :content="$t('system.setting.storage.tips.editorImage')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.fileRemote">
              <el-radio-button :value="0">
                {{ $t('system.setting.storage.disableDownload') }}
              </el-radio-button>
              <el-radio-button :value="1">
                {{ $t('system.setting.storage.autoDownload') }}
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="fileExtension">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.storage.fileExtension') }}</span>
                <el-tooltip :content="$t('system.setting.storage.tips.fileExtension')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.fileExtension" :placeholder="$t('system.setting.storage.placeholder.fileExtension')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="videoExtension">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.storage.videoExtension') }}</span>
                <el-tooltip :content="$t('system.setting.storage.tips.videoExtension')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.videoExtension" :placeholder="$t('system.setting.storage.placeholder.videoExtension')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="attachSize">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.storage.attachSize') }}</span>
                <el-tooltip :content="$t('system.setting.storage.tips.attachSize')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.attachSize" :placeholder="$t('system.setting.storage.placeholder.sizeKb')">
              <template #append>
                KB
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="videoSize">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.storage.videoSize') }}</span>
                <el-tooltip :content="$t('system.setting.storage.tips.videoSize')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.videoSize" :placeholder="$t('system.setting.storage.placeholder.sizeKb')">
              <template #append>
                KB
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="imgSize">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.storage.imgSize') }}</span>
                <el-tooltip :content="$t('system.setting.storage.tips.imgSize')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.imgSize" :placeholder="$t('system.setting.storage.placeholder.sizeKb')">
              <template #append>
                KB
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <!-- 组合尺寸输入独占一行 -->
        <el-col :span="24">
          <el-form-item :label="$t('system.setting.storage.imgMaxSize')">
            <el-col :span="11">
              <el-form-item prop="imgMaxHeight">
                <el-input v-model="model.imgMaxHeight" style="width:100%;" :placeholder="$t('system.setting.storage.placeholder.height')">
                  <template #append>
                    {{ $t('system.setting.storage.append.hPx') }}
                  </template>
                </el-input>
              </el-form-item>
            </el-col>
            <el-col class="line" :span="2">
              *
            </el-col>
            <el-col :span="11">
              <el-form-item prop="imgMaxWidth">
                <el-input v-model="model.imgMaxWidth" style="width:100%;" :placeholder="$t('system.setting.storage.placeholder.width')">
                  <template #append>
                    {{ $t('system.setting.storage.append.wPx') }}
                  </template>
                </el-input>
              </el-form-item>
            </el-col>
          </el-form-item>
        </el-col>
        <!-- 组合尺寸输入独占一行 -->
        <el-col :span="24">
          <el-form-item :label="$t('system.setting.storage.thumbnailSize')">
            <el-col :span="11">
              <el-form-item prop="thumbnailHeight">
                <el-input v-model="model.thumbnailHeight" style="width:100%;" :placeholder="$t('system.setting.storage.placeholder.height')">
                  <template #append>
                    {{ $t('system.setting.storage.append.hPx') }}
                  </template>
                </el-input>
              </el-form-item>
            </el-col>
            <el-col class="line" :span="2">
              *
            </el-col>
            <el-col :span="11">
              <el-form-item prop="thumbnailWidth">
                <el-input v-model="model.thumbnailWidth" style="width:100%;" :placeholder="$t('system.setting.storage.placeholder.width')">
                  <template #append>
                    {{ $t('system.setting.storage.append.wPx') }}
                  </template>
                </el-input>
              </el-form-item>
            </el-col>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="thumbnailMode">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.storage.thumbnailMode') }}</span>
                <el-tooltip :content="$t('system.setting.storage.tips.thumbnailMode')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.thumbnailMode">
              <el-radio-button value="Cut">
                {{ $t('system.setting.storage.cropCenter') }}
              </el-radio-button>
              <el-radio-button value="HW">
                {{ $t('system.setting.storage.padBoth') }}
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>

        <!-- 水印设置：types 1/2 分别配文字/图片水印，此处按需展开 -->
        <el-col :span="24">
          <el-form-item prop="watermarkType">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.storage.watermarkType') }}</span>
                <el-tooltip :content="$t('system.setting.storage.tips.watermarkType')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.watermarkType">
              <el-radio-button :value="0">
                {{ $t('system.setting.storage.watermarkDisabled') }}
              </el-radio-button>
              <el-radio-button :value="1">
                {{ $t('system.setting.storage.watermarkText') }}
              </el-radio-button>
              <el-radio-button :value="2">
                {{ $t('system.setting.storage.watermarkImage') }}
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <el-col :span="24">
          <el-form-item v-if="model.watermarkType === 1" prop="watermarkText">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.storage.watermarkTextLabel') }}</span>
                <el-tooltip :content="$t('system.setting.storage.tips.watermarkText')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.watermarkText" :placeholder="$t('system.setting.storage.placeholder.watermarkText')" />
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>
  </el-form>
</template>

<style scoped>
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
</style>
