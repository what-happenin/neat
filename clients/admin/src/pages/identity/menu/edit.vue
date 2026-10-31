<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance, PropType } from 'vue'
import type { MenusEditDto } from '@/api/generated/system'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, nextTick, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { MenuApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageForm from '@/components/layout/PageForm.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { DIALOG_WIDTH } from '@/constants/layout'

/** 补上 element-plus 的全局属性 $message 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 菜单编辑表单模型 */
interface MenuFormModel {
  id: number
  parentId: number | null
  code: string // 唯一标识
  name: string // 显示名称
  subTitle: string
  icon: string
  linkUrl: string // 旧版或外部链接
  routerPath: string
  component: string
  permission: string
  redirect: string
  badge: string
  isKeepAlive: boolean
  isAffix: boolean
  isHidden: boolean
  remark: string
  controller: string // 默认旧版
  resource: string // 默认旧版
  sortOrder: number
  isSystem: number
  isActive: boolean // true: 显示, false: 隐藏
}

// props & emits
const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
  // 允许 null：父级为空时上层传 null，运行期默认值不变
  parentId: { type: [Number, String] as PropType<number | string | null>, default: null },
})

const emits = defineEmits(['update:modelValue', 'saved', 'closed'])

const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()

// 内置可选动作（开放模型：允许在编辑器内自由新增任意动作标识，如 print/export/import）
const actionOptions: { label: string, value: string }[] = [
  { label: t('identity.menu.actions.view'), value: 'view' },
  { label: t('common.add'), value: 'add' },
  { label: t('common.edit'), value: 'edit' },
  { label: t('common.delete'), value: 'delete' },
  { label: t('identity.menu.actions.auth'), value: 'auth' },
]

// 获取全局属性
const proxy = getCurrentInstance()!.proxy as PageProxy
const editFormRef = ref<FormInstance>()
const menuApi = createApi(MenuApi)

// 弹框可见性
const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const currentId = computed(() => props.id || 0)
const dialogTitle = computed(() => (currentId.value > 0 ? t('identity.menu.dialog.editTitle') : t('identity.menu.dialog.addTitle')))
const activeTab = ref('info')

// 默认模型
function createDefaultModel(id = 0, parentId: number | null = null): MenuFormModel {
  return {
    id,
    parentId: parentId || 0,
    code: '', // 唯一标识
    name: '', // 显示名称
    subTitle: '',
    icon: '',
    linkUrl: '', // 旧版或外部链接
    routerPath: '', // 新增
    component: '', // 新增
    permission: '', // 新增
    redirect: '', // 新增
    badge: '', // 新增
    isKeepAlive: true, // 新增
    isAffix: false, // 新增
    isHidden: false, // 新增
    remark: '',
    controller: 'Manager', // 默认旧版
    resource: 'view,add,edit,delete', // 可选动作清单；默认填充 CRUD 四件套（逗号分隔）
    sortOrder: 99,
    isSystem: 0,
    isActive: true, // true: 显示, false: 隐藏
  }
}

const datas = reactive<{
  loading: boolean
  parentList: DropdownSelectNode[]
  model: MenuFormModel
  rules: Record<string, unknown>
}>({
  loading: false,
  parentList: [],
  model: createDefaultModel(),
  rules: {
    name: [{ required: true, message: t('identity.menu.validate.inputTitle'), trigger: 'blur' }],
    code: [
      { required: true, message: t('identity.menu.validate.inputCode'), trigger: 'blur' },
      { pattern: /^[\w:.-]+$/, message: t('identity.menu.validate.codePattern'), trigger: 'blur' },
    ],
    sortOrder: [{ required: true, message: t('identity.menu.validate.inputSort'), trigger: 'blur' }],
  },
})

// 可选动作数组 ↔ 逗号分隔字符串（供 el-select 多选双向绑定 resource 字段；支持自由新增开放动作）
const resourceActions = computed<string[]>({
  get: () => datas.model.resource.split(',').map(s => s.trim()).filter(Boolean),
  set: (val: string[]) => {
    datas.model.resource = val.join(',')
  },
})

