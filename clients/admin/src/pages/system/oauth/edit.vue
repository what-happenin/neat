<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { OAuthProvidersEditDto } from '@/api/generated/system'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { OAuthProviderApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import ImageUpload from '@/components/upload/ImageUpload.vue'

/** 补上 element-plus 的全局属性 $message 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 授权平台表单模型：生成 DTO（字段可空）+ 页面既有的 id / createdBy / createdTime；文本字段允许 null（页面默认值） */
type OAuthFormModel = Omit<Partial<OAuthProvidersEditDto>, 'title' | 'clientId' | 'clientSecret'> & {
  id: number
  title: string | null
  clientId: string | null
  clientSecret: string | null
  createdBy: string | null
  createdTime: string | null
}

/*
  页面：授权平台编辑（独立页）
  说明：含图标上传且字段较多，保留独立页形态（见《需求-前端新骨架定稿与组件标准化》D-1）。
*/
const props = withDefaults(defineProps<{
  id?: number | string
}>(), {
  id: 0,
})
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const editFormRef = ref<FormInstance | null>(null)
const oauthApi = createApi(OAuthProviderApi)

const pageTitle = computed(() => (Number(props.id) > 0 ? '编辑授权' : '新增授权'))

// 默认模型工厂
function createDefaultModel(id = 0): OAuthFormModel {
  return {
    id,
    provider: 'qq',
    type: 'web',
    title: null,
    imgUrl: null,
    clientId: null,
    clientSecret: null,
    sortOrder: 99,
    status: 0,
    createdBy: null,
    createdTime: null,
  }
}

const datas = reactive<{
  loading: boolean
  model: OAuthFormModel
  rules: FormRules
}>({
  loading: false,
  model: createDefaultModel(props.id as number),
  rules: {
    provider: [
      { required: true, message: '请选择接入平台', trigger: 'change' },
    ],
    type: [
      { required: true, message: '请选择应用类型', trigger: 'change' },
    ],
    title: [
      { required: true, message: '请输入标题名称', trigger: 'blur' },
    ],
    clientId: [
      { required: true, message: '请输入开放平台提供的AppId', trigger: 'blur' },
    ],
    clientSecret: [
      // 编辑时留空表示不修改（后端会保留原值）；新增时必填
      {
        validator: (_rule: unknown, value: string | null, callback: (error?: Error) => void) => {
          if (datas.model.id > 0 || value)
            return callback()
          callback(new Error('请输入开放平台提供的AppSecret'))
        },
        trigger: 'blur',
      },
    ],
    sortOrder: [
      { required: true, message: '请输入排序数字', trigger: 'blur' },
    ],
  },
})

// 初始化数据
async function initData() {
  if (!props.id)
    return

  datas.loading = true
  try {
    // 生成客户端 returnRaw 模式返回原始 AxiosResponse，这里按响应体形状收窄（运行期不变）
    const res = await oauthApi.apiAdminOauthProvidersIdGet(Number(props.id)).then(res => res.data as unknown as OAuthFormModel)
    Object.assign(datas.model, res)
    // 详情接口只返回掩码：不回填输入框，保持为空表示“不修改”
    if (datas.model.clientSecret === '******')
      datas.model.clientSecret = null
  }
  finally {
    datas.loading = false
  }
}

// 提交表单
function submitForm() {
  editFormRef.value?.validate(async (valid) => {
    if (!valid)
      return
    datas.loading = true
    try {
      if (datas.model.id > 0) {
        await oauthApi.apiAdminOauthProvidersIdPut(datas.model.id, datas.model as unknown as OAuthProvidersEditDto)
        proxy.$message.success('修改授权平台已成功')
        proxy.$nav.linkUrl('/system/oauth/list')
      }
      else {
        await oauthApi.apiAdminOauthProvidersPost(datas.model as unknown as OAuthProvidersEditDto)
        proxy.$message.success('新增授权平台已成功')
        editFormRef.value?.resetFields()
      }
    }
    catch {
      // 错误提示由 http.js 统一处理
    }
    finally {
      datas.loading = false
    }
  })
}

onMounted(() => {
  initData()
})
</script>

<template>
  <PageContainer>
    <PageForm :title="pageTitle">
      <el-form
        ref="editFormRef"
        v-loading="datas.loading"
        :model="datas.model"
        :rules="datas.rules"
        label-width="120px"
        @submit.prevent
      >
        <el-row :gutter="24">
          <el-col :xs="24" :md="12">
            <el-form-item label="是否启用">
              <el-switch v-model="datas.model.status" :active-value="0" :inactive-value="1" />
            </el-form-item>
            <el-form-item prop="provider" label="开放平台">
              <el-radio-group v-model="datas.model.provider">
                <el-radio-button value="qq">
                  QQ互联
                </el-radio-button>
                <el-radio-button value="wechat">
                  微信
                </el-radio-button>
                <el-radio-button value="github">
                  GitHub
                </el-radio-button>
                <el-radio-button value="google">
                  Google
                </el-radio-button>
              </el-radio-group>
            </el-form-item>
            <el-form-item prop="type" label="应用类型">
              <el-radio-group v-model="datas.model.type">
                <el-radio-button value="web">
                  网页
                </el-radio-button>
              </el-radio-group>
            </el-form-item>
            <el-form-item prop="title" label="标题名称">
              <el-input v-model="datas.model.title" placeholder="必填，128字符内" />
            </el-form-item>
            <el-form-item prop="sortOrder" label="排序数字">
              <el-input v-model="datas.model.sortOrder" placeholder="数字越小越排前" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :md="12">
            <el-form-item label="显示图标">
              <ImageUpload v-model="datas.model.imgUrl" action="/api/admin/system/uploads" />
            </el-form-item>
            <el-form-item prop="clientId" label="AppId">
              <el-input v-model="datas.model.clientId" placeholder="必填，开放平台提供的AppId" />
            </el-form-item>
            <el-form-item prop="clientSecret" label="AppSecret">
              <el-input v-model="datas.model.clientSecret" :placeholder="datas.model.id > 0 ? '留空表示不修改' : '必填，开放平台提供的AppKey'" />
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" label="创建时间">
              {{ datas.model.createdBy }} {{ datas.model.createdTime }}
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>

      <template #footer>
        <el-button type="primary" :loading="datas.loading" @click="submitForm">
          确认保存
        </el-button>
        <el-button plain @click="$nav.back()">
          返回上一页
        </el-button>
      </template>
    </PageForm>
  </PageContainer>
</template>
