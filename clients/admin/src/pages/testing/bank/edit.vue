<script setup>
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { TestingApi } from '@/api/testing'
import TagInput from '@/components/control/TagInput.vue'
import FormBox from '@/components/layout/FormBox.vue'
import UploadImage from '@/components/upload/UploadImage.vue'

const props = defineProps({
  modelValue: { type: Boolean, default: false }, // 控制弹窗显示
  asDialog: { type: Boolean, default: true }, // 是否作为弹窗使用（可复用于页面嵌入）
  id: { type: Number, default: 0 }, // 编辑对象的ID，0表示新增
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
const { t } = useI18n()
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

// 计算属性：控制弹窗显隐（双向绑定）
const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

// 工厂方法：创建默认实体模型
function createDefaultModel(id = 0) {
  return {
    id,
    name: '', // 题库名称
    description: '', // 描述
    cover: '', // 封面图URL
    tags: '', // 标签（逗号分隔）
    courseId: null, // 关联课程ID（可选）
    isActive: true, // 是否启用
    sortOrder: 100, // 排序值（默认100）
  }
}

const datas = reactive({
  loading: false,
  courseOptions: [], // 课程下拉选项缓存
  model: createDefaultModel(props.id),
  // 表单验证规则
  rules: {
    name: [
      { required: true, message: t('testing.bank.validate.nameRequired'), trigger: 'blur' },
      { max: 200, message: t('testing.bank.validate.nameMax'), trigger: 'blur' },
    ],
    sortOrder: [
      { required: true, message: t('testing.bank.validate.sortRequired'), trigger: 'blur' },
      { pattern: /^\+?(\d+)$/, message: t('testing.bank.validate.sortPattern'), trigger: 'blur' },
    ],
  },
})

// 计算属性：动态标题
const dialogTitle = computed(() => (datas.model.id > 0 ? t('testing.bank.dialog.edit') : t('testing.bank.dialog.add')))

const currentId = computed(() => props.id || 0)

// API: 加载课程下拉列表
async function loadCourseOptions() {
  await proxy.$api.request({
    url: `/api/admin/learning/courses/options?limit=100`,
    success(res) {
      const items = (res.data && res.data.items) ? res.data.items : (res.data || [])
      datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
    },
  })
}

// 初始化数据：加载字典 + 获取详情
async function initData() {
  await loadCourseOptions()
  // 如果是编辑模式，拉取后端最新数据
  if (currentId.value) {
    datas.loading = true
    try {
      const res = await TestingApi.getBank(currentId.value)
      datas.model = res.data
    }
    finally {
      datas.loading = false
    }
  }
}

// 提交表单
function submitForm() {
  editFormRef.value.form.validate(async (valid) => {
    if (!valid)
      return

    const payload = { ...datas.model }
    // 判断新增还是修改
    const isEdit = Boolean(currentId.value || (datas.model.id && datas.model.id > 0))
    const targetId = currentId.value || datas.model.id || 0

    datas.loading = true
    try {
      if (isEdit) {
        await TestingApi.updateBank(targetId, payload)
      }
      else {
        await TestingApi.createBank(payload)
      }
      proxy.$message.success(t('common.success'))
      emits('saved', payload) // 通知父组件刷新列表
      closeDialog()
    }
    catch (e) {
      // handled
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

// 监听 ID 或 弹窗显示状态变化，重置表单
watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    datas.model = createDefaultModel(nid || 0)
    await initData()
  }
})

// 非弹窗模式下（如页面嵌入），挂载时直接初始化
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
      top="5vh"
      width="760px"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane :label="$t('common.tips')" name="info">
          <template #label>
            <span>{{ $t('testing.bank.title') }}</span>
          </template>
          <div class="tab-content">
            <div class="form-wrapper" style="width:100%">
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="name" :label="$t('testing.bank.name')">
                    <el-input
                      v-model="datas.model.name"
                      :placeholder="$t('testing.bank.placeholder.inputName')"
                    />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="courseId">
                    <template #label>
                      <span class="label-help">
                        <span>{{ $t('testing.bank.course') }}</span>
                        <el-tooltip placement="top" effect="dark" :content="$t('testing.bank.tips.course')">
                          <el-icon class="qtip">
                            <QuestionFilled />
                          </el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-select
                      v-model="datas.model.courseId"
                      :placeholder="$t('common.placeholder.select')"
                      clearable
                      filterable
                    >
                      <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="isActive" :label="$t('testing.bank.isActive')">
                    <el-switch v-model="datas.model.isActive" />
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
                <UploadImage v-model="datas.model.cover" />
              </el-form-item>

              <el-form-item prop="description" :label="$t('testing.bank.description')">
                <el-input
                  v-model="datas.model.description"
                  type="textarea"
                  :placeholder="$t('testing.bank.placeholder.inputDesc')"
                  :rows="3"
                />
              </el-form-item>
              <el-form-item prop="tags">
                <template #label>
                  <span class="label-help">
                    <span>{{ $t('testing.bank.tags') }}</span>
                    <el-tooltip placement="top" effect="dark" :content="$t('testing.bank.tips.tags')">
                      <el-icon class="qtip">
                        <QuestionFilled />
                      </el-icon>
                    </el-tooltip>
                  </span>
                </template>
                <TagInput v-model="datas.model.tags" />
              </el-form-item>
            </div>
          </div>
        </el-tab-pane>
      </FormBox>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="closeDialog">
            {{ $t('common.cancel') }}
          </el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            {{ $t('common.confirm') }}
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>
