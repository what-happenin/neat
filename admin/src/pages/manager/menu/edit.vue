<template>
  <div class="dialog-box">
    <!-- 弹框使用 -->
    <el-dialog
      :title="dialogTitle"
      width="1000px"
      v-model="dialogVisible"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content content-form" style="min-height: 450px;">
             <div class="form-wrapper" style="width:100%">
                
                <!-- 第一行：上级菜单 -->
                <el-row :gutter="20">
                    <el-col :span="24">
                        <el-form-item prop="parentId" label="上级菜单:">
                             <dropdown-select 
                                v-model="datas.model.parentId" 
                                :data="datas.parentList" 
                                :props-options="{label:'name'}" 
                                :disabled-id="datas.model.id" 
                                :disabled="!!(datas.model.isSystem && datas.model.id > 0)"
                                placeholder="请选择上级菜单（可搜索）"
                                :clearable="true"
                              ></dropdown-select>
                             <!-- 系统菜单不可修改父级，防止破坏核心结构 -->
                        </el-form-item>
                    </el-col>
                </el-row>

                <!-- 第二行：标题和标识 -->
                <el-row :gutter="20">
                    <el-col :span="12">
                        <el-form-item prop="name" label="菜单名称:">
                            <el-input v-model="datas.model.name" placeholder="菜单显示名称"></el-input>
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
                            <el-input v-model="datas.model.code" placeholder="Code (e.g. system:user)" :disabled="!!datas.model.isSystem"></el-input>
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
                            <el-input v-model="datas.model.routerPath" placeholder="URL路径 (e.g. /sys/user)" :disabled="!!datas.model.isSystem"></el-input>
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
                            <el-input v-model="datas.model.component" placeholder="Vue文件路径 (e.g. pages/user/list.vue)" :disabled="!!datas.model.isSystem"></el-input>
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
                            <el-input v-model="datas.model.permission" placeholder="Authorize Key (e.g. System.User.View)" :disabled="!!datas.model.isSystem"></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item label="菜单图标:">
                            <el-input v-model="datas.model.icon" placeholder="Element Plus Icon (e.g. User)">
                                <template #prefix>
                                    <i v-if="datas.model.icon && datas.model.icon.startsWith('el-icon-')" :class="datas.model.icon"></i>
                                    <i v-else-if="datas.model.icon" :class="datas.model.icon"></i>
                                </template>
                            </el-input>
                        </el-form-item>
                    </el-col>
                </el-row>

                <!-- 第五行：排序和状态 -->
                <el-row :gutter="20">
                     <el-col :span="12">
                        <el-form-item prop="sortOrder" label="排序:">
                             <el-input-number v-model="datas.model.sortOrder" :min="0" :max="99999999" controls-position="right" style="width:100%"/>
                        </el-form-item>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item label="启用状态:">
                            <el-switch :active-value="true" :inactive-value="false" v-model="datas.model.isActive" inline-prompt active-text="启用" inactive-text="禁用"></el-switch>
                        </el-form-item>
                    </el-col>
                </el-row>

                <!-- 第六行：系统菜单标记 -->
                <el-row :gutter="20">
                     <el-col :span="12">
                        <el-form-item label="系统菜单:">
                             <!-- 仅展示，不可手动创建系统菜单，防止误操作 -->
                             <el-tag v-if="datas.model.isSystem" type="danger">是</el-tag>
                             <el-tag v-else type="info">否</el-tag>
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
                                <el-input v-model="datas.model.subTitle" placeholder="菜单副标题"></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="12">
                             <el-form-item label="徽标(Badge):">
                                <el-input v-model="datas.model.badge" placeholder="菜单右上角徽标 (e.g. new)" :disabled="!!datas.model.isSystem"></el-input>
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
                                <el-input v-model="datas.model.redirect" placeholder="Redirect Path" :disabled="!!datas.model.isSystem"></el-input>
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
                                <el-input v-model="datas.model.linkUrl" placeholder="External Link URL" :disabled="!!datas.model.isSystem"></el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>

                    <el-row :gutter="20">
                        <el-col :span="12">
                            <el-form-item label="是否缓存:">
                                 <el-switch v-model="datas.model.isKeepAlive" inline-prompt active-text="缓存" inactive-text="不缓存" :disabled="!!datas.model.isSystem"></el-switch>
                            </el-form-item>
                        </el-col>
                        <el-col :span="12">
                            <el-form-item label="是否固定:">
                                 <el-switch v-model="datas.model.isAffix" inline-prompt active-text="固定" inactive-text="不固定" :disabled="!!datas.model.isSystem"></el-switch>
                            </el-form-item>
                        </el-col>
                    </el-row>

                    <el-row :gutter="20">
                        <el-col :span="12">
                            <el-form-item label="是否隐藏:">
                                 <el-switch v-model="datas.model.isHidden" inline-prompt active-text="隐藏" inactive-text="显示"></el-switch>
                            </el-form-item>
                        </el-col>
                    </el-row>

                    <el-form-item label="备注说明:">
                        <el-input type="textarea" v-model="datas.model.remark" placeholder="备注信息" :rows="3"></el-input>
                    </el-form-item>

                    <!-- 兼容旧字段 (Legacy Hidden) -->
                    <div v-show="false">
                         <el-input v-model="datas.model.controller"></el-input>
                         <el-input v-model="datas.model.resource"></el-input>
                    </div>
                </div>
            </div>
        </el-tab-pane>
      </form-box>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="closeDialog">取 消</el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">确 认</el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance, computed, watch, onMounted, nextTick } from 'vue'
