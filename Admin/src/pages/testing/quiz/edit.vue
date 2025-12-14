<template>
  <div class="dialog-box">
    <el-dialog :title="dialogTitle" top="5vh" width="860px" v-model="dialogVisible" append-to-body destroy-on-close @closed="handleClosed">
      <dt-form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content content-form">
            <div class="form-wrapper" style="width:100%">
              <el-row :gutter="20">
                <el-col :span="24">
                  <el-form-item prop="name" label="测验名称">
                    <el-input v-model="datas.model.name" placeholder="必填，200字符内" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="code" label="测验编码">
                    <el-input v-model="datas.model.code" placeholder="保存后自动生成" :disabled="true" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="testPaperId" label="关联试卷">
                    <el-select v-model="datas.model.testPaperId" placeholder="请选择试卷" filterable>
                      <el-option v-for="it in datas.paperOptions" :key="it.id" :label="it.name" :value="it.id" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="type" label="测验类型">
                    <el-select v-model="datas.model.type" placeholder="请选择">
                      <el-option label="考试" :value="1" />
                      <el-option label="练习" :value="2" />
                      <el-option label="作业" :value="3" />
                      <el-option label="比赛" :value="4" />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="contentType" label="内容类型">
                    <el-select v-model="datas.model.contentType" placeholder="请选择">
                      <el-option label="理论" :value="1" />
                      <el-option label="实操" :value="2" />
                      <el-option label="混合" :value="3" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="status" label="测验状态">
                    <el-select v-model="datas.model.status" placeholder="请选择">
                      <el-option label="草稿" :value="0" />
                      <el-option label="已发布" :value="1" />
                      <el-option label="已归档" :value="2" />
                      <el-option label="已暂停" :value="3" />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="sortOrder" label="排序数字">
                    <el-input-number v-model="datas.model.sortOrder" :min="0" :max="99999999" :step="1" :precision="0" placeholder="数字越小越前" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="startTime" label="开始时间">
                    <el-date-picker v-model="datas.model.startTime" type="datetime" placeholder="选择开始时间" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="endTime" label="结束时间">
                    <el-date-picker v-model="datas.model.endTime" type="datetime" placeholder="选择结束时间" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="duration" label="时长(分钟)">
                    <el-input-number v-model="datas.model.duration" :min="1" :max="100000" :step="1" :precision="0" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="isActive" label="是否启用">
                    <el-switch v-model="datas.model.isActive" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="passScore" label="及格分数">
                    <el-input-number v-model="datas.model.passScore" :min="0" :max="100000" :step="1" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="maxAttempts" label="最大考试次数">
                    <el-input-number v-model="datas.model.maxAttempts" :min="1" :max="1000" :step="1" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item prop="shuffleQuestions" label="打乱题目顺序">
                    <el-switch v-model="datas.model.shuffleQuestions" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="shuffleOptions" label="打乱选项顺序">
                    <el-switch v-model="datas.model.shuffleOptions" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="allowViewWrongAnswers" label="允许查看错题">
                    <el-switch v-model="datas.model.allowViewWrongAnswers" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-form-item label="考试说明">
                <el-input type="textarea" v-model="datas.model.instructions" placeholder="2000字符内" :rows="3" />
              </el-form-item>
            </div>
          </div>
        </el-tab-pane>
      </dt-form-box>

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
import { ref, reactive, getCurrentInstance, computed, watch, onMounted } from 'vue'
import DtFormBox from '@/components/layout/DtFormBox.vue'

const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

const props = defineProps({ modelValue: { type: Boolean, default: false }, asDialog: { type: Boolean, default: true }, id: { type: Number, default: 0 } })
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])

const dialogVisible = computed({ get: () => props.modelValue, set: (val) => emits('update:modelValue', val) })
const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑' : '新增'))

const createDefaultModel = (id = 0) => ({
  id,
  name: '',
  code: '',
  description: '',
  type: 1,
  contentType: 1,
  status: 1,
  isActive: true,
  sortOrder: 100,
  startTime: null,
  endTime: null,
  duration: 60,
  passScore: 60,
  maxAttempts: 1,
  shuffleQuestions: false,
  shuffleOptions: false,
  allowViewWrongAnswers: false,
  instructions: '',
  courseId: null,
  testPaperId: null,
})

const datas = reactive({
  loading: false,
  paperOptions: [],
  model: createDefaultModel(props.id),
  rules: {
    name: [{ required: true, message: '请输入测验名称', trigger: 'blur' }],
    testPaperId: [{ required: true, message: '请选择试卷', trigger: 'change' }],
    startTime: [{ required: true, message: '请选择开始时间', trigger: 'change' }],
    endTime: [{ required: true, message: '请选择结束时间', trigger: 'change' }],
    duration: [{ required: true, message: '请输入时长', trigger: 'blur' }],
  },
})

const currentId = computed(() => props.id || 0)

const loadPaperOptions = async () => {
  await proxy.$api.request({ url: `/testing/paper/options?limit=200`, success(res) { const items = res.data?.items || res.data || []; datas.paperOptions = items.map(x => ({ id: x.id, name: x.name })) } })
}

const initData = async () => {
  if (currentId.value) {
    await proxy.$api.request({ url: `/testing/quiz/${currentId.value}`, loading: true, success(res) { datas.model = res.data } })
  }
  await loadPaperOptions()
}

const submitForm = () => {
  editFormRef.value.form.validate((valid) => {
    if (!valid) return
    const payload = { ...datas.model }
    const isEdit = Boolean(currentId.value || (payload.id && payload.id > 0))
    const targetId = currentId.value || payload.id || 0
    const method = isEdit ? 'put' : 'post'
    const url = isEdit ? `/testing/quiz/${targetId}` : `/testing/quiz`
    const successMsg = isEdit ? '修改成功' : '新增成功'

    proxy.$api.request({ method, url, data: payload, successMsg, beforeSend: () => datas.loading = true, success(res) { emits('saved', res.data); closeDialog() }, complete: () => datas.loading = false })
  })
}

const closeDialog = () => emits('update:modelValue', false)
const handleClosed = () => emits('closed')

watch(() => [props.id, props.modelValue], async ([nid, vis]) => { if (props.asDialog && vis) { datas.model = createDefaultModel(nid || 0); await initData() } })

onMounted(async () => { if (!props.asDialog) { await initData() } })
</script>

