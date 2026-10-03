<script setup>
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import FormBox from '@/components/layout/FormBox.vue'
import UploadImage from '@/components/upload/UploadImage.vue'

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})
const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑' : '新增'))

// 统一的默认模型工厂，避免多处硬编码默认值
function createDefaultModel(id = 0) {
  return {
    id,
    name: '',
    code: '',
    description: '',
    summary: '',
    cover: '',
    tags: '',
    type: 1, // Public
    level: 1, // Beginner
    status: 1, // 已发布（按你当前业务默认）
    isActive: true,
    sortOrder: 100,
    isRecommended: false,
    isHot: false,
    // 价格/时间/统计信息按需补全
    categoryId: null,
    instructorId: null,
    organizationId: null,
  }
}

const datas = reactive({
  loading: false,
  categoryTree: [], // 分类树（选择课程分类用）
  model: createDefaultModel(props.id),
  rules: {
    name: [
      { required: true, message: '请输入课程名称', trigger: 'blur' },
      { max: 200, message: '名称不可超过200字符', trigger: 'blur' },
    ],
    code: [
      { max: 50, message: '编码不可超过50字符', trigger: 'blur' },
    ],
    sortOrder: [
      { required: true, message: '请输入排序数字', trigger: 'blur' },
      { pattern: /^\+?(\d+)$/, message: '只能为正整数', trigger: 'blur' },
    ],
  },
})

// 初始化数据
async function initData() {
  // 编辑时先加载课程详情，确保 categoryId 被正确赋值
  if (currentId.value) {
    await proxy.$api.request({
      url: `/api/admin/learning/courses/${currentId.value}`,
      loading: true,
      success(res) {
        const m = res.data || {}
        if (Object.prototype.hasOwnProperty.call(m, 'categoryId')) {
          m.categoryId = m.categoryId === null ? null : Number(m.categoryId)
        }
        datas.model = m
      },
    })
  }

  // 再加载分类树，此时 categoryId 已准备好，组件可正确回显
  await proxy.$api.request({
    url: `/api/admin/learning/course-categories?includeNone=false`,
    success(res) {
      datas.categoryTree = res.data || []
    },
  })
}

// 计算当前 Id
const currentId = computed(() => props.id || 0)

// 提交
function submitForm() {
  editFormRef.value.form.validate((valid) => {
    if (!valid)
      return

    const payload = { ...datas.model }
    // 统一计算提交配置
    const isEdit = Boolean(currentId.value || (datas.model.id && datas.model.id > 0))
    const targetId = currentId.value || datas.model.id || 0
    const method = isEdit ? 'put' : 'post'
    const url = isEdit ? `/api/admin/learning/courses/${targetId}` : `/api/admin/learning/courses`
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
      complete() { datas.loading = false },
    })
  })
}

function closeDialog() {
  emits('update:modelValue', false)
}

function handleClosed() {
  emits('closed')
}

// 打开弹窗时刷新数据（用工厂函数重置默认值，避免手写对象重复）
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
              <!-- 第一行：课程名称（单独一行，占满宽度） -->
              <el-row :gutter="20">
                <el-col :span="24">
                  <el-form-item prop="name" label="课程名称">
                    <el-input v-model="datas.model.name" placeholder="必填，200字符内" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第二行：课程编码、课程分类 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="code" label="课程编码">
                    <el-input v-model="datas.model.code" placeholder="保存后自动生成" :disabled="true" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="categoryId" label="课程分类">
                    <DropdownSelect
                      v-model="datas.model.categoryId"
                      :data="datas.categoryTree"
                      :props-options="{ label: 'name' }"
                      placeholder="请选择"
                      :clearable="true"
                    />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第三行：课程类型、课程难度 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="type">
                    <template #label>
                      <span class="label-help">
                        <span>课程类型</span>
                        <el-tooltip
                          placement="top"
                          effect="dark"
                          content="公开课程：对所有用户开放；私有课程：仅特定用户可访问。"
                        >
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-select v-model="datas.model.type" placeholder="请选择">
                      <el-option label="公开课程" :value="1" />
                      <el-option label="私有课程" :value="2" />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="level" label="课程难度">
                    <el-select v-model="datas.model.level" placeholder="请选择">
                      <el-option label="初级" :value="1" />
                      <el-option label="中级" :value="2" />
                      <el-option label="高级" :value="3" />
                      <el-option label="专家级" :value="4" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第四行：课程状态、排序数字 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="status">
                    <template #label>
                      <span class="label-help">
                        <span>课程状态</span>
                        <el-tooltip
                          placement="top"
                          effect="dark"
                          content="草稿：编辑中；已发布：对用户可见；已归档：不再使用；已暂停：临时停用。"
                        >
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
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

              <!-- 第五行：是否启用、是否推荐、是否热门 -->
              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item prop="isActive" label="是否启用">
                    <el-switch v-model="datas.model.isActive" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="isRecommended" label="是否推荐">
                    <el-switch v-model="datas.model.isRecommended" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="isHot" label="是否热门">
                    <el-switch v-model="datas.model.isHot" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第六行：课程封面（单独一行） -->
              <el-form-item prop="cover" label="课程封面">
                <UploadImage v-model="datas.model.cover" />
              </el-form-item>

              <!-- 第七行：课程简介（单独一行） -->
              <el-form-item label="课程简介">
                <el-input v-model="datas.model.summary" type="textarea" placeholder="500字符内" :rows="3" />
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