import FormBox from '@/components/layout/FormBox.vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import { ManagerMenuApi } from '@/api/manager/menu.js'
import { QuestionFilled } from '@element-plus/icons-vue'

// 获取全局属性
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

// props & emits
const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
  parentId: { type: [Number, String], default: null }
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])

// 弹框可见性
const dialogVisible = computed({
  get: () => props.modelValue,
  set: (val) => emits('update:modelValue', val),
})

const currentId = computed(() => props.id || 0)
const dialogTitle = computed(() => (currentId.value > 0 ? '编辑菜单' : '新增菜单'))

// 默认模型
const createDefaultModel = (id = 0, parentId = null) => ({
  id,
  parentId: parentId || 0,
  code: '',         // 唯一标识
  name: '',         // 显示名称
  subTitle: '',
  icon: '',
  linkUrl: '',      // 旧版或外部链接
  routerPath: '',   // 新增
  component: '',    // 新增
  permission: '',   // 新增
  redirect: '',     // 新增
  badge: '',        // 新增
  isKeepAlive: true, // 新增
  isAffix: false,   // 新增
  isHidden: false,  // 新增
  remark: '',
  controller: 'Manager', // 默认旧版
  resource: 'View',      // 默认旧版
  sortOrder: 99,
  isSystem: 0,
  isActive: true,   // true: 显示, false: 隐藏
})

const datas = reactive({
  loading: false,
  parentList: [],
  model: createDefaultModel(),
  rules: {
    name: [{ required: true, message: '请输入菜单标题', trigger: 'blur' }],
    code: [
        { required: true, message: '请输入唯一标识', trigger: 'blur' },
        { pattern: /^[a-zA-Z0-9_:.-]+$/, message: '只能包含字母、数字、下划线、冒号、点、短横线', trigger: 'blur' }
    ],
    sortOrder: [{ required: true, message: '请输入排序', trigger: 'blur' }]
  }
})

// 加载上级菜单树
const loadParentList = async () => {
  try {
    const res = await ManagerMenuApi.getMenuOptions()
    datas.parentList = res.items || res.data || res || []
  } catch (e) {
    console.error(e)
  }
}

// 初始化
const initData = async () => {
  await loadParentList()
  
  if (currentId.value > 0) {
    // 编辑模式
    try {
        datas.loading = true
        const res = await ManagerMenuApi.getMenu(currentId.value)
        datas.model = res.data || res
        // 修正 parentId null 为 0 以适配 DropdownSelect
        if (!datas.model.parentId) datas.model.parentId = 0
    } catch (e) {
        console.error(e)
    } finally {
        datas.loading = false
    }
  } else {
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

const closeDialog = () => {
  dialogVisible.value = false
  emits('closed')
}

const handleClosed = () => {
    // 重置表单
    if(editFormRef.value && editFormRef.value.form) {
        editFormRef.value.form.resetFields()
    }
}

const submitForm = async () => {
  // 关键修复：FormBox组件暴露了form引用，需要通过 editFormRef.value.form 来访问 el-form 的 validate
  if (!editFormRef.value || !editFormRef.value.form) return
  
  await editFormRef.value.form.validate(async (valid) => {
    if (valid) {
      datas.loading = true
      try {
        const payload = { ...datas.model }
        // 处理 DropdownSelect 可能返回数组的情况
        if (Array.isArray(payload.parentId)) {
           payload.parentId = payload.parentId.length > 0 ? payload.parentId[payload.parentId.length - 1] : 0
        }
        if (payload.parentId === 0) payload.parentId = null 

        if (currentId.value > 0) {
            await ManagerMenuApi.updateMenu(currentId.value, payload)
            proxy.$message.success('保存成功')
        } else {
            await ManagerMenuApi.createMenu(payload)
            proxy.$message.success('新增成功')
        }
        
        dialogVisible.value = false
        emits('saved')
      } catch (e) {
        console.error(e)
      } finally {
        datas.loading = false
      }
    }
  })
}
</script>

<style scoped>
/* .label-help {
  display: inline-flex;
  align-items: center;
}
.label-help .qtip {
  margin-left: 4px;
  cursor: help;
  color: #909399;
  font-size: 14px;
} */
</style>
