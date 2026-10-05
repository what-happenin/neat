<script setup>
import { QuestionFilled } from '@element-plus/icons-vue'
import { getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi, OrgApi, RoleApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import FormBox from '@/components/layout/FormBox.vue'
import UploadImage from '@/components/upload/UploadImage.vue'
import { useEnumStore } from '@/stores/enums'
import { Validators } from '@/utils/shared'

// 接收props传值
const props = defineProps({
  id: {
    type: [Number, String],
    default: 0,
  },
})
// 获取全局属性
const { proxy } = getCurrentInstance()
// Ref对象
const editFormRef = ref(null)
const statusOptions = ref([])
const enumStore = useEnumStore()
const identityUserApi = createApi(IdentityUserApi)
const roleApi = createApi(RoleApi)
const orgApi = createApi(OrgApi)

// 默认模型工厂
function createDefaultModel(id = 0) {
  return {
    id,
    userId: 0,
    userName: null,
    email: null,
    phone: null,
    password: null,
    roleId: null,
    orgId: null,
    status: 0,
    avatar: null,
    realName: null,
    isAudit: 0,
    addTime: null,
    lastIp: null,
    lastTime: null,
  }
}

// 定义页面属性
const datas = reactive({
  loading: false,
  roleList: [], // 角色列表
  orgList: [], // 组织列表
  model: createDefaultModel(props.id),
  rules: {
    userName: [
      { required: true, message: '请输入登录用户名', trigger: 'blur' },
      { min: 3, max: 128, message: '长度在 3 到 128 个字符', trigger: 'blur' },
    ],
    email: [
      Validators.email,
    ],
    phone: [
      Validators.phone,
    ],
    password: [
      {
        required: !props.id,
        validator: (rule, value, callback) => {
          // 新增模式：必填
          if (!props.id && !value) {
            return callback(new Error('请输入登录密码'))
          }
          // 编辑模式：如果输入了密码，则必须符合复杂度要求
          if (value) {
            if (!Validators.passwordComplexity.pattern.test(value)) {
              return callback(new Error(Validators.passwordComplexity.message))
            }
          }
          callback()
        },
        trigger: 'blur',
      },
    ],
    roleId: [
      { required: true, message: '请选择管理角色', trigger: 'change' },
    ],
  },
})

// 监听ID变化，动态控制密码必填校验的小红点
watch(() => props.id, (val) => {
  if (datas.rules.password && datas.rules.password[0]) {
    datas.rules.password[0].required = !val
  }
})

// 初始化数据
async function initData() {
  datas.loading = true
  try {
    const promises = [
      roleApi.apiAdminIdentityRolesViewTopGet(500).then(res => datas.roleList = res.data),
      orgApi.apiAdminIdentityOrgTreeGet(undefined, true, undefined).then(res => datas.orgList = res.data || []),
      enumStore.getEnum('UserAccountStatus').then(res => statusOptions.value = res),
    ]

    if (props.id) {
      promises.push(identityUserApi.apiAdminIdentityIdentityUsersIdGet(props.id).then(res => datas.model = res.data))
    }

    await Promise.all(promises)
  }
  catch (e) {
    console.error(e)
  }
  finally {
    datas.loading = false
  }
}

// 提交表单
function submitForm() {
  // 调用组件验证表单
  editFormRef.value.form.validate(async (valid) => {
    if (valid) {
      const payload = { ...datas.model }
      const isEdit = payload.id > 0
      datas.loading = true

      try {
        if (isEdit) {
          await identityUserApi.apiAdminIdentityIdentityUsersIdPut(payload.id, payload)
          proxy.$message.success('修改成功')
          proxy.$common.linkUrl('/identity/user/list')
        }
        else {
          await identityUserApi.apiAdminIdentityIdentityUsersPost(payload)
          proxy.$message.success('新增成功')
          editFormRef.value.form.resetFields()
        }
      }
      catch (e) {
        // error handled
      }
      finally {
        datas.loading = false
      }
    }
  })
}

// 运行初始化
onMounted(() => {
  initData()
})
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统管理' }, { title: '编辑管理员' }]" />
    <div class="content-box">
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content">
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="roleId">
                  <template #label>
                    <span class="label-help">
                      <span>管理角色</span>
                      <el-tooltip content="决定用户在系统中的功能操作权限 (Role)" placement="top" effect="dark">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-select v-model="datas.model.roleId" placeholder="请选择...">
                    <el-option
                      v-for="item in datas.roleList"
                      :key="item.id"
                      :label="item.title"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
                <el-form-item prop="orgId">
                  <template #label>
                    <span class="label-help">
                      <span>归属组织</span>
                      <el-tooltip content="决定用户的数据查看与管理范围 (Organization)" placement="top" effect="dark">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <DropdownSelect
                    v-model="datas.model.orgId"
                    :data="datas.orgList"
                    :props-options="{ label: 'name' }"
                    placeholder="请选择组织"
                    :clearable="true"
                  />
                </el-form-item>
                <el-form-item prop="userName">
                  <template #label>
                    <span class="label-help">
                      <span>用户名</span>
                      <el-tooltip content="用于系统登录的唯一账号 (User Name)" placement="top" effect="dark">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-input v-model="datas.model.userName" placeholder="唯一名称，不可重复" />
                </el-form-item>
                <el-form-item v-if="datas.model.id > 0" prop="password" label="登录密码">
                  <el-input v-model="datas.model.password" show-password placeholder="登录密码,不修改请留空" autocomplete="new-password" />
                </el-form-item>
                <el-form-item v-else prop="password" label="登录密码">
                  <el-input v-model="datas.model.password" show-password placeholder="必填，8位以上含大小写字母数字及符号" autocomplete="new-password" />
                </el-form-item>
                <el-form-item prop="realName" label="真实姓名">
                  <el-input v-model="datas.model.realName" placeholder="非必填，可空" />
                </el-form-item>
                <el-form-item prop="email" label="电子邮箱">
                  <el-input v-model="datas.model.email" placeholder="非必填，电子邮箱不可重复" />
                </el-form-item>
                <el-form-item prop="phone" label="手机号码">
                  <el-input v-model="datas.model.phone" placeholder="非必填，手机号不可重复" />
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="上传头像">
                  <UploadImage v-model="datas.model.avatar" />
                </el-form-item>

                <el-form-item>
                  <template #label>
                    <span class="label-help">
                      <span>账号状态</span>
                      <el-tooltip content="禁用后该用户将无法登录系统 (Status)" placement="top" effect="dark">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-radio-group v-model="datas.model.status">
                    <el-radio-button v-for="opt in statusOptions" :key="opt.value" :label="opt.value">
                      {{ opt.label }}
                    </el-radio-button>
                  </el-radio-group>
                </el-form-item>
                <el-form-item>
                  <template #label>
                    <span class="label-help">
                      <span>发布需审核</span>
                      <el-tooltip content="开启后，该用户发布的内容需上级审核通过后才可见 (Audit)" placement="top" effect="dark">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-switch v-model="datas.model.isAudit" :active-value="1" :inactive-value="0" />
                </el-form-item>
                <template v-if="datas.model.id > 0">
                  <el-form-item label="注册时间">
                    {{ datas.model.addTime }}
                  </el-form-item>
                  <el-form-item v-if="datas.model.lastTime" label="最后登录时间">
                    {{ datas.model.lastTime }}
                  </el-form-item>
                  <el-form-item v-if="datas.model.lastIp" label="最后登录IP">
                    {{ datas.model.lastIp }}
                  </el-form-item>
                </template>
              </el-col>
            </el-row>
          </div>
        </el-tab-pane>
      </FormBox>
    </div>

    <div class="footer-box">
      <div class="footer-btn">
        <el-button type="primary" :loading="datas.loading" @click="submitForm">
          确认保存
        </el-button>
        <el-button plain @click="$common.back()">
          返回上一页
        </el-button>
      </div>
    </div>
  </div>
</template>

<style scoped>
.label-help {
  display: inline-flex;
  align-items: center;
}
.label-help .qtip {
  margin-left: 4px;
  cursor: help;
  color: var(--el-text-color-secondary);
  font-size: 14px;
}
</style>
