<template>
  <div class="dialog-box">
    <el-dialog
      :title="dialogTitle"
      top="5vh"
      width="760px"
      v-model="dialogVisible"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content">
            <div class="form-wrapper" style="width:100%">
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="name" label="题库名称">
                    <el-input v-model="datas.model.name" placeholder="必填，200字符内"></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="courseId">
                    <template #label>
                      <span class="label-help">
                        <span>所属课程</span>
                        <el-tooltip placement="top" effect="dark"
                          content="可选项。关联课程后，该题库可被课程引用；不关联课程则为独立题库。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-select v-model="datas.model.courseId" placeholder="请选择" clearable filterable>
                      <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="isActive" label="是否启用">
                    <el-switch v-model="datas.model.isActive"></el-switch>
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

              <el-form-item prop="cover" label="题库封面">
                <upload-image v-model="datas.model.cover" />
              </el-form-item>

              <el-form-item prop="description" label="题库描述">
                <el-input type="textarea" v-model="datas.model.description" placeholder="1000字符内" :rows="3"></el-input>
              </el-form-item>
              <el-form-item prop="tags">
                <template #label>
                  <span class="label-help">
                    <span>标签</span>
                    <el-tooltip placement="top" effect="dark"
                      content="输入标签后按 Enter 或逗号添加，支持多个标签；点击标签右侧 × 可删除。">
                      <el-icon class="qtip"><QuestionFilled /></el-icon>
                    </el-tooltip>
                  </span>
                </template>
                <TagInput v-model="datas.model.tags" />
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
import { ref, reactive, getCurrentInstance, computed, watch, onMounted } from 'vue'
import FormBox from '@/components/layout/FormBox.vue'
import UploadImage from '@/components/upload/UploadImage.vue'
import TagInput from '@/components/control/TagInput.vue'
import { QuestionFilled } from '@element-plus/icons-vue'

const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 }
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (val) => emits('update:modelValue', val),
})
const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑题库' : '新增题库'))

const createDefaultModel = (id = 0) => ({
  id,
  name: '',
  description: '',
  cover: '',
  tags: '',
  courseId: null,
  isActive: true,
  sortOrder: 100,
})

const datas = reactive({
  loading: false,
  courseOptions: [],
  model: createDefaultModel(props.id),
  rules: {
    name: [
      { required: true, message: '请输入题库名称', trigger: 'blur' },
      { max: 200, message: '名称不可超过200字符', trigger: 'blur' },
    ],
    sortOrder: [
      { required: true, message: '请输入排序数字', trigger: 'blur' },
      { pattern: /^[+]{0,1}(\d+)$/, message: '只能为正整数', trigger: 'blur' },
    ],
  },
})

const currentId = computed(() => props.id || 0)

const loadCourseOptions = async () => {
  await proxy.$api.request({
    url: `/api/learning/courses`,
    success(res) {
      const list = res.data || []
      datas.courseOptions = list.map(x => ({ id: x.id, name: x.name }))
    }
  })
}

const initData = async () => {
  await loadCourseOptions()
  if (currentId.value) {
    await proxy.$api.request({
      url: `/api/testing/question-banks/${currentId.value}`,
      loading: true,
      success(res) {
        datas.model = res.data
      }
    })
  }
}

const submitForm = () => {
  editFormRef.value.form.validate((valid) => {
    if (!valid) return

    const payload = { ...datas.model }
    const isEdit = Boolean(currentId.value || (datas.model.id && datas.model.id > 0))
    const targetId = currentId.value || datas.model.id || 0
    const method = isEdit ? 'put' : 'post'
    const url = isEdit ? `/api/testing/question-banks/${targetId}` : `/api/testing/question-banks`
    const successMsg = isEdit ? '修改成功' : '新增成功'

    proxy.$api.request({
      method,
      url,
      data: payload,
      successMsg,
      beforeSend() { datas.loading = true },
      success(res) {
        emits('saved', res.data)
        closeDialog()
      },
      complete() { datas.loading = false }
    })
  })
}

const closeDialog = () => {
  emits('update:modelValue', false)
}

const handleClosed = () => {
  emits('closed')
}

watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    datas.model = createDefaultModel(nid || 0)
    await initData()
  }
})

onMounted(async () => {
  if (!props.asDialog) {
    await initData()
  }
})
</script>

