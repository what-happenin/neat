<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { IdentityUsersEditDto } from '@/api/generated/system'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import type { EnumItem } from '@/stores/enums'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi, OrgApi, RoleApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import UploadImage from '@/components/upload/UploadImage.vue'
import { useEnumStore } from '@/stores/enums'
import { Validators } from '@/utils/shared'

/** 补上 element-plus 的全局属性 $message/$common 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $common: { linkUrl: (path: string) => void }
}

/** 异步验证器回调（与 element-plus / async-validator 兼容） */
type ValidateCallback = (error?: string | Error) => void

/** 枚举项（后端可能额外返回 tagType） */
type EnumOption = EnumItem & { tagType?: string }

/** 角色下拉选项 */
interface RoleOption {
  id: number
  title?: string
}

/** 账号编辑表单模型 */
interface UserFormModel {
  id: number
  userId: number
  userName: string | null
  email: string | null
  phone: string | null
  password: string | null
  roleId: number | null
  orgId: number | null
  status: number
  avatar: string | null
  realName: string | null
  isAudit: number
  addTime: string | null
  lastIp: string | null
  lastTime: string | null
}

/*
  页面：账号编辑（独立页）
  说明：字段较多，保留独立页形态（见《需求-前端新骨架定稿与组件标准化》D-1），迁到 PageContainer + PageForm。
*/
const props = defineProps({
  id: {
    type: [Number, String],
    default: 0,
  },
})
const proxy = getCurrentInstance()!.proxy as PageProxy
const formRef = ref<FormInstance>()
const statusOptions = ref<EnumOption[]>([])
const enumStore = useEnumStore()
const identityUserApi = createApi(IdentityUserApi)
const roleApi = createApi(RoleApi)
const orgApi = createApi(OrgApi)

const pageTitle = computed(() => (Number(props.id) > 0 ? '编辑账号' : '新增账号'))

// 默认模型工厂
function createDefaultModel(id = 0): UserFormModel {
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

const datas = reactive({
  loading: false,
  roleList: [] as RoleOption[],
  orgList: [] as DropdownSelectNode[],
  model: createDefaultModel(Number(props.id) || 0),
  rules: {
    userName: [
      { required: true, message: '请输入登录用户名', trigger: 'blur' },
      { min: 3, max: 128, message: '长度在 3 到 128 个字符', trigger: 'blur' },
    ],
    email: [Validators.email],
    phone: [Validators.phone],
    password: [
      {
        required: !props.id,
        validator: (_rule: unknown, value: string | null, callback: ValidateCallback) => {
          // 新增模式：必填
          if (!props.id && !value) {
            return callback(new Error('请输入登录密码'))
          }
          // 编辑模式：输入了密码则校验复杂度
          if (value) {
            if (!Validators.passwordMedium.pattern.test(value)) {
              return callback(new Error(Validators.passwordMedium.message))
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

// 监听ID变化，动态控制密码必填校验
watch(() => props.id, (val) => {
  if (datas.rules.password && datas.rules.password[0]) {
    datas.rules.password[0].required = !val
  }
})

// 初始化数据
async function initData() {
  datas.loading = true
  try {
    const promises: Promise<unknown>[] = [
      roleApi.apiAdminIdentityRolesViewTopGet(500).then((r) => { datas.roleList = (r.data as unknown as RoleOption[]) }),
      orgApi.apiAdminIdentityOrgTreeGet(undefined, true, undefined).then((r) => { datas.orgList = (r.data as unknown as DropdownSelectNode[]) || [] }),
      enumStore.getEnum('UserAccountStatus').then((res) => { statusOptions.value = res }),
    ]

    if (props.id) {
      promises.push(identityUserApi.apiAdminIdentityIdentityUsersIdGet(Number(props.id)).then((r) => { datas.model = r.data as unknown as UserFormModel }))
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
  // setup 阶段组件实例必然存在，断言仅为通过类型检查，运行期不变
  formRef.value!.validate(async (valid) => {
    if (!valid)
      return
    const payload = { ...datas.model }
    const isEdit = payload.id > 0
    datas.loading = true

    try {
      // 表单模型与生成 DTO 形状兼容（status 为数字枚举），断言仅用于通过类型检查，发送内容不变
      if (isEdit) {
        await identityUserApi.apiAdminIdentityIdentityUsersIdPut(payload.id, payload as unknown as IdentityUsersEditDto)
        proxy.$message.success('修改成功')
        proxy.$common.linkUrl('/identity/user/list')
      }
      else {
        await identityUserApi.apiAdminIdentityIdentityUsersPost(payload as unknown as IdentityUsersEditDto)
        proxy.$message.success('新增成功')
        formRef.value!.resetFields()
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
  <PageContainer :breadcrumbs="[{ title: '系统管理' }, { title: pageTitle }]">
    <PageForm :title="pageTitle">
      <el-form
        ref="formRef"
        v-loading="datas.loading"
        :model="datas.model"
        :rules="datas.rules"
        label-width="120px"
      >
        <el-row :gutter="24">
          <el-col :xs="24" :md="12">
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
              <el-input v-model="datas.model.password" show-password placeholder="登录密码，不修改请留空" autocomplete="new-password" />
            </el-form-item>
            <el-form-item v-else prop="password" label="登录密码">
              <el-input v-model="datas.model.password" show-password placeholder="必填，至少8位含字母和数字" autocomplete="new-password" />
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
          <el-col :xs="24" :md="12">
            <el-form-item label="上传头像">
              <UploadImage v-model="datas.model.avatar" action="/api/admin/system/uploads" />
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
                <el-radio-button v-for="opt in statusOptions" :key="opt.value" :value="opt.value">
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
