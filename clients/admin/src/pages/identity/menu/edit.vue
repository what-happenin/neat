<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance, PropType } from 'vue'
import type { MenusEditDto } from '@/api/generated/system'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, nextTick, reactive, ref, watch } from 'vue'
import { createApi } from '@/api/client-factory'
import { MenuApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageForm from '@/components/layout/PageForm.vue'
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

// 内置可选动作（开放模型：允许在编辑器内自由新增任意动作标识，如 print/export/import）
const actionOptions: { label: string, value: string }[] = [
  { label: '查看', value: 'view' },
  { label: '新增', value: 'add' },
  { label: '编辑', value: 'edit' },
  { label: '删除', value: 'delete' },
  { label: '授权', value: 'auth' },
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
const dialogTitle = computed(() => (currentId.value > 0 ? '编辑菜单' : '新增菜单'))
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
    name: [{ required: true, message: '请输入菜单标题', trigger: 'blur' }],
    code: [
      { required: true, message: '请输入唯一标识', trigger: 'blur' },
      { pattern: /^[\w:.-]+$/, message: '只能包含字母、数字、下划线、冒号、点、短横线', trigger: 'blur' },
    ],
    sortOrder: [{ required: true, message: '请输入排序', trigger: 'blur' }],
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

    proxy.$message.warning('请完善必填项后再提交')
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
      proxy.$message.success('保存成功')
    }
    else {
      await menuApi.apiAdminIdentityMenusPost(payload as unknown as MenusEditDto)
      proxy.$message.success('新增成功')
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
        <el-form ref="editFormRef" :model="datas.model" :rules="datas.rules" label-width="110px" @submit.prevent>
          <div class="form-wrapper" style="padding:0 10px">
            <el-tabs v-model="activeTab">
              <el-tab-pane label="基本信息" name="info">
                <div class="tab-content content-form" style="min-height: 450px;">
                  <div class="form-wrapper" style="width:100%">
                    <!-- 第一行：上级菜单 -->
                    <el-row :gutter="20">
                      <el-col :span="24">
                        <el-form-item prop="parentId" label="上级菜单:">
                          <DropdownSelect
                            v-model="datas.model.parentId"
                            :data="datas.parentList"
                            :props-options="{ label: 'name' }"
                            :disabled-id="datas.model.id"
                            :disabled="!!(datas.model.isSystem && datas.model.id > 0)"
                            placeholder="请选择上级菜单（可搜索）"
                            :clearable="true"
                          />
                          <!-- 系统菜单不可修改父级，防止破坏核心结构 -->
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <!-- 第二行：标题和标识 -->
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item prop="name" label="菜单名称:">
                          <el-input v-model="datas.model.name" placeholder="菜单显示名称" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item prop="code">
                          <template #label>
                            <span class="label-help">
                              <span>唯一标识</span>
                              <el-tooltip content="菜单唯一标识符，用于后端逻辑绑定 (Code)" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.code" placeholder="Code (e.g. system:user)" :disabled="!!datas.model.isSystem" />
                          <span v-if="datas.model.isSystem" class="text-xs grey block lh-1">系统菜单标识不可修改</span>
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <!-- 第三行：路由和组件 -->
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item prop="routerPath">
                          <template #label>
                            <span class="label-help">
                              <span>路由地址</span>
                              <el-tooltip content="浏览器访问的URL路径 (RouterPath)" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.routerPath" placeholder="URL路径 (e.g. /sys/user)" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item prop="component">
                          <template #label>
                            <span class="label-help">
                              <span>组件路径</span>
                              <el-tooltip content="Vue组件文件路径，基于src/目录 (Component)" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.component" placeholder="Vue文件路径 (e.g. pages/user/list.vue)" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <!-- 第四行：权限和图标 -->
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item prop="permission">
                          <template #label>
                            <span class="label-help">
                              <span>权限标识</span>
                              <el-tooltip content="后端API权限验证标识 (Permission)" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.permission" placeholder="Permission Code (e.g. identity:user:view)" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item label="菜单图标:">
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
                        <el-form-item prop="sortOrder" label="排序:">
                          <el-input-number v-model="datas.model.sortOrder" :min="0" :max="99999999" controls-position="right" style="width:100%" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item label="启用状态:">
                          <el-switch
                            v-model="datas.model.isActive"
                            :active-value="true"
                            :inactive-value="false"
                            inline-prompt
                            active-text="启用"
                            inactive-text="禁用"
                          />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <!-- 第六行：系统菜单标记 -->
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item label="系统菜单:">
                          <!-- 仅展示，不可手动创建系统菜单，防止误操作 -->
                          <el-tag v-if="datas.model.isSystem" type="danger">
                            是
                          </el-tag>
                          <el-tag v-else type="info">
                            否
                          </el-tag>
                          <span class="text-xs grey ml-2">系统内置菜单不可删除</span>
                        </el-form-item>
                      </el-col>
                    </el-row>
                  </div>
                </div>
              </el-tab-pane>

              <el-tab-pane label="高级配置" name="advanced">
                <div class="tab-content content-form" style="min-height: 450px;">
                  <div class="form-wrapper" style="width:100%">
                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item label="副标题:">
                          <el-input v-model="datas.model.subTitle" placeholder="菜单副标题" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item label="徽标(Badge):">
                          <el-input v-model="datas.model.badge" placeholder="菜单右上角徽标 (e.g. new)" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item label="重定向:">
                          <template #label>
                            <span class="label-help">
                              <span>重定向</span>
                              <el-tooltip content="点击面包屑时跳转的地址 (Redirect)" placement="top" effect="dark">
                                <el-icon class="qtip"><QuestionFilled /></el-icon>
                              </el-tooltip>
                            </span>
                          </template>
                          <el-input v-model="datas.model.redirect" placeholder="Redirect Path" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item label="链接地址:">
                          <template #label>
                            <span class="label-help">
                              <span>链接地址</span>
                              <el-tooltip content="外部链接(http开头)或特定跳转链接 (LinkUrl)" placement="top" effect="dark">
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
                        <el-form-item label="是否缓存:">
                          <el-switch v-model="datas.model.isKeepAlive" inline-prompt active-text="缓存" inactive-text="不缓存" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                      <el-col :span="12">
                        <el-form-item label="是否固定:">
                          <el-switch v-model="datas.model.isAffix" inline-prompt active-text="固定" inactive-text="不固定" :disabled="!!datas.model.isSystem" />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <el-row :gutter="20">
                      <el-col :span="12">
                        <el-form-item label="是否隐藏:">
                          <el-switch v-model="datas.model.isHidden" inline-prompt active-text="隐藏" inactive-text="显示" />
                        </el-form-item>
                      </el-col>
                    </el-row>

                    <el-form-item label="备注说明:">
                      <el-input v-model="datas.model.remark" type="textarea" placeholder="备注信息" :rows="3" />
                    </el-form-item>

                    <el-form-item prop="resource" label="可选动作:">
                      <template #label>
                        <span class="label-help">
                          <span>可选动作</span>
                          <el-tooltip content="该菜单可被授权的动作标识（逗号分隔）。默认 CRUD + 授权；可自由输入任意动作（如 print/export）。此处新增后，角色授权界面刷新即可看到对应勾选项。" placement="top" effect="dark">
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
                        placeholder="选择或输入动作标识（如 view/add/edit/delete/auth）"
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
            取 消
          </el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            确 认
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
