<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { IdentityUsersEditDto } from '@/api/generated/system'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi, OrgApi, PositionApi, RoleApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import ImageUpload from '@/components/upload/ImageUpload.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { useReturnToList } from '@/composables/useListReturn'
import { USER_ACCOUNT_STATUS_META } from '@/constants/enum-i18n'
import { Validators } from '@/utils/validate'

/** 补上 element-plus 的全局属性 $message/$nav 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $nav: { linkUrl: (path: string) => void }
}

/** 角色下拉选项 */
interface RoleOption {
  id: number
  title?: string
}

/** 岗位下拉选项 */
interface PositionOption {
  id: number
  name?: string
}

/** 账号编辑表单模型 */
interface UserFormModel {
  id: number
  userId: number
  userName: string | null
  email: string | null
  phone: string | null
  roleId: number | null
  orgId: number | null
  positionId: number | null
  status: number
  avatar: string | null
  realName: string | null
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
const route = useRoute()

// 保存后返回列表（带回来源页码，见 useListReturn）：重建列表默认回第 1 页，避免用户丢位置
const { backToList } = useReturnToList(route, '/identity/user/list')
const { formLabelWidth } = useFormLabelWidth()
const formRef = ref<FormInstance>()
const identityUserApi = createApi(IdentityUserApi)
const roleApi = createApi(RoleApi)
const orgApi = createApi(OrgApi)
const positionApi = createApi(PositionApi)

// 用户状态前端映射（P0-2：后端枚举 label 为中文，改用 i18n key 渲染，对齐登录日志标杆）
const statusOptions = computed(() => USER_ACCOUNT_STATUS_META.map(item => ({
  value: item.value,
  label: t(`identity.user.accountStatus.${item.key}`),
})))

const pageTitle = computed(() => (Number(props.id) > 0 ? t('identity.user.dialog.editTitle') : t('identity.user.dialog.addTitle')))

// 默认模型工厂
function createDefaultModel(id = 0): UserFormModel {
  return {
    id,
    userId: 0,
    userName: null,
    email: null,
    phone: null,
    roleId: null,
    orgId: null,
    positionId: null,
    status: 0,
    avatar: null,
    realName: null,
    addTime: null,
    lastIp: null,
    lastTime: null,
  }
}

const datas = reactive({
  loading: false,
  roleList: [] as RoleOption[],
  orgList: [] as DropdownSelectNode[],
  positionList: [] as PositionOption[],
  model: createDefaultModel(Number(props.id) || 0),
  rules: {
    userName: [
      { required: true, message: t('identity.user.validate.inputUserName'), trigger: 'blur' },
      { min: 3, max: 128, message: t('identity.user.validate.userNameLength'), trigger: 'blur' },
    ],
    email: [Validators.email],
    phone: [Validators.phone],
    roleId: [
      { required: true, message: t('identity.user.validate.selectRole'), trigger: 'change' },
    ],
  },
})

// 初始化数据
async function initData() {
  datas.loading = true
  try {
    const promises: Promise<unknown>[] = [
      roleApi.apiAdminIdentityRolesViewTopGet(500).then((r) => { datas.roleList = (r.data as unknown as RoleOption[]) }),
      orgApi.apiAdminIdentityOrgTreeGet(undefined, true, undefined).then((r) => { datas.orgList = (r.data as unknown as DropdownSelectNode[]) || [] }),
      // 岗位下拉：取启用岗位（status=1）；若当前账号已挂禁用岗位，另行补充该项供回显（见 initData 后续）
      positionApi.apiAdminIdentityPositionsOptionsGet(1000, undefined, undefined, undefined, undefined, undefined, 1)
        .then((r) => { datas.positionList = ((r.data as unknown as { items?: PositionOption[] })?.items) || [] }),
    ]

    if (props.id) {
      promises.push(identityUserApi.apiAdminIdentityIdentityUsersIdGet(Number(props.id)).then((r) => {
        const user = r.data as unknown as UserFormModel
        datas.model = user
        // 当前岗位若为禁用状态（不在启用列表中），补入下拉以保证正常回显
        if (user.positionId && !datas.positionList.some(item => item.id === user.positionId)) {
          positionApi.apiAdminIdentityPositionsIdGet(user.positionId).then((pos) => {
            const posData = pos.data as unknown as PositionOption
            if (posData?.id) {
              datas.positionList = [...datas.positionList, posData]
            }
          }).catch(() => {})
        }
      }))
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
        backToList()
      }
      else {
        await identityUserApi.apiAdminIdentityIdentityUsersPost(payload as unknown as IdentityUsersEditDto)
        // 新增走默认密码（D-1），提示用户：账号已用默认密码创建
        proxy.$message.success(t('identity.user.tips.addedWithDefaultPassword'))
        backToList()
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
        :label-width="formLabelWidth"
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
            <el-form-item prop="positionId" :label="$t('identity.user.position')">
              <el-select
                v-model="datas.model.positionId"
                :placeholder="$t('identity.user.positionPlaceholder')"
                clearable
              >
                <el-option
                  v-for="item in datas.positionList"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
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
                  <span>{{ $t('identity.user.accountStatusLabel') }}</span>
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
