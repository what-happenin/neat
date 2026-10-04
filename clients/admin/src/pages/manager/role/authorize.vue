<script setup>
import * as TreeUtils from '@/utils/shared'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import { createApi } from '@/api/client-factory'
import { ManagerRoleApi } from '@/api/generated/system'
import FormBox from '@/components/layout/FormBox.vue'
import { useEnumStore } from '@/stores/enums'

// 获取全局属性
const { proxy } = getCurrentInstance()
const { t } = useI18n()
const route = useRoute()
const enumStore = useEnumStore()
const managerRoleApi = createApi(ManagerRoleApi)
const menuTreeRef = ref(null)
const formRef = ref(null)

const defaultProps = {
  children: 'children',
  label: 'name',
}

// 定义页面属性
const datas = reactive({
  loading: false,
  id: route.params.id || 0,
  roleName: '',
  model: {
    roleId: 0,
    dataScope: 1, // Default Self
    menuIds: [],
  },
  menuTree: [],

  dataScopeOptions: computed(() => {
    const enums = enumStore.dict.DataScopeMode || []
    return enums.map(item => ({
      value: item.value,
      label: item.label || item.name,
    }))
  }),

  rules: computed(() => ({
    dataScope: [{ required: true, message: t('manager.role.tips.selectDataScope'), trigger: 'change' }],
  })),
})

