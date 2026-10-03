<script setup>
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import FormBox from '@/components/layout/FormBox.vue'

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
  parentId: { type: [Number, String], default: null },
  courseId: { type: [Number, String], default: null },
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})
const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑' : '新增'))

const difficultyOptions = [
  { value: 1, label: '简单' },
  { value: 2, label: '中等' },
  { value: 3, label: '困难' },
]

function createDefaultModel(id = 0, parentId = null, courseId = null) {
  return {
    id,
    parentId,
    name: '',
    code: '',
    description: '',
    sortOrder: 100,
    // 章节特有
    courseId: courseId != null ? Number(courseId) : null,
    isDirectory: false,
    isRequired: true,
    isActive: true,
    estimatedMinutes: 25,
    difficultyLevel: null,
  }
}

const datas = reactive({
  loading: false,
  courseOptions: [],
  parentList: [],
  model: createDefaultModel(props.id, props.parentId != null ? Number(props.parentId) : null, props.courseId),
  rules: {
    courseId: [{ required: true, message: '请选择所属课程', trigger: 'change' }],
    name: [{ required: true, message: '请输入章节名称', trigger: 'blur' }],
    code: [{ max: 50, message: '章节编码不可超出50字符', trigger: 'blur' }],
    sortOrder: [{ required: true, message: '请输入排序数字', trigger: 'blur' }, { pattern: /^\+?(\d+)$/, message: '只能为正整数', trigger: 'blur' }],
  },
})

const currentId = computed(() => props.id || 0)

async function loadCourseOptions() {
  await proxy.$api.request({
    url: `/api/admin/learning/courses/options?limit=200`,
    success(res) {
      const items = res.data?.items || []
      datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
    },
  })
}

async function loadParentList() {
  console.log('datas.model.courseId', datas.model.courseId)
  if (!datas.model.courseId) { datas.parentList = []; return }
  await proxy.$api.request({
    // 使用 options 接口，并开启 includeNone，提供“无父级”虚拟节点，便于清空为顶级
    // 注意：GET 请求不要使用 data 传参，浏览器将忽略 body；改用查询字符串或 params。
    url: `/api/admin/learning/chapters/options?courseId=${encodeURIComponent(datas.model.courseId)}&includeNone=false`,
    method: 'get',
    success(res) { datas.parentList = (res.data?.items) || [] },
  })
}

async function initData() {
  if (currentId.value) {
    await proxy.$api.request({
      url: `/api/admin/learning/chapters/${currentId.value}`,
      loading: true,
      success(res) {
        const m = res.data || {}
        datas.model = {
          id: m.id || 0,
          parentId: m.parentId ?? null,
          name: m.name || '',
          code: m.code || '',
          description: m.description || '',
          sortOrder: Number(m.sortOrder ?? 100),
          courseId: m.courseId ?? null,
          isDirectory: typeof m.isDirectory === 'boolean' ? m.isDirectory : false,
          isRequired: typeof m.isRequired === 'boolean' ? m.isRequired : true,
          isActive: typeof m.isActive === 'boolean' ? m.isActive : true,
          estimatedMinutes: Number(m.estimatedMinutes || 0),
          difficultyLevel: m.difficultyLevel ?? null,
        }
      },
    })
  }
  else {
    // 新增时使用 props 透传的 parentId/courseId 预填
    datas.model.parentId = props.parentId != null ? Number(props.parentId) : null
    datas.model.courseId = props.courseId != null ? Number(props.courseId) : datas.model.courseId
  }

  await loadParentList()
}

async function onCourseChanged() {
  // 切换课程时清空父章节选择并刷新父章节树
  datas.model.parentId = null
  await loadParentList()
}

function submitForm() {
  editFormRef.value.form.validate((valid) => {
    if (!valid)
      return

    const payload = { ...datas.model }

    // 归一化 parentId：级联取最后一个；0 视为 null
    if (Array.isArray(payload.parentId)) {
      payload.parentId = payload.parentId[payload.parentId.length - 1]
    }
    if (payload.parentId === 0)
      payload.parentId = null

    const isEdit = Boolean(currentId.value || (payload.id && payload.id > 0))
    const targetId = currentId.value || payload.id || 0
    const method = isEdit ? 'put' : 'post'
    const url = isEdit ? `/api/admin/learning/chapters/${targetId}` : `/api/admin/learning/chapters`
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

function closeDialog() { emits('update:modelValue', false) }
function handleClosed() { emits('closed') }

watch(() => [props.id, props.parentId, props.courseId, props.modelValue], async ([nid, npid, ncourseId, vis]) => {
  if (props.asDialog && vis) {
    datas.model = createDefaultModel(nid || 0, npid != null ? Number(npid) : null, ncourseId)
    await loadCourseOptions()
    await initData()
  }
})

onMounted(async () => {
  await loadCourseOptions()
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
      width="1200px"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content content-form">
            <div class="form-wrapper" style="width:100%">
              <!-- 课程 + 父章节选择（同一行） -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="courseId" label="所属课程:">
                    <el-select v-model="datas.model.courseId" placeholder="请选择" clearable filterable @change="onCourseChanged">
                      <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="parentId" label="父章节:">
                    <DropdownSelect
                      v-model="datas.model.parentId"
                      :data="datas.parentList"
                      :props-options="{ label: 'name' }"
                      :disabled-id="datas.model.id"
                      :disabled="!datas.model.courseId"
                      placeholder="请选择"
                      :clearable="true"
                    />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 名称 + 编码（同一行） -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="name" label="章节名称:">
                    <el-input v-model="datas.model.name" placeholder="必填，100字符内" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="code" label="章节编码:">
                    <el-input v-model="datas.model.code" placeholder="50字符内" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 排序 + 预计学习时长（同一行） -->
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
                  <el-form-item prop="estimatedMinutes" label="预计时长(分)">
                    <el-input-number
                      v-model="datas.model.estimatedMinutes"
                      :min="0"
                      :max="99999999"
                      :step="5"
                      :precision="0"
                      placeholder="0表示不限"
                    />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="difficultyLevel" label="难度级别">
                    <el-select v-model="datas.model.difficultyLevel" placeholder="请选择" clearable>
                      <el-option v-for="opt in difficultyOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 难度 + 目录/必修/启用（同一行） -->
              <el-row :gutter="20">
                <el-col :span="6">
                  <el-form-item>
                    <template #label>
                      <span class="label-help">
                        <span>目录章节:</span>
                        <el-tooltip
                          placement="top"
                          effect="dark"
                          content="纯结构性章节，不包含具体内容"
                        >
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-switch v-model="datas.model.isDirectory" />
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item label="必修:">
                    <el-switch v-model="datas.model.isRequired" />
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item label="启用:">
                    <el-switch v-model="datas.model.isActive" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 描述 -->
              <el-form-item prop="description" label="章节描述:">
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
