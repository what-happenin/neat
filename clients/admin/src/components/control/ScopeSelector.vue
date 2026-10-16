<script setup lang="ts">
import { ElMessage } from 'element-plus'
/*
  通用人群范围选择器（ScopeSelector）
  用途：公告发布范围、站内信按人群发送等场景的"部门树多选 / 角色多选"。
  对外契约：modelValue 为逗号分隔 ID 字符串（如 "1,3,5"），与后端 Announcement.ScopeValue / ParseScopeValue 对齐；
  组件内部用 number[] 多选承载，双向保持。后续其它"按人群"场景可直接复用本组件。
*/
import { onMounted, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { OrgApi, RoleApi } from '@/api/generated/system'
import TreeSelect from './TreeSelect.vue'

/** 部门树节点（对齐后端 OptionTreeDto：id/name/children） */
interface OrgTreeNode {
  id: number
  name?: string
  children?: OrgTreeNode[]
}

/** 角色选项（对齐后端 RolesDto 的展示字段） */
interface RoleOption {
  id: number
  name?: string
  title?: string
}

const props = withDefaults(defineProps<{
  /** 选择模式：department 部门树 / role 角色列表 */
  mode: 'department' | 'role'
  /** 逗号分隔的 ID 字符串（v-model） */
  modelValue?: string | null
  /** 占位文案（缺省由组件按模式提供） */
  placeholder?: string
}>(), {
  modelValue: '',
  placeholder: '',
})

const emit = defineEmits<{
  'update:modelValue': [val: string]
}>()

const orgApi = createApi(OrgApi)
const roleApi = createApi(RoleApi)
const { t } = useI18n()

const loading = ref(false)
const roleLoading = ref(false)
const orgTree = ref<OrgTreeNode[]>([])
const roleOptions = ref<RoleOption[]>([])
const selected = ref<number[]>(idsFromStr(props.modelValue))

/** 字符串 "1,3,5" -> number[]（滤掉非法项） */
function idsFromStr(val?: string | null): number[] {
  if (!val)
    return []
  return val.split(',').map(s => Number(s.trim())).filter(n => !Number.isNaN(n) && n > 0)
}

/** number[] -> 逗号分隔字符串（去重，保持选择顺序） */
function idsToStr(ids: number[]): string {
  return [...new Set(ids)].join(',')
}

/** 外部值变化（如编辑回显）时同步内部多选 */
watch(() => props.modelValue, (val) => {
  selected.value = idsFromStr(val)
})

/** 多选变化（部门树/角色列表共用）→ 输出字符串 */
function handleChange(val: number[] | unknown) {
  const ids = (Array.isArray(val) ? val : []).map(Number).filter(n => !Number.isNaN(n) && n > 0)
  selected.value = ids
  emit('update:modelValue', idsToStr(ids))
}

/** 加载部门树（底座 org-tree 接口返回 OptionTreeDto 树） */
async function loadDepartments() {
  loading.value = true
  try {
    const res = await orgApi.apiAdminIdentityOrgTreeGet()
    orgTree.value = (res.data as unknown as OrgTreeNode[]) || []
  }
  catch {
    ElMessage.error(t('notification.scopeSelector.loadFailed'))
  }
  finally {
    loading.value = false
  }
}

/** 加载角色列表（远程搜索 + 分页；limit 100 为后端分页上限） */
async function searchRoles(keyword = '') {
  roleLoading.value = true
  try {
    const res = await roleApi.apiAdminIdentityRolesGet(
      true, // isActive
      100, // limit：后端分页上限（PageParameter.maxPageSize）
      keyword.trim() || undefined, // keyword 搜索词
      undefined, // status
      'Title', // orderBy
      undefined, // fields
      undefined, // format
      1, // pageIndex
      20, // pageSize
    )
    roleOptions.value = (res.data as unknown as RoleOption[]) || []
  }
  catch {
    ElMessage.error(t('notification.scopeSelector.loadFailed'))
  }
  finally {
    roleLoading.value = false
  }
}

/** 角色展示名：title 优先，回退 name */
function roleLabel(role: RoleOption) {
  return role.title || role.name || `#${role.id}`
}

onMounted(() => {
  if (props.mode === 'department') {
    loadDepartments()
  }
  else {
    searchRoles()
  }
})
</script>

<template>
  <div v-loading="loading" class="scope-selector">
    <!-- 部门：树形多选（父子独立可半选，避免勾选父级全带子级产生歧义） -->
    <TreeSelect
      v-if="mode === 'department'"
      v-model="selected"
      :data="orgTree"
      value-prop="id"
      label-prop="name"
      multiple
      check-strictly
      :placeholder="placeholder || $t('notification.scopeSelector.deptPlaceholder')"
      @change="handleChange"
    />

    <!-- 角色：列表多选（远程搜索） -->
    <el-select
      v-else
      v-model="selected"
      multiple
      filterable
      remote
      :remote-method="searchRoles"
      :loading="roleLoading"
      :placeholder="placeholder || $t('notification.scopeSelector.rolePlaceholder')"
      style="width: 100%"
      @change="handleChange"
    >
      <el-option v-for="role in roleOptions" :key="role.id" :value="role.id" :label="roleLabel(role)" />
    </el-select>
  </div>
</template>

<style scoped lang="scss">
.scope-selector {
  width: 100%;
  min-height: 32px;
}
</style>