// 初始化
async function initData() {
  datas.loading = true
  try {
    // 1. Load Role Info (to get name)
    const roleRes = await managerRoleApi.apiAdminManagerManagerRolesIdGet(datas.id).then(res => res.data)
    datas.roleName = roleRes.title
    datas.model.dataScope = roleRes.dataScope

    // 2. Load Menu Tree
    // 使用 ManagerRoleApi 调用
    const menuRes = await managerRoleApi.apiAdminManagerManagerRolesMenuTreeGet().then(res => res.data)
    console.log('MenuTree Loaded (ManagerRoleApi):', menuRes)
    const rawTree = menuRes || []

    // 3. Parse Authorized Permissions
    const authRes = await managerRoleApi.apiAdminManagerManagerRolesIdAuthorizeGet(datas.id).then(res => res.data)
    const rawMenuIds = authRes.menuIds || []
    const authorizedPerms = new Set()

    rawMenuIds.forEach((item) => {
      if (item) {
        authorizedPerms.add(item)
      }
    })

    // 4. 初始化树状态：根据 authorizedPerms 设置 isSelected
    // 先遍历一遍设置初始状态
    TreeUtils.walk(rawTree, (node) => {
      // 菜单本身通常没有直接对应的权限ID，主要是 Resource
      // 但如果 Resource 包含在权限列表中，将其设为选中
      if (node.resource && node.resource.length) {
        node.resource.forEach((res) => {
          // Use backend provided permission string
          const permId = res.permission || `${node.permission}:${res.name}`

          if (authorizedPerms.has(permId)) {
            res.isSelected = true
          }
          else {
            res.isSelected = false
          }
        })
      }
      // 菜单节点自身的 isSelected 先置为 false，依靠 normalizeTree 自底向上聚合
      node.isSelected = false
    })

    // 5. 归一化树：计算聚合状态 (isSelected / _indeterminate)
    TreeUtils.normalizeTree(rawTree)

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
function updateParentState(node) {
  let p = node.parent
  while (p && p.level > 0) {
    TreeUtils.recalcSelf(p.data)
    p = p.parent
  }
}

// 菜单 Checkbox 变更
function handleMenuCheck(val, node, data) {
  // 级联设置所有子孙和资源
  TreeUtils.setNodeAndDescendants(data, val)
  // 向上更新父级
  updateParentState(node)
}

// 资源 Checkbox 变更
function handleResourceCheck(val, node, data) {
  // 当勾选任意资源时，自动勾选本菜单及父级菜单的 Show 资源，保证导航可见
  if (val) {
    // 当前菜单：优先勾选自身的 Show 资源
    if (data.resource && data.resource.length) {
      const selfShow = data.resource.find(r => r.name === 'Show')
      if (selfShow && !selfShow.isSelected) {
        selfShow.isSelected = true
      }
    }
    // 向上勾选父级菜单的 Show 资源
    let p = node.parent
    while (p && p.level > 0) {
      const parentData = p.data
      if (parentData.resource && parentData.resource.length) {
        const parentShow = parentData.resource.find(r => r.name === 'Show')
        if (parentShow && !parentShow.isSelected) {
          parentShow.isSelected = true
        }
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
  datas.menuTree.forEach(node => TreeUtils.setNodeAndDescendants(node, true))
}
function handleUnselectAll() {
  datas.menuTree.forEach(node => TreeUtils.setNodeAndDescendants(node, false))
}

// 展开/收起
function handleExpandAll() {
  const nodesMap = menuTreeRef.value.store.nodesMap
  for (const key in nodesMap) {
    nodesMap[key].expanded = true
  }
}
function handleCollapseAll() {
  const nodesMap = menuTreeRef.value.store.nodesMap
  for (const key in nodesMap) {
    nodesMap[key].expanded = false
  }
}

// 提交
async function submitForm() {
  datas.loading = true
  try {
    const selectedPerms = []

    TreeUtils.walk(datas.menuTree, (node) => {
      if (node.resource && node.resource.length) {
        node.resource.forEach((res) => {
          if (res.isSelected) {
            // Use backend provided permission string
            const permId = res.permission || `${node.permission}:${res.name}`
            selectedPerms.push(permId)
          }
        })
      }
    })

    datas.model.roleId = datas.id
    datas.model.menuIds = Array.from(new Set(selectedPerms))

    await managerRoleApi.apiAdminManagerManagerRolesIdAuthorizePut(datas.id, datas.model)
    proxy.$message.success(t('common.tips.saveSuccess'))
    // proxy.$common.back()
  }
  catch (e) {
    // Error handled by interceptor usually
    console.error(e)
  }
  finally {
    datas.loading = false
  }
}

onMounted(() => {
  enumStore.getEnum('DataScopeMode')
  if (datas.id > 0) {
    initData()
  }
})
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: $t('manager.moduleName') }, { title: $t('manager.role.title'), url: '/manager/role/list' }, { title: $t('manager.role.authorizeTitle') }]" />
    <div class="content-box">
      <FormBox ref="formRef" v-model="datas.model" :rules="datas.rules" active-name="permission" label-width="150px">
        <el-tab-pane :label="$t('manager.role.menuPermission')" name="permission">
          <div class="tab-content">
            <el-form-item :label="$t('manager.role.displayName')">
              <el-input v-model="datas.roleName" disabled />
            </el-form-item>

            <el-form-item prop="dataScope" :label="$t('manager.role.dataScope')">
              <el-select v-model="datas.model.dataScope" :placeholder="$t('manager.role.tips.selectDataScope')">
                <el-option v-for="item in datas.dataScopeOptions" :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
            </el-form-item>

            <el-form-item :label="$t('manager.role.menuPermission')">
              <div class="tree-toolbar">
                <el-button-group size="small">
                  <el-button plain @click="handleSelectAll">
                    {{ $t('common.selectAll') }}
                  </el-button>
                  <el-button plain @click="handleUnselectAll">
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
                          :indeterminate="data._indeterminate"
                          @change="(val) => handleMenuCheck(val, node, data)"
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
                          :label="res.title"
                          @change="(val) => handleResourceCheck(val, node, data)"
                          @click.stop
                        />
                      </div>
                    </div>
                  </template>
                </el-tree>
              </div>
            </el-form-item>
          </div>
        </el-tab-pane>
      </FormBox>
    </div>

    <div class="footer-box">
      <div class="footer-btn">
        <el-button type="primary" :loading="datas.loading" @click="submitForm">
          {{ $t('common.save') }}
        </el-button>
        <el-button plain @click="$common.back()">
          {{ $t('common.back') }}
        </el-button>
      </div>
    </div>
  </div>
</template>

<style scoped>
.tree-toolbar {
  margin-bottom: 10px;
}
.tree-border {
  border: 1px solid #dcdfe6;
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
  color: #909399;
}
:deep(.el-tree-node__expand-icon.is-leaf) {
  color: transparent;
  cursor: default;
}
</style>
