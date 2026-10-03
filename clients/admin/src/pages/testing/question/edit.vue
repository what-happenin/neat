<script setup>
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import Editor from '@/components/control/Editor.vue'
import TagInput from '@/components/control/TagInput.vue'
import FormBox from '@/components/layout/FormBox.vue'
import { useEnumStore } from '@/stores/enums'

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)
const enumStore = useEnumStore()
const questionTypeOptions = ref([])
const questionDifficultyOptions = ref([])

const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

// 默认模型工厂
function createDefaultModel(id = 0) {
  return {
    id,
    type: null,
    title: '',
    content: '',
    options: '',
    answer: '',
    explanation: '',
    difficulty: null,
    score: 0.00,
    questionBankId: null,
    categoryId: null,
    isVisible: true,
    isActive: true,
    sortOrder: 0,
    tags: '',
  }
}

const datas = reactive({
  loading: false,
  bankOptions: [],
  categoryTree: [],
  model: createDefaultModel(props.id),
  rules: {
    questionBankId: [{ required: true, message: '请选择所属题库', trigger: 'change' }],
    categoryId: [{ required: true, message: '请选择题目分类', trigger: 'change' }],
    type: [{ required: true, message: '请选择题目类型', trigger: 'change' }],
    content: [{ required: true, message: '请输入题目内容', trigger: 'blur' }, { max: 4000, message: '内容不可超过4000字符', trigger: 'blur' }],
    answer: [{ required: false, message: '请输入正确答案', trigger: 'blur' }, { max: 500, message: '答案不可超过500字符', trigger: 'blur' }],
    title: [{ max: 1000, message: '标题不可超过1000字符', trigger: 'blur' }],
    tags: [{ max: 500, message: '标签不可超过500字符', trigger: 'blur' }],
  },
})

const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑题目' : '新增题目'))

const currentId = computed(() => props.id || 0)

// 加载题库 options（轻量）
async function loadBankOptions() {
  await proxy.$api.request({
    url: `/api/admin/testing/question-banks/options?limit=200`,
    success(res) {
      const items = (res.data && res.data.items) ? res.data.items : (res.data || [])
      datas.bankOptions = items.map(x => ({ id: x.id, name: x.name }))
    },
  })
}

async function loadEnums() {
  questionTypeOptions.value = await enumStore.getEnum('QuestionType')
  questionDifficultyOptions.value = await enumStore.getEnum('QuestionDifficulty')
}

// 根据题库加载分类 options tree（轻量）
async function loadCategoryOptions() {
  if (!datas.model.questionBankId) { datas.categoryTree = []; return }
  await proxy.$api.request({
    url: `/api/admin/testing/question-categories/options?questionBankId=${datas.model.questionBankId}&includeNone=false&limit=500`,
    success(res) {
      const items = res.data?.items || res.data || []
      datas.categoryTree = items
    },
  })
}

async function onBankChanged() {
  datas.model.categoryId = null
  await loadCategoryOptions()
}

// 初始化：题库 options + 分类树 + 详情
async function initData() {
  await loadBankOptions()
  await loadEnums()

  // 编辑时加载详情
  if (currentId.value) {
    await proxy.$api.request({
      url: `/api/admin/testing/questions/${currentId.value}`,
      loading: true,
      success(res) {
        datas.model = res.data || datas.model
      },
    })
  }

  // 根据当前题库加载分类树
  await loadCategoryOptions()
}

// 提交
function submitForm() {
  editFormRef.value.form.validate((valid) => {
    if (!valid)
      return

    const payload = { ...datas.model }
    // categoryId 级联清洗（如使用树选择器的返回值可能是数组，这里仅防御）
    if (Array.isArray(payload.categoryId)) {
      payload.categoryId = payload.categoryId[payload.categoryId.length - 1]
    }
    if (payload.categoryId === 0)
      payload.categoryId = null

    const isEdit = Boolean(currentId.value || (payload.id && payload.id > 0))
    const targetId = currentId.value || payload.id || 0
    const method = isEdit ? 'put' : 'post'
    const url = isEdit ? `/api/admin/testing/questions/${targetId}` : `/api/admin/testing/questions`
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

watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    datas.model = createDefaultModel(nid || 0)
    await initData()
  }
})

onMounted(async () => {
  if (!props.asDialog) { await initData() }
})
</script>

