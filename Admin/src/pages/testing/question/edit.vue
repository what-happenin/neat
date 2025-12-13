<template>
  <div class="dialog-box">
    <el-dialog
      class="dt-dialog--padded"
      :title="dialogTitle"
      top="5vh"
      width="1280px"
      v-model="dialogVisible"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <dt-form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content course-form">
            <div class="form-wrapper" style="width:100%">

              <!-- 题目标题（可空）与所属课程（可空） -->
              <el-row :gutter="20">
                <!-- <el-col :span="14">
                  <el-form-item prop="title" label="题目标题">
                    <el-input v-model="datas.model.title" placeholder="1000字符内，可留空（使用内容代替）" />
                  </el-form-item>
                </el-col> -->
                <el-col :span="10">
                  <el-form-item prop="courseId" label="所属课程">
                    <el-select v-model="datas.model.courseId" placeholder="可不选（独立题目）" clearable filterable>
                      <el-option v-for="c in datas.courseOptions" :key="c.id" :value="c.id" :label="c.name" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 类型与难度 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="type" label="题目类型">
                    <el-select v-model="datas.model.type" placeholder="请选择">
                      <el-option label="判断题" :value="1" />
                      <el-option label="单选题" :value="2" />
                      <el-option label="多选题" :value="3" />
                      <el-option label="填空题" :value="4" />
                      <el-option label="计算题" :value="5" />
                      <el-option label="问答题" :value="6" />
                      <el-option label="B型题"  :value="7" />
                      <el-option label="实操题" :value="8" />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="difficulty" label="题目难度">
                    <el-select v-model="datas.model.difficulty" placeholder="请选择">
                      <el-option label="简单" :value="1" />
                      <el-option label="中等" :value="2" />
                      <el-option label="困难" :value="3" />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 分类与分值 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="categoryId" label="题目分类">
                    <!-- 暂复用课程分类树；如后续有题库分类，替换为对应接口即可 -->
                    <dt-dropdown-select
                      v-model="datas.model.categoryId"
                      :data="datas.categoryTree"
                      :props-options="{label:'name'}"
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
                        <el-tooltip placement="top" effect="dark"
                          content="支持两位小数，范围 0.00 ~ 999.99；示例：0.5、2.75、10.00。">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-input-number v-model="datas.model.score"
                      :min="0"
                      :max="999.99"
                      :step="5"
                      :precision="2"
                      placeholder="可输入两位小数，如 0.50、2.75" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 内容与答案 -->
              <el-form-item class="editor-item" prop="content" label="题目内容">
                <dt-editor v-model="datas.model.content" placeholder="请输入题目内容（支持富文本，4000字符内）" />
              </el-form-item>
              <el-form-item prop="options">
                <template #label>
                  <span class="label-help">
                    <span>选项</span>
                    <el-tooltip placement="top" effect="dark"
                      content="单题多选项用“|”分隔，如：低钠|低氯|低钾|低镁|低碳酸氢根；请勿换行或混入空格/其他符号。">
                      <el-icon class="qtip"><QuestionFilled /></el-icon>
                    </el-tooltip>
                  </span>
                </template>
                <el-input type="textarea" :rows="3" v-model="datas.model.options"
                  placeholder="示例：低钠|低氯|低钾|低镁|低碳酸氢根" />
              </el-form-item>
              <el-form-item prop="answer">
                <template #label>
                  <span class="label-help">
                    <span>正确答案</span>
                    <el-tooltip placement="top" effect="dark"
                        content="录入规范：1）判断题：可填“对/错”或“A/B”；2）单选/多选：单选填“A/B/C/D”，多选直接拼接选项如“ABC”（按从左到右顺序，不加其他符号）；3）填空题：多个答案用“|”分隔，例如“8|链地址”；4）问答/计算：直接录入答案文本。">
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
                    <el-input-number v-model="datas.model.sortOrder" :min="0" :max="99999999" :step="1" :precision="0" placeholder="越小越前" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="tags" label="题目标签">
                    <el-input v-model="datas.model.tags" placeholder="多个用英文逗号分隔" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-form-item prop="explanation" label="答案解析">
                <el-input type="textarea" :rows="3" v-model="datas.model.explanation" placeholder="可选，文本" />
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
import DtDropdownSelect from '@/components/control/DtDropdownSelect.vue'
import DtEditor from '@/components/control/DtEditor.vue'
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
const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑题目' : '新增题目'))

// 默认模型工厂
const createDefaultModel = (id = 0) => ({
  id,
  type: null,
  title: '',
  content: '',
  options: '',
  answer: '',
  explanation: '',
  difficulty: null,
  score: 0.00,
  categoryId: null,
  courseId: null,
  isVisible: true,
  isActive: true,
  sortOrder: 0,
  tags: '',
})

const datas = reactive({
  loading: false,
  categoryTree: [],
  courseOptions: [],
  model: createDefaultModel(props.id),
  rules: {
    type: [{ required: true, message: '请选择题目类型', trigger: 'change' }],
    categoryId: [{ required: true, message: '请选择题目分类', trigger: 'change' }],
    content: [ { required: true, message: '请输入题目内容', trigger: 'blur' }, { max: 4000, message: '内容不可超过4000字符', trigger: 'blur' } ],
    answer: [ { required: false, message: '请输入正确答案', trigger: 'blur' }, { max: 500, message: '答案不可超过500字符', trigger: 'blur' } ],
    title: [ { max: 1000, message: '标题不可超过1000字符', trigger: 'blur' } ],
    tags: [ { max: 500, message: '标签不可超过500字符', trigger: 'blur' } ],
  },
})

const currentId = computed(() => props.id || 0)

// 初始化：课程 options + 分类树 + 详情
const initData = async () => {
  // 课程 options（轻量）
  await proxy.$api.request({
    url: `/admin/learning/course/options?limit=200`,
    success(res) {
      const items = (res.data && res.data.items) ? res.data.items : (res.data || [])
      datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
    }
  })

  // 分类树（复用学习分类）
  await proxy.$api.request({
    url: `/admin/learning/category?includeNone=false`,
    success(res) { datas.categoryTree = res.data || [] }
  })

  // 编辑时加载详情
  if (currentId.value) {
    await proxy.$api.request({
      url: `/admin/testing/question/${currentId.value}`,
      loading: true,
      success(res) {
        datas.model = res.data || datas.model
      }
    })
  }
}

// 提交
const submitForm = () => {
  editFormRef.value.form.validate((valid) => {
    if (!valid) return

    const payload = { ...datas.model }
    // categoryId 级联清洗（如使用树选择器的返回值可能是数组，这里仅防御）
    if (Array.isArray(payload.categoryId)) {
      payload.categoryId = payload.categoryId[payload.categoryId.length - 1]
    }
    if (payload.categoryId === 0) payload.categoryId = null

    const isEdit = Boolean(currentId.value || (payload.id && payload.id > 0))
    const targetId = currentId.value || payload.id || 0
    const method = isEdit ? 'put' : 'post'
    const url = isEdit ? `/admin/testing/question/${targetId}` : `/admin/testing/question`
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

const closeDialog = () => { emits('update:modelValue', false) }
const handleClosed = () => { emits('closed') }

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

<style scoped>
/* label 与问号图标水平对齐 */

</style>

