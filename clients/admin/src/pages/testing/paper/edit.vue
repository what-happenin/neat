<script setup>
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import FormBox from '@/components/layout/FormBox.vue'

const props = defineProps({ modelValue: { type: Boolean, default: false }, asDialog: { type: Boolean, default: true }, id: { type: Number, default: 0 } })
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

const dialogVisible = computed({ get: () => props.modelValue, set: val => emits('update:modelValue', val) })
function createDefaultModel(id = 0) {
  return {
    id,
    name: '',
    code: '',
    description: '',
    type: 1,
    status: 0,
    isActive: true,
    sortOrder: 100,
    totalScore: 100,
    passScore: 60,
    questionBankId: null,
  }
}

const datas = reactive({
  loading: false,
  bankOptions: [],
  model: createDefaultModel(props.id),
  rules: {
    name: [{ required: true, message: '请输入试卷名称', trigger: 'blur' }],
    totalScore: [{ required: true, message: '请输入总分', trigger: 'blur' }],
    passScore: [{ required: true, message: '请输入及格分数', trigger: 'blur' }],
  },
})

const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑' : '新增'))

const currentId = computed(() => props.id || 0)

async function loadBankOptions() {
  await proxy.$api.request({ url: `/api/admin/testing/question-banks/options?limit=200`, success(res) { const items = res.data?.items || res.data || []; datas.bankOptions = items.map(x => ({ id: x.id, name: x.name })) } })
}

async function initData() {
  if (currentId.value) {
    await proxy.$api.request({ url: `/api/admin/testing/test-papers/${currentId.value}`, loading: true, success(res) { datas.model = res.data } })
  }
  await loadBankOptions()
}

function submitForm() {
  editFormRef.value.form.validate((valid) => {
    if (!valid)
      return
    const payload = { ...datas.model }
    const isEdit = Boolean(currentId.value || (payload.id && payload.id > 0))
    const targetId = currentId.value || payload.id || 0
    const method = isEdit ? 'put' : 'post'
    const url = isEdit ? `/api/admin/testing/test-papers/${targetId}` : `/api/admin/testing/test-papers`
    const successMsg = isEdit ? '修改成功' : '新增成功'

    proxy.$api.request({ method, url, data: payload, successMsg, beforeSend: () => datas.loading = true, success(res) { emits('saved', res.data); closeDialog() }, complete: () => datas.loading = false })
  })
}

const closeDialog = () => emits('update:modelValue', false)
const handleClosed = () => emits('closed')

watch(() => [props.id, props.modelValue], async ([nid, vis]) => { if (props.asDialog && vis) { datas.model = createDefaultModel(nid || 0); await initData() } })

onMounted(async () => { if (!props.asDialog) { await initData() } })
</script>

<template>
  <div class="dialog-box">
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      top="5vh"
      width="860px"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content content-form">
            <div class="form-wrapper" style="width:100%">
              <el-row :gutter="20">
                <el-col :span="24">
                  <el-form-item prop="name" label="试卷名称">
                    <el-input v-model="datas.model.name" placeholder="必填，200字符内" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="code" label="试卷编码">
                    <el-input v-model="datas.model.code" placeholder="保存后自动生成" :disabled="true" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="questionBankId" label="关联题库">
                    <el-select v-model="datas.model.questionBankId" placeholder="请选择题库" filterable>
                      <el-option v-for="it in datas.bankOptions" :key="it.id" :label="it.name" :value="it.id" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="type" label="试卷类型">
                    <el-select v-model="datas.model.type" placeholder="请选择">
                      <el-option label="固定" :value="1" />
                      <el-option label="随机" :value="2" />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="status" label="试卷状态">
                    <el-select v-model="datas.model.status" placeholder="请选择">
                      <el-option label="草稿" :value="0" />
                      <el-option label="已发布" :value="1" />
                      <el-option label="已归档" :value="2" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="isActive" label="是否启用">
                    <el-switch v-model="datas.model.isActive" />
                  </el-form-item>
                </el-col>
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
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="totalScore" label="总分">
                    <el-input-number v-model="datas.model.totalScore" :min="0" :max="100000" :step="1" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="passScore" label="及格分数">
                    <el-input-number v-model="datas.model.passScore" :min="0" :max="100000" :step="1" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-form-item label="试卷描述">
                <el-input v-model="datas.model.description" type="textarea" placeholder="1000字符内" :rows="3" />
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
