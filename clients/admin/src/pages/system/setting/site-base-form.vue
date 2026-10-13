<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { SiteBaseConfig } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { ConfigApi } from '@/api/generated/system'
import UploadText from '@/components/upload/UploadText.vue'

/** 基本信息配置子表单：自包含 model/rules/load/save，由父容器统一编排加载与保存 */
defineOptions({ name: 'SiteBaseForm' })

const configApi = createApi(ConfigApi)
const formRef = ref<FormInstance | null>(null)

// 定义校验规则
const rules: FormRules = {
  webName: [{ required: true, message: '请填写主站名称', trigger: 'blur' }],
  webUrl: [{ required: true, message: '请填写主站域名', trigger: 'blur' }],
  webVersion: [{ required: true, message: '请填写系统版本号', trigger: 'blur' }],
}

const model = reactive<Partial<SiteBaseConfig>>({
  webStatus: 0,
})

async function load() {
  const res = await configApi.apiAdminSystemConfigSiteBaseGet()
  Object.assign(model, (res.data as unknown as SiteBaseConfig) || {})
}

async function save() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) {
    throw new Error('表单校验未通过')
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
    webStatus: model.webStatus,
    webCloseReason: model.webCloseReason,
  }
  await configApi.apiAdminSystemConfigSiteBasePost(payload as SiteBaseConfig)
}

defineExpose({ load, save })
</script>

<template>
  <el-form ref="formRef" :model="model" :rules="rules" label-width="150px">
    <el-row :gutter="16">
      <el-col :span="12">
        <el-form-item prop="webName">
          <template #label>
            <span class="label-help">
              <span>主站名称</span>
              <el-tooltip content="网站的品牌名称，显示在系统页头与站点信息中" placement="top" effect="dark">
                <el-icon class="qtip"><QuestionFilled /></el-icon>
              </el-tooltip>
            </span>
          </template>
          <el-input v-model="model.webName" placeholder="任意字符，控制在255字符内" />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item prop="webUrl">
          <template #label>
            <span class="label-help">
              <span>主站域名</span>
              <el-tooltip content="网站对外访问地址，需以 http(s):// 开头" placement="top" effect="dark">
                <el-icon class="qtip"><QuestionFilled /></el-icon>
              </el-tooltip>
            </span>
          </template>
          <el-input v-model="model.webUrl" placeholder="必填，以http://开头" />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item prop="webLogo" label="主站LOGO">
          <UploadText v-model="model.webLogo" placeholder="请上传文件" exts="jpg,jpeg,png,gif,webp" :size="1024" />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item prop="webVersion">
          <template #label>
            <span class="label-help">
              <span>系统版本</span>
              <el-tooltip content="当前系统版本号，展示于页面页脚等信息处" placement="top" effect="dark">
                <el-icon class="qtip"><QuestionFilled /></el-icon>
              </el-tooltip>
            </span>
          </template>
          <el-input v-model="model.webVersion" placeholder="必填，系统版本号" />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item label="公司名称">
          <el-input v-model="model.webCompany" placeholder="可空，控制在128字符内" />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item label="通讯地址">
          <el-input v-model="model.webAddress" placeholder="可空，控制在128字符内" />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item label="联系电话">
          <el-input v-model="model.webTel" placeholder="可空，区号+电话号码" />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item label="传真号码">
          <el-input v-model="model.webFax" placeholder="可空，区号+传真号码" />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item label="管理员邮箱">
          <el-input v-model="model.webMail" placeholder="可空，电子邮箱格式" />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item label="主站备案号">
          <el-input v-model="model.webIcpRecord" placeholder="可空，控制在128字符内" />
        </el-form-item>
      </el-col>
      <el-col :span="12">
        <el-form-item>
          <template #label>
            <span class="label-help">
              <span>网站运行状态</span>
              <el-tooltip content="开启：前台站点可访问；关闭：访客看到「网站关闭原因」提示" placement="top" effect="dark">
                <el-icon class="qtip"><QuestionFilled /></el-icon>
              </el-tooltip>
            </span>
          </template>
          <el-switch v-model="model.webStatus" :active-value="0" :inactive-value="1" />
        </el-form-item>
      </el-col>
      <!-- 大段文本输入独占一行 -->
      <el-col :span="24">
        <el-form-item>
          <template #label>
            <span class="label-help">
              <span>网站关闭原因</span>
              <el-tooltip content="站点关闭状态下展示给访客的提示文案" placement="top" effect="dark">
                <el-icon class="qtip"><QuestionFilled /></el-icon>
              </el-tooltip>
            </span>
          </template>
          <el-input v-model="model.webCloseReason" type="textarea" :rows="3" maxlength="512" show-word-limit />
        </el-form-item>
      </el-col>
    </el-row>
  </el-form>
</template>

<style scoped>
.label-help {
	display: inline-flex;
	align-items: center;
}
</style>
