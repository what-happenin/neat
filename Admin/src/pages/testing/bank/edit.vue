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
        <el-tab-pane :label="$t('common.tips')" name="info">
          <template #label>
             <span>{{ $t('testing.bank.title') }}</span> 
          </template>
          <div class="tab-content">
            <div class="form-wrapper" style="width:100%">
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="name" :label="$t('testing.bank.name')">
                    <el-input v-model="datas.model.name" :placeholder="$t('testing.bank.placeholder.inputName')"></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="courseId">
                    <template #label>
                      <span class="label-help">
                        <span>{{ $t('testing.bank.course') }}</span>
                        <el-tooltip placement="top" effect="dark"
                          :content="$t('testing.bank.tips.course')">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-select v-model="datas.model.courseId" :placeholder="$t('common.placeholder.select')" clearable filterable>
                      <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="isActive" :label="$t('testing.bank.isActive')">
                    <el-switch v-model="datas.model.isActive"></el-switch>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="sortOrder" :label="$t('testing.bank.sortOrder')">
                    <el-input-number
                      v-model="datas.model.sortOrder"
                      :min="0"
                      :max="99999999"
                      :step="1"
                      :precision="0"
                      :placeholder="$t('testing.bank.placeholder.inputSort')"
                    />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-form-item prop="cover" :label="$t('testing.bank.cover')">
                <upload-image v-model="datas.model.cover" />
              </el-form-item>

              <el-form-item prop="description" :label="$t('testing.bank.description')">
                <el-input type="textarea" v-model="datas.model.description" :placeholder="$t('testing.bank.placeholder.inputDesc')" :rows="3"></el-input>
              </el-form-item>
              <el-form-item prop="tags">
                <template #label>
                  <span class="label-help">
                    <span>{{ $t('testing.bank.tags') }}</span>
                    <el-tooltip placement="top" effect="dark"
                      :content="$t('testing.bank.tips.tags')">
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
          <el-button @click="closeDialog">{{ $t('common.cancel') }}</el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">{{ $t('common.confirm') }}</el-button>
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
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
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
const dialogTitle = computed(() => (datas.model.id > 0 ? t('testing.bank.dialog.edit') : t('testing.bank.dialog.add')))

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
      { required: true, message: t('testing.bank.placeholder.inputName'), trigger: 'blur' },
      // { max: 200, message: t('testing.bank.placeholder.inputName'), trigger: 'blur' },
    ],
    sortOrder: [
      { required: true, message: t('testing.bank.placeholder.inputSort'), trigger: 'blur' },
      { pattern: /^[+]{0,1}(\d+)$/, message: t('testing.bank.placeholder.inputSort'), trigger: 'blur' },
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
    const successMsg = t('common.success')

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