// 加载上级菜单树
async function loadParentList() {
  try {
    const res = await menuApi.apiAdminIdentityMenusGet()
    // 生成客户端把返回体标注为 void，运行期实际为响应对象/列表体，按运行期形状收窄（判定顺序与旧代码一致）
    const raw = res as unknown as { items?: DropdownSelectNode[], data?: DropdownSelectNode[] }
    datas.parentList = raw.items || raw.data || (res.data as unknown as DropdownSelectNode[]) || []
  }
  catch (e) {
    console.error(e)
  }
}

// 初始化
async function initData() {
  await loadParentList()

  if (currentId.value > 0) {
    // 编辑模式
    try {
      datas.loading = true
      const res = await menuApi.apiAdminIdentityMenusNavIdGet(currentId.value)
      datas.model = ((res.data as unknown as MenuFormModel) || (res as unknown as MenuFormModel))
      // 修正 parentId null 为 0 以适配 DropdownSelect
      if (!datas.model.parentId)
        datas.model.parentId = 0
    }
    catch (e) {
      console.error(e)
    }
    finally {
      datas.loading = false
    }
  }
  else {
    // 新增模式
    datas.model = createDefaultModel(0, props.parentId ? Number(props.parentId) : 0)
  }
}

// 监听弹框打开
watch(() => props.modelValue, (val) => {
  if (val) {
    initData()
  }
})

function closeDialog() {
  dialogVisible.value = false
  emits('closed')
}

function handleClosed() {
  // 重置表单
  editFormRef.value?.resetFields?.()
}

async function submitForm() {
  if (!editFormRef.value)
    return

  // 校验失败：toast 提示 + 自动切到含错误字段的页签并滚动定位首个错误（problem #16）。
  // el-form.validate 失败时 reject 的值为"字段名 -> 错误"映射，据此判断错误在哪个页签。
  const BASIC_TAB_FIELDS = ['parentId', 'name', 'code', 'routerPath', 'component', 'permission', 'sortOrder']
  const invalidFields = await editFormRef.value.validate().catch((errs: Record<string, unknown> | false) => {
    const fields = errs && typeof errs === 'object' ? Object.keys(errs) : []
    const needAdvanced = fields.some(f => !BASIC_TAB_FIELDS.includes(f))
    if (needAdvanced)
      activeTab.value = 'advanced'

    // 切页签后定位并聚焦首个校验失败的输入控件（滚动到可视区 + 聚焦）
    nextTick(() => {
      const scope = editFormRef.value?.$el as HTMLElement | undefined
      const firstError = scope?.querySelector('.el-form-item.is-error')
      const input = firstError?.querySelector('input, textarea') as HTMLElement | null
      if (input) {
        input.focus()
        input.scrollIntoView({ behavior: 'smooth', block: 'center' })
      }
    })

    proxy.$message.warning(t('identity.menu.tips.completeRequired'))
    return false
  })
  if (!invalidFields)
    return

  datas.loading = true
  try {
    const payload = { ...datas.model }
    // 处理 DropdownSelect 可能返回数组的情况
    if (Array.isArray(payload.parentId)) {
      payload.parentId = payload.parentId.length > 0 ? payload.parentId.at(-1) : 0
    }
    if (payload.parentId === 0)
      payload.parentId = null

    if (currentId.value > 0) {
      // 表单模型含旧版字段（controller/resource/remark）且 isSystem 为数字，与生成 DTO 形状不同，
      // 这里断言为 DTO 仅用于通过类型检查，发送内容与旧代码完全一致
      await menuApi.apiAdminIdentityMenusNavIdPut(currentId.value, payload as unknown as MenusEditDto)
      proxy.$message.success(t('common.saveSuccess'))
    }
    else {
      await menuApi.apiAdminIdentityMenusPost(payload as unknown as MenusEditDto)
      proxy.$message.success(t('identity.menu.tips.addSuccess'))
    }

    dialogVisible.value = false
    emits('saved')
  }
  catch (e) {
    console.error(e)
  }
  finally {
    datas.loading = false
  }
}
</script>

