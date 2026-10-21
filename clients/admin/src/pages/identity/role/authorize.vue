<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { RoleAuthorizeDto } from '@/api/generated/system'
import type { EnumItem } from '@/stores/enums'
import type { TreeNode } from '@/utils/tree'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import { createApi } from '@/api/client-factory'
import { RoleApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import { useEnumStore } from '@/stores/enums'
import * as TreeUtils from '@/utils/tree'

/** 补上 element-plus 的全局属性 $message 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 枚举项（后端可能额外返回 name，用于兼容展示） */
type EnumOption = EnumItem & { name?: string }

/** 权限资源节点 */
interface MenuResourceNode extends TreeNode {
  name?: string
  title?: string
  permission?: string
  isSelected?: boolean
}

/** 菜单权限树节点 */
interface MenuTreeNode extends TreeNode {
  id?: number
  name?: string
  permission?: string
  resource?: MenuResourceNode[]
  children?: MenuTreeNode[]
  isSelected?: boolean
  _indeterminate?: boolean
}

/** el-tree 组件实例（本页仅使用 store.nodesMap） */
interface MenuTreeInstance {
  store: { nodesMap: Record<string, { expanded: boolean }> }
}

/** el-tree 的 Node 对象（本页仅使用 parent/level/data） */
interface ElNode {
  data: MenuTreeNode
  level: number
  parent: ElNode | null
}

// 获取全局属性
const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const route = useRoute()
const enumStore = useEnumStore()
const roleApi = createApi(RoleApi)
const menuTreeRef = ref<MenuTreeInstance>()
const formRef = ref<FormInstance>()

const defaultProps = {
  children: 'children',
  label: 'name',
}

interface RoleInfoResponse {
  title?: string
  dataScope?: number
  isSystem?: number
}

// 定义页面属性
const datas = reactive({
  loading: false,
  // 路由参数为数字 ID，运行期旧写法依赖隐式转换，这里显式转数值
  id: route.params.id ? Number(route.params.id) : 0,
  roleName: '',
  isSystem: 0,
  model: {
    roleId: 0,
    dataScope: 1, // Default Self
    menuIds: [] as string[],
  },
  menuTree: [] as MenuTreeNode[],

  dataScopeOptions: computed(() => {
    const enums: EnumOption[] = enumStore.dict.DataScopeMode || []
    return enums.map(item => ({
      value: item.value,
      label: item.label || item.name,
    }))
  }),

  rules: computed(() => ({
    dataScope: [{ required: true, message: t('identity.role.tips.selectDataScope'), trigger: 'change' }],
  })),
})

const isBuiltInRole = computed(() => datas.isSystem === 1)
const builtInRoleTip = '内置角色的权限与数据范围由系统保护，当前页面仅允许查看，不允许修改。'

// 初始化
async function initData() {
  datas.loading = true
  try {
    // 1. Load Role Info (to get name)
    const roleRes = await roleApi.apiAdminIdentityRolesIdGet(datas.id)
      .then(r => r.data as unknown as RoleInfoResponse)
    datas.roleName = roleRes.title || ''
    datas.model.dataScope = roleRes.dataScope ?? 1
    datas.isSystem = roleRes.isSystem ?? 0

    // 2. Load Menu Tree (M2：按角色取已选权限；新增角色 roleId<=0 时返回完整未选树)
    // 使用 RoleApi 调用
    const menuRes = await roleApi.apiAdminIdentityRolesMenuTreeRoleIdGet(datas.id)
    const rawTree = (menuRes as unknown as { data?: MenuTreeNode[] }).data as unknown as MenuTreeNode[] || []

    // 3. Parse Authorized Permissions
    const authRes = await roleApi.apiAdminIdentityRolesIdAuthorizeGet(datas.id)
      .then(r => r.data as unknown as { menuIds?: string[] })
    const rawMenuIds = authRes.menuIds || []
    const authorizedPerms = new Set<string>()

    rawMenuIds.forEach((item) => {
      if (item) {
        authorizedPerms.add(item)
      }
    })

    // 4. 初始化树状态：根据 authorizedPerms 设置 isSelected
    // 先遍历一遍设置初始状态
    TreeUtils.walk(rawTree, (node) => {
      const n = node as MenuTreeNode
      // 菜单本身通常没有直接对应的权限ID，主要是 Resource
      // 但如果 Resource 包含在权限列表中，将其设为选中
      if (n.resource && n.resource.length) {
        n.resource.forEach((res) => {
          // Use backend provided permission string
          const permId = res.permission || `${n.permission}:${res.name}`

          if (authorizedPerms.has(permId)) {
            res.isSelected = true
          }
          else {
            res.isSelected = false
          }
        })
      }
      // 菜单节点自身的 isSelected 先置为 false，依靠 normalizeTree 自底向上聚合
      n.isSelected = false
    })

    // 5. 归一化树：计算聚合状态 (isSelected / _indeterminate)
    TreeUtils.normalizeTree(rawTree)
    TreeUtils.walk(rawTree, (node) => {
      const currentNode = node as MenuTreeNode
      dedupeResourceLabels(currentNode)
    })

    datas.menuTree = rawTree
  }
  catch (e) {
    console.error(e)
  }
  finally {
    datas.loading = false
  }
}

// 向上更新父节点状态
function updateParentState(node: ElNode) {
  let p = node.parent
  while (p && p.level > 0) {
    TreeUtils.recalcSelf(p.data)
    p = p.parent
  }
}

// 菜单 Checkbox 变更
function handleMenuCheck(val: boolean, node: ElNode, data: MenuTreeNode) {
  if (isBuiltInRole.value)
    return

  // 级联设置所有子孙和资源
  TreeUtils.setNodeAndDescendants(data, val)
  // 向上更新父级
  updateParentState(node)
}

// 资源 Checkbox 变更
function handleResourceCheck(val: boolean, node: ElNode, data: MenuTreeNode) {
  if (isBuiltInRole.value)
    return

  // 当勾选任意资源时，自动勾选本菜单及父级菜单的 Show 资源，保证导航可见
  if (val) {
    // 当前菜单：优先勾选自身的 Show 资源
    const selfBaseRead = findBaseReadResource(data)
    if (selfBaseRead && !selfBaseRead.isSelected) {
      selfBaseRead.isSelected = true
    }
    // 向上勾选父级菜单的基础读取资源
    let p = node.parent
    while (p && p.level > 0) {
      const parentData = p.data
      const parentBaseRead = findBaseReadResource(parentData)
      if (parentBaseRead && !parentBaseRead.isSelected) {
        parentBaseRead.isSelected = true
        // 重新计算父级自身聚合状态
        TreeUtils.recalcSelf(parentData)
      }
      p = p.parent
    }
  }
  // 重新计算当前菜单节点的聚合状态
  TreeUtils.recalcSelf(data)
  // 向上更新父级选中/半选状态
  updateParentState(node)
}

// 全选/全不选
function handleSelectAll() {
  if (isBuiltInRole.value)
    return

  datas.menuTree.forEach(node => TreeUtils.setNodeAndDescendants(node, true))
}
function handleUnselectAll() {
  if (isBuiltInRole.value)
    return

  datas.menuTree.forEach(node => TreeUtils.setNodeAndDescendants(node, false))
}

// 展开/收起
function handleExpandAll() {
  // setup 阶段组件实例必然存在，断言仅为通过类型检查，运行期不变
  const nodesMap = menuTreeRef.value!.store.nodesMap
  for (const key in nodesMap) {
    nodesMap[key].expanded = true
  }
}
function handleCollapseAll() {
  const nodesMap = menuTreeRef.value!.store.nodesMap
  for (const key in nodesMap) {
    nodesMap[key].expanded = false
  }
}

// 提交
async function submitForm() {
  if (isBuiltInRole.value) {
    proxy.$message.warning(builtInRoleTip)
    return
  }

  datas.loading = true
  try {
    const selectedPerms: string[] = []

    TreeUtils.walk(datas.menuTree, (node) => {
      const n = node as MenuTreeNode
      if (n.resource && n.resource.length) {
        n.resource.forEach((res) => {
          if (res.isSelected) {
            // Use backend provided permission string
            const permId = res.permission || `${n.permission}:${res.name}`
            selectedPerms.push(permId)
          }
        })
      }
    })

    datas.model.roleId = datas.id
    datas.model.menuIds = Array.from(new Set(selectedPerms))

    // dataScope 运行期为枚举数值，与生成 DTO 的枚举联合类型不同，断言仅用于通过类型检查，发送内容不变
    await roleApi.apiAdminIdentityRolesIdAuthorizePut(datas.id, datas.model as unknown as RoleAuthorizeDto)
    proxy.$message.success(t('common.saveSuccess'))
    // proxy.$nav.back()
  }
  catch (e) {
    // Error handled by interceptor usually
    console.error(e)
  }
  finally {
    datas.loading = false
  }
}

function findBaseReadResource(node: MenuTreeNode): MenuResourceNode | undefined {
  if (!node.resource || !node.resource.length)
    return undefined

  return node.resource.find(resource =>
    (!!resource.permission && !!node.permission && resource.permission === node.permission)
    || resource.name?.toLowerCase() === 'view'
    || resource.name?.toLowerCase() === 'show',
  )
}

function dedupeResourceLabels(node: MenuTreeNode) {
  if (!node.resource || node.resource.length === 0)
    return

  const seen = new Set<string>()
  node.resource = node.resource.filter((resource) => {
    const key = resource.permission || `${node.permission}:${resource.name}`
    if (seen.has(key))
      return false

    seen.add(key)
    if (resource.name?.toLowerCase() === 'show' || resource.name?.toLowerCase() === 'view') {
      resource.name = 'view'
      resource.title = '查看'
    }
    return true
  })
}

onMounted(() => {
  enumStore.getEnum('DataScopeMode')
  if (datas.id > 0) {
    initData()
  }
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: $t('identity.moduleName') }, { title: $t('identity.role.title'), to: '/identity/role/list' }, { title: $t('identity.role.authorizeTitle') }]">
    <PageForm title="角色授权">
      <el-form ref="formRef" :model="datas.model" :rules="datas.rules" label-width="150px" @submit.prevent>
        <el-form-item :label="$t('identity.role.displayName')">
          <el-input v-model="datas.roleName" disabled />
        </el-form-item>

        <el-alert
          v-if="isBuiltInRole"
          type="warning"
          :closable="false"
          show-icon
          :title="builtInRoleTip"
          style="margin-bottom: 18px;"
        />

        <el-form-item prop="dataScope">
          <template #label>
            <span class="label-help">
              <span>{{ $t('identity.role.dataScope') }}</span>
              <el-tooltip content="内置角色的数据范围由系统保护，普通角色才允许在此页调整。" placement="top" effect="dark">
                <el-icon class="qtip"><QuestionFilled /></el-icon>
              </el-tooltip>
            </span>
          </template>
          <el-select
            v-model="datas.model.dataScope"
            :placeholder="$t('identity.role.tips.selectDataScope')"
            :disabled="isBuiltInRole"
          >
            <el-option v-for="item in datas.dataScopeOptions" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>

        <el-form-item :label="$t('identity.role.menuPermission')">
          <div class="tree-toolbar">
            <el-button-group size="small">
              <el-button plain :disabled="isBuiltInRole" @click="handleSelectAll">
                {{ $t('common.selectAll') }}
              </el-button>
              <el-button plain :disabled="isBuiltInRole" @click="handleUnselectAll">
                {{ $t('common.unselectAll') }}
              </el-button>
            </el-button-group>
            <el-button-group size="small" style="margin-left: 10px;">
              <el-button plain @click="handleExpandAll">
                {{ $t('common.expandAll') }}
              </el-button>
              <el-button plain @click="handleCollapseAll">
                {{ $t('common.collapseAll') }}
              </el-button>
            </el-button-group>
          </div>
          <div class="tree-border">
            <el-tree
              ref="menuTreeRef"
              :data="datas.menuTree"
              node-key="id"
              :props="defaultProps"
              :expand-on-click-node="false"
              :default-expand-all="false"
              class="permission-tree"
            >
              <template #default="{ node, data }">
                <div class="custom-tree-node">
                  <!-- 菜单本身的 Checkbox -->
                  <div class="node-label">
                    <el-checkbox
                      v-model="data.isSelected"
                      :disabled="isBuiltInRole"
                      :indeterminate="data._indeterminate"
                      @change="(val: boolean) => handleMenuCheck(val, node, data)"
                      @click.stop
                    >
                      {{ node.label }}
                    </el-checkbox>
                  </div>

                  <!-- 权限资源列表 (横向排列) -->
                  <div v-if="data.resource && data.resource.length > 0" class="node-resources">
                    <el-checkbox
                      v-for="res in data.resource"
                      :key="res.name"
                      v-model="res.isSelected"
                      :disabled="isBuiltInRole"
                      :label="res.title"
                      @change="(val: boolean) => handleResourceCheck(val, node, data)"
                      @click.stop
                    />
                  </div>
                </div>
              </template>
            </el-tree>
          </div>
        </el-form-item>
      </el-form>

      <template #footer>
        <el-button type="primary" :loading="datas.loading" :disabled="isBuiltInRole" @click="submitForm">
          {{ $t('common.save') }}
        </el-button>
        <el-button plain @click="$nav.back()">
          {{ $t('common.back') }}
        </el-button>
      </template>
    </PageForm>
  </PageContainer>
</template>

<style scoped>
.tree-toolbar {
  margin-bottom: 10px;
}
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
.tree-border {
  border: 1px solid var(--el-border-color);
  border-radius: 4px;
  padding: 10px;
  min-height: 500px;
  max-height: 70vh;
  overflow-y: auto;
  width: 100%; /* 确保占满容器宽度 */
}

/* 自定义节点布局 */
.custom-tree-node {
  display: flex;
  align-items: center;
  width: 100%; /* 占满行宽 */
  padding-right: 10px;
}

.node-label {
  min-width: 150px; /* 给菜单名称留出固定/最小宽度，保持对齐 */
  margin-right: 20px;
}

.node-resources {
  flex: 1; /* 占据剩余空间 */
  display: flex;
  flex-wrap: wrap; /* 超出换行 */
  gap: 15px; /* 按钮间距 */
}

/* 调整 el-tree 默认样式以适应自定义内容 */
:deep(.el-tree-node__content) {
  height: auto; /* 允许高度自适应（当资源换行时） */
  padding: 5px 0; /* 增加上下内边距 */
  align-items: flex-start; /* 顶部对齐，防止多行时菜单名跑偏 */
}

/* 修复 expand icon 位置，使其在多行时依然对齐顶部 */
:deep(.el-tree-node__expand-icon) {
  padding: 6px 6px 0 6px; /* 微调 expand icon 位置，减少顶部padding */
  color: var(--el-text-color-secondary);
}
:deep(.el-tree-node__expand-icon.is-leaf) {
  color: transparent;
  cursor: default;
}
</style>
