<template>
  <div class="dialog-box">
    <!-- 弹框使用 -->
    <el-dialog
      :title="dialogTitle"
      width="820px"
      v-model="dialogVisible"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content content-form">
            <div class="form-wrapper" style="width:100%">
              <!-- 上级组织 -->
              <el-form-item prop="parentId" label="上级组织:">
                <dropdown-select 
                  v-model="datas.model.parentId" 
                  :data="datas.parentList" 
                  :props-options="{label:'name'}" 
                  :disabled-id="datas.model.id" 
                  placeholder="无 (作为根组织)"
                  :clearable="true"
                ></dropdown-select>
              </el-form-item>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="name" label="组织名称:">
                    <el-input v-model="datas.model.name" placeholder="必填，50字符内"></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="code" label="组织编码:">
                    <el-input v-model="datas.model.code" placeholder="可选，唯一标识"></el-input>
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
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
                <el-col :span="12">
                  <el-form-item prop="leader" label="负责人:">
                    <el-input v-model="datas.model.leader" placeholder="负责人姓名"></el-input>
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="phone" label="联系电话:">
                    <el-input v-model="datas.model.phone" placeholder="联系电话"></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="sortOrder" label="排序数字:">
                    <el-input-number
                      v-model="datas.model.sortOrder"
                      :min="0"
                      :max="99999999"
                      :step="1"
                      :precision="0"
                      style="width: 100%"
                    />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-form-item prop="address" label="详细地址:">
                <el-input v-model="datas.model.address" placeholder="地址"></el-input>
              </el-form-item>

              <el-form-item label="是否启用:">
                <el-switch v-model="datas.model.isActive"></el-switch>
              </el-form-item>

              <el-form-item label="备注描述:">
                <el-input type="textarea" v-model="datas.model.description" placeholder="500个字符内" :rows="3"></el-input>
              </el-form-item>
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
import { ref, reactive, getCurrentInstance, computed, watch } from 'vue'
import FormBox from '@/components/layout/FormBox.vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import orgApi from '@/api/system/org.js'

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

const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑组织' : '新增组织'))

// 默认模型
const createDefaultModel = (id = 0, parentId = null) => ({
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
  description: ''
})

const datas = reactive({
  loading: false,
  parentList: [],
  model: createDefaultModel(),
  rules: {
    name: [{ required: true, message: '请输入组织名称', trigger: 'blur' }],
    type: [{ required: true, message: '请选择组织类型', trigger: 'change' }]
  }
})

// 初始化
const init = async () => {
  // 1. 加载树形数据用于选择父级
  try {
    const res = await orgApi.getTree({ isActive: true }) // 仅加载启用的作为父级候选项
    // 增加一个"无父级"选项? 不用，DropdownSelect支持清空
    datas.parentList = res.data || []
  } catch (e) {
    console.error(e)
  }

  // 2. 加载详情或重置
  if (props.id > 0) {
    datas.loading = true
    try {
      const res = await orgApi.get(props.id)
      datas.model = res.data
      // 修正 parentId null 为 0 以适配 DropdownSelect (视组件实现而定)
      if (!datas.model.parentId) datas.model.parentId = 0
    } finally {
      datas.loading = false
    }
  } else {
    datas.model = createDefaultModel(0, props.parentId)
  }
}

// 监听打开
watch(() => props.modelValue, (val) => {
  if (val) init()
})

const closeDialog = () => {
  dialogVisible.value = false
}

const handleClosed = () => {
  datas.model = createDefaultModel()
  emits('closed')
}

const submitForm = async () => {
  editFormRef.value.validate(async (valid) => {
    if (!valid) return
    datas.loading = true
    try {
      // 构造提交数据
      const postData = { ...datas.model }
      if (postData.parentId === 0) postData.parentId = null // 还原为 null

      if (postData.id > 0) {
        await orgApi.update(postData.id, postData)
      } else {
        await orgApi.create(postData)
      }
      proxy.$message.success('保存成功')
      emits('saved')
      closeDialog()
    } catch (err) {
      // 错误由拦截器或 api wrapper 处理，但也可能抛出
    } finally {
      datas.loading = false
    }
  })
}
</script>

<style scoped>
.form-wrapper {
  padding: 10px;
}
</style>
