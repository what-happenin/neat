<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { IdentityUsersEditDto } from '@/api/generated/system'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import type { EnumItem } from '@/stores/enums'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi, OrgApi, RoleApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import ImageUpload from '@/components/upload/ImageUpload.vue'
import { useEnumStore } from '@/stores/enums'
import { Validators } from '@/utils/validate'

/** 补上 element-plus 的全局属性 $message/$nav 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $nav: { linkUrl: (path: string) => void }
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
const { t } = useI18n()
const formRef = ref<FormInstance>()
const statusOptions = ref<EnumOption[]>([])
const enumStore = useEnumStore()
const identityUserApi = createApi(IdentityUserApi)
const roleApi = createApi(RoleApi)
const orgApi = createApi(OrgApi)

const pageTitle = computed(() => (Number(props.id) > 0 ? t('identity.user.dialog.editTitle') : t('identity.user.dialog.addTitle')))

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
      { required: true, message: t('identity.user.validate.inputUserName'), trigger: 'blur' },
      { min: 3, max: 128, message: t('identity.user.validate.userNameLength'), trigger: 'blur' },
    ],
    email: [Validators.email],
    phone: [Validators.phone],
    password: [
      {
        required: !props.id,
        validator: (_rule: unknown, value: string | null, callback: ValidateCallback) => {
          // 新增模式：必填
          if (!props.id && !value) {
            return callback(new Error(t('identity.user.validate.inputPassword')))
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
      { required: true, message: t('identity.user.validate.selectRole'), trigger: 'change' },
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
        proxy.$message.success(t('identity.user.tips.saveSuccess'))
        proxy.$nav.linkUrl('/identity/user/list')
      }
      else {
        await identityUserApi.apiAdminIdentityIdentityUsersPost(payload as unknown as IdentityUsersEditDto)
        proxy.$message.success(t('identity.user.tips.addSuccess'))
        proxy.$nav.linkUrl('/identity/user/list')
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
                  <span>{{ $t('identity.user.managerRole') }}</span>
                  <el-tooltip :content="$t('identity.user.tips.rolePermission')" placement="top" effect="dark">
                    <el-icon class="qtip"><QuestionFilled /></el-icon>
                  </el-tooltip>
                </span>
              </template>
              <el-select v-model="datas.model.roleId" :placeholder="$t('identity.user.placeholder.selectRole')">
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
                  <span>{{ $t('identity.user.org') }}</span>
                  <el-tooltip :content="$t('identity.user.tips.orgScope')" placement="top" effect="dark">
                    <el-icon class="qtip"><QuestionFilled /></el-icon>
                  </el-tooltip>
                </span>
              </template>
              <DropdownSelect
                v-model="datas.model.orgId"
                :data="datas.orgList"
                :props-options="{ label: 'name' }"
                :placeholder="$t('identity.user.placeholder.selectOrg')"
                :clearable="true"
              />
            </el-form-item>
            <el-form-item prop="userName">
              <template #label>
                <span class="label-help">
                  <span>{{ $t('identity.user.userName') }}</span>
                  <el-tooltip :content="$t('identity.user.tips.userNameTip')" placement="top" effect="dark">
                    <el-icon class="qtip"><QuestionFilled /></el-icon>
                  </el-tooltip>
                </span>
              </template>
              <el-input v-model="datas.model.userName" :placeholder="$t('identity.user.placeholder.userName')" />
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" prop="password" :label="$t('identity.user.password')">
              <el-input v-model="datas.model.password" show-password :placeholder="$t('identity.user.placeholder.passwordEdit')" autocomplete="new-password" />
            </el-form-item>
            <el-form-item v-else prop="password" :label="$t('identity.user.password')">
              <el-input v-model="datas.model.password" show-password :placeholder="$t('identity.user.placeholder.passwordAdd')" autocomplete="new-password" />
            </el-form-item>
            <el-form-item prop="realName" :label="$t('identity.user.realName')">
              <el-input v-model="datas.model.realName" :placeholder="$t('identity.user.placeholder.realName')" />
            </el-form-item>
            <el-form-item prop="email" :label="$t('identity.user.email')">
              <el-input v-model="datas.model.email" :placeholder="$t('identity.user.placeholder.email')" />
            </el-form-item>
            <el-form-item prop="phone" :label="$t('identity.user.phone')">
              <el-input v-model="datas.model.phone" :placeholder="$t('identity.user.placeholder.phone')" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :md="12">
            <el-form-item :label="$t('identity.user.uploadAvatar')">
              <ImageUpload v-model="datas.model.avatar" action="/api/admin/system/uploads" />
            </el-form-item>

            <el-form-item>
              <template #label>
                <span class="label-help">
                  <span>{{ $t('identity.user.accountStatus') }}</span>
                  <el-tooltip :content="$t('identity.user.tips.statusTip')" placement="top" effect="dark">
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
                  <span>{{ $t('identity.user.publishAudit') }}</span>
                  <el-tooltip :content="$t('identity.user.tips.auditTip')" placement="top" effect="dark">
                    <el-icon class="qtip"><QuestionFilled /></el-icon>
                  </el-tooltip>
                </span>
              </template>
              <el-switch v-model="datas.model.isAudit" :active-value="1" :inactive-value="0" />
            </el-form-item>
            <template v-if="datas.model.id > 0">
              <el-form-item :label="$t('identity.user.registerTime')">
                {{ datas.model.addTime }}
              </el-form-item>
              <el-form-item v-if="datas.model.lastTime" :label="$t('identity.user.lastLoginTime')">
                {{ datas.model.lastTime }}
              </el-form-item>
              <el-form-item v-if="datas.model.lastIp" :label="$t('identity.user.lastLoginIp')">
                {{ datas.model.lastIp }}
              </el-form-item>
            </template>
          </el-col>
        </el-row>
      </el-form>

      <template #footer>
        <el-button type="primary" :loading="datas.loading" @click="submitForm">
          {{ $t('identity.user.action.confirmSave') }}
        </el-button>
        <el-button plain @click="$nav.back()">
          {{ $t('common.back') }}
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
