<script setup>
import { computed, getCurrentInstance, nextTick, onMounted, reactive, ref, watch } from 'vue'
import { createApi } from '@/api/client-factory'
import { SysOrgApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import FormBox from '@/components/layout/FormBox.vue'

// props & emits
const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
  parentId: { type: [Number, String], default: null },
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
// 获取全局属性
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)
const sysOrgApi = createApi(SysOrgApi)

// 弹框可见性
const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const currentId = computed(() => props.id || 0)
const dialogTitle = computed(() => (currentId.value > 0 ? '编辑组织' : '新增组织'))

// 默认模型
function createDefaultModel(id = 0, parentId = null) {
  return {
    id,
    parentId: parentId || 0, // 0表示无父级
    name: '',
    code: '',
    type: 200, // 默认部门
    leader: '',
    phone: '',
    address: '',
    sortOrder: 99,
    isActive: true,
    description: '',
  }
}

const datas = reactive({
  loading: false,
  parentList: [],
  model: createDefaultModel(),
  rules: {
    name: [{ required: true, message: '请输入组织名称', trigger: 'blur' }],
    type: [{ required: true, message: '请选择组织类型', trigger: 'change' }],
  },
})

// 加载上级组织树 (使用 lightweight options)
async function loadParentList() {
  try {
    const res = await sysOrgApi.apiAdminSystemSysOrgOptionsGet(undefined, undefined, true).then(res => res.data) // 仅加载启用的作为父级候选项
    datas.parentList = res.items || []
  }
  catch (e) {
    console.error(e)
  }
}

// 初始化
async function initData() {
  await loadParentList()

  // 加载详情或重置
  if (currentId.value > 0) {
    datas.loading = true
    try {
      const res = await sysOrgApi.apiAdminSystemSysOrgIdGet(currentId.value).then(res => res.data)
      datas.model = res
      // 修正 parentId null 为 0 以适配 DropdownSelect (视组件实现而定)
      if (!datas.model.parentId)
        datas.model.parentId = 0
    }
    finally {
      datas.loading = false
    }
  }
  else {
    datas.model = createDefaultModel(0, props.parentId ? Number(props.parentId) : 0)
  }
}

// 监听打开
watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    await initData()
  }
})

// 非弹窗模式下（如页面嵌入），挂载时直接初始化
onMounted(async () => {
  if (!props.asDialog) {
    await initData()
  }
})

function closeDialog() {
  dialogVisible.value = false
  emits('closed')
}
function handleClosed() {
  emits('closed')
}

function submitForm() {
  // 关键修复：FormBox组件暴露了form引用，需要通过 editFormRef.value.form 来访问 el-form 的 validate
  editFormRef.value.form.validate(async (valid) => {
    if (!valid)
      return

    datas.loading = true
    try {
      const payload = { ...datas.model }
      // 处理 DropdownSelect 可能返回数组的情况
      if (Array.isArray(payload.parentId)) {
        payload.parentId = payload.parentId.length > 0 ? payload.parentId[payload.parentId.length - 1] : 0
      }
      if (payload.parentId === 0)
        payload.parentId = null // 后端通常用 null 表示根节点

      if (currentId.value > 0) {
        await sysOrgApi.apiAdminSystemSysOrgIdPut(currentId.value, payload)
        proxy.$message.success('修改成功')
      }
      else {
        await sysOrgApi.apiAdminSystemSysOrgPost(payload)
        proxy.$message.success('新增成功')
      }
      emits('saved')

      // 使用 nextTick 关闭，确保 UI 状态同步
      nextTick(() => {
        closeDialog()
      })
    }
    catch (e) {
      // error handled by request interceptor
    }
    finally {
      datas.loading = false
    }
  })
}
</script>

<template>
  <div class="dialog-box">
    <!-- 弹框使用 -->
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      width="820px"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content content-form">
            <div class="form-wrapper" style="width:100%">
              <!-- 第一行：上级组织和组织类型 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="parentId" label="上级组织:">
                    <DropdownSelect
                      v-model="datas.model.parentId"
                      :data="datas.parentList"
                      :props-options="{ label: 'name' }"
                      :disabled-id="datas.model.id"
                      placeholder="无 (作为根组织)"
                      :clearable="true"
                    />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="type" label="组织类型:">
                    <el-select v-model="datas.model.type" placeholder="请选择类型" style="width:100%">
                      <el-option label="公司" :value="10" />
                      <el-option label="学校" :value="100" />
                      <el-option label="部门" :value="200" />
                      <el-option label="班级" :value="300" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第二行：名称和编码 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="name" label="组织名称:">
                    <el-input v-model="datas.model.name" placeholder="必填，50字符内" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="code" label="组织编码:">
                    <el-input v-model="datas.model.code" placeholder="可选，唯一标识" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第三行：负责人和电话 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="leader" label="负责人:">
                    <el-input v-model="datas.model.leader" placeholder="负责人姓名" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="phone" label="联系电话:">
                    <el-input v-model="datas.model.phone" placeholder="联系电话" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第四行：排序和启用 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="sortOrder" label="排序数字:">
                    <el-input-number
                      v-model="datas.model.sortOrder"
                      :min="0"
                      :max="99999999"
                      :step="1"
                      :precision="0"
                      style="width: 100%"
                      controls-position="right"
                    />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item label="是否启用:">
                    <el-switch v-model="datas.model.isActive" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-form-item prop="address" label="详细地址:">
                <el-input v-model="datas.model.address" placeholder="地址" />
              </el-form-item>

              <el-form-item label="备注描述:">
                <el-input v-model="datas.model.description" type="textarea" placeholder="500个字符内" :rows="3" />
              </el-form-item>
            </div>
          </div>
        </el-tab-pane>
      </FormBox>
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