<template>
  <div class="dialog-box">
    <el-dialog
      v-model="dialogVisible"
      class="dt-dialog--padded"
      :title="dialogTitle"
      top="5vh"
      width="1280px"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content content-form">
            <div class="form-wrapper" style="width:100%">
              <!-- 第一行：题库 + 题目分类（联动） -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="questionBankId" label="所属题库">
                    <el-select v-model="datas.model.questionBankId" placeholder="请选择题库" clearable filterable @change="onBankChanged">
                      <el-option v-for="b in datas.bankOptions" :key="b.id" :label="b.name" :value="b.id" />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="categoryId" label="题目分类">
                    <DropdownSelect
                      v-model="datas.model.categoryId"
                      :data="datas.categoryTree"
                      :props-options="{ label: 'name' }"
                      placeholder="请选择"
                      :disabled="!datas.model.questionBankId"
                      :clearable="true"
                    />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 类型与难度 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="type" label="题目类型">
                    <el-select v-model="datas.model.type" placeholder="请选择">
                      <el-option v-for="item in questionTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="difficulty" label="题目难度">
                    <el-select v-model="datas.model.difficulty" placeholder="请选择">
                      <el-option v-for="item in questionDifficultyOptions" :key="item.value" :label="item.label" :value="item.value" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 分类与分值 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="categoryId" label="题目分类">
                    <!-- 暂复用课程分类树；如后续有题库分类，替换为对应接口即可 -->
                    <DropdownSelect
                      v-model="datas.model.categoryId"
                      :data="datas.categoryTree"
                      :props-options="{ label: 'name' }"
                      placeholder="请选择"
                      :clearable="true"
                    />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="score">
                    <template #label>
                      <span class="label-help">
                        <span>题目分值</span>
                        <el-tooltip
                          placement="top"
                          effect="dark"
                          content="支持两位小数，范围 0.00 ~ 999.99；示例：0.5、2.75、10.00。"
                        >
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-input-number
                      v-model="datas.model.score"
                      :min="0"
                      :max="999.99"
                      :step="5"
                      :precision="2"
                      placeholder="可输入两位小数，如 0.50、2.75"
                    />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 内容与答案 -->
              <el-form-item class="editor-item" prop="content" label="题目内容">
                <Editor v-model="datas.model.content" placeholder="请输入题目内容（支持富文本，4000字符内）" />
              </el-form-item>
              <el-form-item prop="options">
                <template #label>
                  <span class="label-help">
                    <span>选项</span>
                    <el-tooltip
                      placement="top"
                      effect="dark"
                      content="单题多选项用“|”分隔，如：低钠|低氯|低钾|低镁|低碳酸氢根；请勿换行或混入空格/其他符号。"
                    >
                      <el-icon class="qtip"><QuestionFilled /></el-icon>
                    </el-tooltip>
                  </span>
                </template>
                <el-input
                  v-model="datas.model.options"
                  type="textarea"
                  :rows="3"
                  placeholder="示例：低钠|低氯|低钾|低镁|低碳酸氢根"
                />
              </el-form-item>
              <el-form-item prop="answer">
                <template #label>
                  <span class="label-help">
                    <span>正确答案</span>
                    <el-tooltip
                      placement="top"
                      effect="dark"
                      content="录入规范：1）判断题：可填“对/错”或“A/B”；2）单选/多选：单选填“A/B/C/D”，多选直接拼接选项如“ABC”（按从左到右顺序，不加其他符号）；3）填空题：多个答案用“|”分隔，例如“8|链地址”；4）问答/计算：直接录入答案文本。"
                    >
                      <el-icon class="qtip"><QuestionFilled /></el-icon>
                    </el-tooltip>
                  </span>
                </template>
                <el-input v-model="datas.model.answer" placeholder="如：A 或 对 或 BCD 或 具体答案文本" />
              </el-form-item>

              <!-- 其它属性 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="isActive" label="是否启用">
                    <el-switch v-model="datas.model.isActive" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="isVisible" label="是否显示">
                    <el-switch v-model="datas.model.isVisible" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="sortOrder" label="排序">
                    <el-input-number
                      v-model="datas.model.sortOrder"
                      :min="0"
                      :max="99999999"
                      :step="1"
                      :precision="0"
                      placeholder="越小越前"
                    />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="tags">
                    <template #label>
                      <span class="label-help">
                        <span>标签</span>
                        <el-tooltip
                          placement="top"
                          effect="dark"
                          content="输入标签后按 Enter 或逗号添加，支持多个标签；点击标签右侧 × 可删除。"
                        >
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <TagInput v-model="datas.model.tags" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-form-item prop="explanation" label="答案解析">
                <el-input v-model="datas.model.explanation" type="textarea" :rows="3" placeholder="可选，文本" />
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
/* label 与问号图标水平对齐 */
</style>