<template>
  <div class="dialog-box">
    <!-- 弹框使用 -->
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      :width="DIALOG_WIDTH.lg"
      top="15vh"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <PageForm pure>
        <el-form ref="editFormRef" :model="datas.model" :rules="datas.rules" :label-width="formLabelWidth" @submit.prevent>
          <div class="form-wrapper" style="padding:0 10px">
            <el-tabs v-model="activeTab">
              <el-tab-pane :label="$t('common.tabs.info')" name="info">
                <div class="tab-content content-form" style="min-height: 450px;">
                  <div class="form-wrapper" style="width:100%">
                    <!-- 第一行：上级菜单 -->
                    <el-row :gutter="20">
                      <el-col :span="24">
                        <el-form-item prop="parentId" :label="$t('identity.menu.parentMenuLabel')">
                          <DropdownSelect
                            v-model="datas.model.parentId"
                            :data="datas.parentList"
                            :props-options="{ label: 'name' }"
                            :disabled-id="datas.model.id"
                            :disabled="!!(datas.model.isSystem && datas.model.id > 0)"
                            :placeholder="$t('identity.menu.placeholder.parentMenu')"
                            :clearable="true"
                          />
                          <!-- 系统菜单不可修改父级，防止破坏核心结构 -->
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <!-- 第二行：标题和标识 -->
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item prop="name" :label="$t('identity.menu.nameLabel')">
                          <el-input v-model="datas.model.name" :placeholder="$t('identity.menu.placeholder.name')" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item prop="code">
                          <template #label>
                            <span class="label-help">
                              <span>{{ $t('identity.menu.uniqueCode') }}</span>
                              <el-tooltip :content="$t('identity.menu.tips.codeTip')" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.code" placeholder="Code (e.g. system:user)" :disabled="!!datas.model.isSystem" />
                          <span v-if="datas.model.isSystem" class="text-xs grey block lh-1">{{ $t('identity.menu.tips.systemCodeLocked') }}</span>
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <!-- 第三行：路由和组件 -->
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item prop="routerPath">
                          <template #label>
                            <span class="label-help">
                              <span>{{ $t('identity.menu.routerPath') }}</span>
                              <el-tooltip :content="$t('identity.menu.tips.routerPathTip')" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.routerPath" :placeholder="$t('identity.menu.placeholder.routerPath')" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item prop="component">
                          <template #label>
                            <span class="label-help">
                              <span>{{ $t('identity.menu.componentPath') }}</span>
                              <el-tooltip :content="$t('identity.menu.tips.componentTip')" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.component" :placeholder="$t('identity.menu.placeholder.component')" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <!-- 第四行：权限和图标 -->
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item prop="permission">
                          <template #label>
                            <span class="label-help">
                              <span>{{ $t('identity.menu.permission') }}</span>
                              <el-tooltip :content="$t('identity.menu.tips.permissionTip')" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.permission" placeholder="Permission Code (e.g. identity:user:view)" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item :label="$t('identity.menu.iconLabel')">
                          <el-input v-model="datas.model.icon" placeholder="Element Plus Icon (e.g. User)">
                            <template #prefix>
                              <el-icon v-if="datas.model.icon">
                                <component :is="datas.model.icon" />
                              </el-icon>
                            </template>
                          </el-input>
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <!-- 第五行：排序和状态 -->
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item prop="sortOrder" :label="$t('identity.menu.sortOrderLabel')">
                          <el-input-number v-model="datas.model.sortOrder" :min="0" :max="99999999" controls-position="right" style="width:100%" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item :label="$t('identity.menu.enableStatusLabel')">
                          <el-switch
                            v-model="datas.model.isActive"
                            :active-value="true"
                            :inactive-value="false"
                            inline-prompt
                            :active-text="$t('common.status.enable')"
                            :inactive-text="$t('common.status.disable')"
                          />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <!-- 第六行：系统菜单标记 -->
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item :label="$t('identity.menu.systemMenuLabel')">
                          <!-- 仅展示，不可手动创建系统菜单，防止误操作 -->
                          <el-tag v-if="datas.model.isSystem" type="danger">
                            {{ $t('identity.menu.yes') }}
                          </el-tag>
                          <el-tag v-else type="info">
                            {{ $t('identity.menu.no') }}
                          </el-tag>
                          <span class="text-xs grey ml-2">{{ $t('identity.menu.tips.systemMenuLocked') }}</span>
                        </el-form-item>
                      </el-col>
                    </el-row>
                  </div>
                </div>
              </el-tab-pane>

              <el-tab-pane :label="$t('identity.menu.tab.advanced')" name="advanced">
                <div class="tab-content content-form" style="min-height: 450px;">
                  <div class="form-wrapper" style="width:100%">
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item :label="$t('identity.menu.subTitleLabel')">
                          <el-input v-model="datas.model.subTitle" :placeholder="$t('identity.menu.placeholder.subTitle')" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item :label="$t('identity.menu.badgeLabel')">
                          <el-input v-model="datas.model.badge" :placeholder="$t('identity.menu.placeholder.badge')" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item :label="$t('identity.menu.redirect')">
                          <template #label>
                            <span class="label-help">
                              <span>{{ $t('identity.menu.redirect') }}</span>
                              <el-tooltip :content="$t('identity.menu.tips.redirectTip')" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.redirect" placeholder="Redirect Path" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item :label="$t('identity.menu.linkUrl')">
                          <template #label>
                            <span class="label-help">
                              <span>{{ $t('identity.menu.linkUrl') }}</span>
                              <el-tooltip :content="$t('identity.menu.tips.linkUrlTip')" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.linkUrl" placeholder="External Link URL" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item :label="$t('identity.menu.cacheLabel')">
                          <el-switch v-model="datas.model.isKeepAlive" inline-prompt :active-text="$t('identity.menu.cache')" :inactive-text="$t('identity.menu.noCache')" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item :label="$t('identity.menu.affixLabel')">
                          <el-switch v-model="datas.model.isAffix" inline-prompt :active-text="$t('identity.menu.affix')" :inactive-text="$t('identity.menu.noAffix')" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item :label="$t('identity.menu.hiddenLabel')">
                          <el-switch v-model="datas.model.isHidden" inline-prompt :active-text="$t('identity.menu.hidden')" :inactive-text="$t('identity.menu.show')" />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <el-form-item :label="$t('identity.menu.remarkLabel')">
                      <el-input v-model="datas.model.remark" type="textarea" :placeholder="$t('identity.menu.placeholder.remark')" :rows="3" />
                    </el-form-item>

                    <el-form-item prop="resource" :label="$t('identity.menu.optionalActions')">
                      <template #label>
                        <span class="label-help">
                          <span>{{ $t('identity.menu.optionalActions') }}</span>
                          <el-tooltip :content="$t('identity.menu.tips.actionOptionsTip')" placement="top" effect="dark">
                            <el-icon class="qtip"><QuestionFilled /></el-icon>
                          </el-tooltip>
                        </span>
                      </template>
                      <el-select
                        v-model="resourceActions"
                        multiple
                        filterable
                        allow-create
                        default-first-option
                        :reserve-keyword="false"
                        :placeholder="$t('identity.menu.placeholder.actionOptions')"
                        style="width: 100%"
                        :disabled="!!datas.model.isSystem"
                      >
                        <el-option
                          v-for="opt in actionOptions"
                          :key="opt.value"
                          :label="`${opt.label} (${opt.value})`"
                          :value="opt.value"
                        />
                      </el-select>
                    </el-form-item>
                  </div>
                </div>
              </el-tab-pane>
            </el-tabs>
          </div>
        </el-form>
      </PageForm>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="closeDialog">
            {{ $t('common.cancel') }}
          </el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            {{ $t('common.confirm') }}
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
/* .label-help {
  display: inline-flex;
  align-items: center;
}
.label-help .qtip {
  margin-left: 4px;
  cursor: help;
  color: var(--el-text-color-secondary);
  font-size: 14px;
} */
</style>
