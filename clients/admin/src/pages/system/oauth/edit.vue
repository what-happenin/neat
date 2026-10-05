<script setup>
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { OAuthProviderApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import UploadImage from '@/components/upload/UploadImage.vue'

/*
  页面：授权平台编辑（独立页）
  说明：含图标上传且字段较多，保留独立页形态（见《需求-前端新骨架定稿与组件标准化》D-1）。
*/
const props = defineProps({
  id: { type: [Number, String], default: 0 },
})
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)
const oauthApi = createApi(OAuthProviderApi)

const pageTitle = computed(() => (Number(props.id) > 0 ? '编辑授权' : '新增授权'))

// 默认模型工厂
function createDefaultModel(id = 0) {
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

const datas = reactive({
  loading: false,
  model: createDefaultModel(props.id),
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
      { required: true, message: '请输入开放平台提供的AppSecret', trigger: 'blur' },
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
    const res = await oauthApi.apiAdminOauthProvidersIdGet(Number(props.id)).then(res => res.data)
    Object.assign(datas.model, res)
  }
  finally {
    datas.loading = false
  }
}

// 提交表单
function submitForm() {
  editFormRef.value.validate(async (valid) => {
    if (!valid)
      return
    datas.loading = true
    try {
      if (datas.model.id > 0) {
        await oauthApi.apiAdminOauthProvidersIdPut(datas.model.id, datas.model)
        proxy.$message.success('修改授权平台已成功')
        proxy.$common.linkUrl('/system/oauth/list')
      }
      else {
        await oauthApi.apiAdminOauthProvidersPost(datas.model)
        proxy.$message.success('新增授权平台已成功')
        editFormRef.value.resetFields()
      }
    }
    catch (e) {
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
  <PageContainer :breadcrumbs="[{ title: '系统功能' }, { title: pageTitle }]">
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
              <UploadImage v-model="datas.model.imgUrl" />
            </el-form-item>
            <el-form-item prop="clientId" label="AppId">
              <el-input v-model="datas.model.clientId" placeholder="必填，开放平台提供的AppId" />
            </el-form-item>
            <el-form-item prop="clientSecret" label="AppSecret">
              <el-input v-model="datas.model.clientSecret" placeholder="必填，开放平台提供的AppKey" />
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
        <el-button plain @click="$common.back()">
          返回上一页
        </el-button>
      </template>
    </PageForm>
  </PageContainer>
</template>
