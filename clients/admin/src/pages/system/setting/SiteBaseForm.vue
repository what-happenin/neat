<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { SiteBaseConfig } from '@/api/generated/system'
import type { SiteBaseConfigExt } from '@/composables/useLayoutData'
import { QuestionFilled } from '@element-plus/icons-vue'
import { reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { ConfigApi } from '@/api/generated/system'
import ImageUpload from '@/components/upload/ImageUpload.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

/** 基本信息配置子表单：自包含 model/rules/load/save，由父容器统一编排加载与保存 */
defineOptions({ name: 'SiteBaseForm' })

const configApi = createApi(ConfigApi)
const formRef = ref<FormInstance | null>(null)
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()

// 定义校验规则
const rules: FormRules = {
  webName: [{ required: true, message: t('system.setting.site.validate.enterWebName'), trigger: 'blur' }],
  webUrl: [{ required: true, message: t('system.setting.site.validate.enterWebUrl'), trigger: 'blur' }],
  webVersion: [{ required: true, message: t('system.setting.site.validate.enterWebVersion'), trigger: 'blur' }],
}

const model = reactive<Partial<SiteBaseConfigExt>>({
  webStatus: 0,
  webAnnouncementEnabled: true,
})

async function load() {
  const res = await configApi.apiAdminSystemConfigSiteBaseGet()
  Object.assign(model, (res.data as unknown as SiteBaseConfigExt) || {})
}

async function save() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) {
    throw new Error(t('system.setting.site.validate.formInvalid'))
  }
  const payload = {
    webName: model.webName,
    webLogo: model.webLogo,
    webUrl: model.webUrl,
    webVersion: model.webVersion,
    webCompany: model.webCompany,
    webAddress: model.webAddress,
    webTel: model.webTel,
    webFax: model.webFax,
    webMail: model.webMail,
    webIcpRecord: model.webIcpRecord,
    webGonganRecord: model.webGonganRecord,
    webStatus: model.webStatus,
    webCloseReason: model.webCloseReason,
    webAnnouncementEnabled: model.webAnnouncementEnabled,
    seoTitle: model.seoTitle,
    seoKeywords: model.seoKeywords,
    seoDescription: model.seoDescription,
  }
  await configApi.apiAdminSystemConfigSiteBasePost(payload as SiteBaseConfig)
}

defineExpose({ load, save })
</script>

<template>
  <el-form ref="formRef" :model="model" :rules="rules" :label-width="formLabelWidth">
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.setting.site.basicInfo') }}</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item prop="webName">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.site.webName') }}</span>
                <el-tooltip :content="$t('system.setting.site.tips.webName')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.webName" :placeholder="$t('system.setting.site.placeholder.webName')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="webUrl">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.site.webUrl') }}</span>
                <el-tooltip :content="$t('system.setting.site.tips.webUrl')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.webUrl" :placeholder="$t('system.setting.site.placeholder.webUrl')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="webLogo" :label="$t('system.setting.site.webLogo')">
            <ImageUpload
              v-model="model.webLogo"
              action="/api/admin/system/uploads"
              :size="1024"
              :boxwh="120"
            />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="webVersion">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.site.webVersion') }}</span>
                <el-tooltip :content="$t('system.setting.site.tips.webVersion')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.webVersion" :placeholder="$t('system.setting.site.placeholder.webVersion')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item :label="$t('system.setting.site.webCompany')">
            <el-input v-model="model.webCompany" :placeholder="$t('system.setting.site.placeholder.optional128')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item :label="$t('system.setting.site.webAddress')">
            <el-input v-model="model.webAddress" :placeholder="$t('system.setting.site.placeholder.optional128')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item :label="$t('system.setting.site.webTel')">
            <el-input v-model="model.webTel" :placeholder="$t('system.setting.site.placeholder.webTel')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item :label="$t('system.setting.site.webFax')">
            <el-input v-model="model.webFax" :placeholder="$t('system.setting.site.placeholder.webFax')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.site.webMail') }}</span>
                <el-tooltip :content="$t('system.setting.site.tips.webMail')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.webMail" :placeholder="$t('system.setting.site.placeholder.webMail')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item :label="$t('system.setting.site.webIcpRecord')">
            <el-input v-model="model.webIcpRecord" :placeholder="$t('system.setting.site.placeholder.optional128')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item :label="$t('system.setting.site.webGonganRecord')">
            <el-input v-model="model.webGonganRecord" :placeholder="$t('system.setting.site.placeholder.webGonganRecord')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.site.webStatus') }}</span>
                <el-tooltip :content="$t('system.setting.site.tips.webStatus')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-switch v-model="model.webStatus" :active-value="0" :inactive-value="1" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.site.webAnnouncementEnabled') }}</span>
                <el-tooltip :content="$t('system.setting.site.tips.webAnnouncementEnabled')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-switch v-model="model.webAnnouncementEnabled" />
          </el-form-item>
        </el-col>
        <!-- 大段文本输入独占一行 -->
        <el-col :span="24">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.site.webCloseReason') }}</span>
                <el-tooltip :content="$t('system.setting.site.tips.webCloseReason')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.webCloseReason" type="textarea" :rows="3" maxlength="512" show-word-limit />
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>

    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.setting.site.seoSettings') }}</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item prop="seoTitle">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.site.seoTitle') }}</span>
                <el-tooltip :content="$t('system.setting.site.tips.seoTitle')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.seoTitle" maxlength="128" :placeholder="$t('system.setting.site.placeholder.seoTitle')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="seoKeywords">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.site.seoKeywords') }}</span>
                <el-tooltip :content="$t('system.setting.site.tips.seoKeywords')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.seoKeywords" maxlength="255" :placeholder="$t('system.setting.site.placeholder.seoKeywords')" />
          </el-form-item>
        </el-col>
        <!-- 大段描述独占一行 -->
        <el-col :span="24">
          <el-form-item prop="seoDescription">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.site.seoDescription') }}</span>
                <el-tooltip :content="$t('system.setting.site.tips.seoDescription')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input
              v-model="model.seoDescription"
              type="textarea"
              :rows="2"
              maxlength="512"
              show-word-limit
              :placeholder="$t('system.setting.site.placeholder.seoDescription')"
            />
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
