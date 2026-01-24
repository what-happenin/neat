<script setup>
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import { TestingApi } from '@/api/testing.js'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import FormBox from '@/components/layout/FormBox.vue'

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
  parentId: { type: [Number, String], default: null },
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

function createDefaultModel(id = 0, parentId = null) {
  return {
    id,
    questionBankId: null,
    parentId,
    name: '',
    code: '',
    description: '',
    sortOrder: 100,
    isActive: true,
  }
}

const datas = reactive({
  loading: false,
  parentList: [],
  bankOptions: [],
  model: createDefaultModel(props.id, props.parentId != null ? Number(props.parentId) : null),
  rules: {
    questionBankId: [
      { required: true, message: '请选择所属题库', trigger: 'change' },
    ],
    name: [
      { required: true, message: '请输入分类名称', trigger: 'blur' },
    ],
    code: [
      { max: 50, message: '分类编码不可超出50字符', trigger: 'blur' },
    ],
    sortOrder: [
      { required: true, message: '请输入排序数字', trigger: 'blur' },
      { pattern: /^\+?(\d+)$/, message: '只能为正整数', trigger: 'blur' },
    ],
  },
})

const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑' : '新增'))

const currentId = computed(() => props.id || 0)

async function loadBankOptions() {
  const res = await TestingApi.getBankOptions({ limit: 500 })
  const items = res.data?.items || res.data || []
  datas.bankOptions = items.map(x => ({ id: x.id, name: x.name }))
}

async function loadParentList() {
  if (!datas.model.questionBankId) {
    datas.parentList = []
    return
  }
  const res = await TestingApi.getCategoryOptions({
    questionBankId: datas.model.questionBankId,
    includeNone: false,
  })
  datas.parentList = res.data.items || []
}

async function onBankChanged() {
  datas.model.parentId = null
  await loadParentList()
}

async function initData() {
  // 编辑加载详情
  if (currentId.value) {
    datas.loading = true
    try {
      const res = await TestingApi.getCategory(currentId.value)
      datas.model = res.data
    }
    finally {
      datas.loading = false
    }
  }
  else {
    // 新增时带入父级
    if (props.parentId != null) {
      datas.model.parentId = Number(props.parentId)
    }
    else {
      const qParentId = proxy?.$route?.query?.parentId
      if (qParentId != null)
        datas.model.parentId = Number.parseInt(qParentId)
    }
  }

  await loadBankOptions()
  // 仅当选择了题库时才加载父类列表
  if (datas.model.questionBankId) {
    await loadParentList()
  }
}

function submitForm() {
  editFormRef.value.form.validate(async (valid) => {
    if (!valid)
      return

    datas.loading = true
    try {
      const payload = { ...datas.model }
      if (Array.isArray(payload.parentId)) {
        payload.parentId = payload.parentId[payload.parentId.length - 1]
      }
      if (payload.parentId === 0)
        payload.parentId = null

      const isEdit = Boolean(currentId.value || (payload.id && payload.id > 0))
      const targetId = currentId.value || payload.id || 0

      let res
      if (isEdit) {
        res = await TestingApi.updateCategory(targetId, payload)
        proxy.$message.success('修改成功')
      }
      else {
        res = await TestingApi.createCategory(payload)
        proxy.$message.success('新增成功')
      }

      if (props.asDialog) {
        emits('saved', res.data)
        closeDialog()
      }
      else {
        proxy.$common.linkUrl('/testing/category/list')
      }
    }
    catch (e) {
      // error handled by request interceptor
    }
    finally {
      datas.loading = false
    }
  })
}

function closeDialog() {
  emits('update:modelValue', false)
}

function handleClosed() {
  emits('closed')
}

watch(() => [props.id, props.parentId, props.modelValue], async ([nid, npid, vis]) => {
  if (props.asDialog && vis) {
    datas.model = createDefaultModel(nid || 0, npid != null ? Number(npid) : null)
    await initData()
  }
})

onMounted(async () => {
  if (!props.asDialog) {
    await initData()
  }
})
</script>

<template>
  <div class="dialog-box">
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
              <!-- 第一行：题库和父类（联动） -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="questionBankId" label="所属题库:">
                    <el-select v-model="datas.model.questionBankId" placeholder="请选择题库" filterable class="w-100" @change="onBankChanged">
                      <el-option v-for="b in datas.bankOptions" :key="b.id" :label="b.name" :value="b.id" />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="parentId" label="所属父类:">
                    <DropdownSelect
                      v-model="datas.model.parentId"
                      :data="datas.parentList"
                      :props-options="{ label: 'name' }"
                      :disabled-id="datas.model.id"
                      :disabled="!datas.model.questionBankId"
                      :clearable="true"
                      placeholder="请选择"
                    />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第二行：分类名称 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="name" label="分类名称:">
                    <el-input v-model="datas.model.name" placeholder="必填，100字符内" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="code" label="分类编码:">
                    <el-input v-model="datas.model.code" placeholder="保存后自动生成" :disabled="true" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="sortOrder" label="排序数字">
                    <el-input-number
                      v-model="datas.model.sortOrder"
                      :min="0"
                      :max="99999999"
                      :step="1"
                      :precision="0"
                      placeholder="数字越小越前"
                    />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item label="是否启用:">
                    <el-switch v-model="datas.model.isActive" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-form-item label="分类描述:">
                <el-input v-model="datas.model.description" type="textarea" placeholder="500个字符内" :rows="4" />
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

<style scoped>
</style>
