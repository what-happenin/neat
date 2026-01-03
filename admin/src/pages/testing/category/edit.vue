<template>
  <div class="dialog-box">
    <el-dialog
      :title="dialogTitle"
      width="820px"
      v-model="dialogVisible"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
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
                    <dropdown-select v-model="datas.model.parentId" :data="datas.parentList" :props-options="{label:'name'}" :disabled-id="datas.model.id" :disabled="!datas.model.questionBankId" :clearable="true" placeholder="请选择"></dropdown-select>
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第二行：分类名称 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="name" label="分类名称:">
                    <el-input v-model="datas.model.name" placeholder="必填，100字符内"></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="code" label="分类编码:">
                    <el-input v-model="datas.model.code" placeholder="保存后自动生成" :disabled="true"></el-input>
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
                    <el-switch v-model="datas.model.isActive"></el-switch>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-form-item label="分类描述:">
                <el-input type="textarea" v-model="datas.model.description" placeholder="500个字符内" :rows="4"></el-input>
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
  import DropdownSelect from '@/components/control/DropdownSelect.vue'

  const { proxy } = getCurrentInstance()
  const editFormRef = ref(null)

  const props = defineProps({
    modelValue: { type: Boolean, default: false },
    asDialog: { type: Boolean, default: true },
    id: { type: Number, default: 0 },
    parentId: { type: [Number, String], default: null }
  })
  const emits = defineEmits(['update:modelValue', 'saved', 'closed'])

  const dialogVisible = computed({
    get: () => props.modelValue,
    set: (val) => emits('update:modelValue', val),
  })

  const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑' : '新增'))

  const createDefaultModel = (id = 0, parentId = null) => ({
    id,
    questionBankId: null,
    parentId,
    name: '',
    code: '',
    description: '',
    sortOrder: 100,
    isActive: true,
  })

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
          { pattern: /^[+]{0,1}(\d+)$/, message: '只能为正整数', trigger: 'blur' },
      ],
    },
  })

  const currentId = computed(() => props.id || 0)

  const loadBankOptions = async () => {
    await proxy.$api.request({
      url: `/api/testing/question-banks/options?limit=500`,
      success(res) {
        const items = res.data?.items || res.data || []
        datas.bankOptions = items.map(x => ({ id: x.id, name: x.name }))
      }
    })
  }

  const loadParentList = async () => {
    if (!datas.model.questionBankId) {
      datas.parentList = []
      return
    }
    await proxy.$api.request({
      url: `/api/testing/question-categories/options?questionBankId=${datas.model.questionBankId}&includeNone=false`,
      success(res) {
        datas.parentList = res.data.items || []
      }
    })
  }

  const onBankChanged = async () => {
    datas.model.parentId = null
    await loadParentList()
  }

  const initData = async () => {
    // 编辑加载详情
    if (currentId.value) {
      await proxy.$api.request({
        url: `/api/testing/question-categories/${currentId.value}`,
        loading: true,
        success(res) {
          datas.model = res.data
        }
      })
    } else {
      // 新增时带入父级
      if (props.parentId != null) {
        datas.model.parentId = Number(props.parentId)
      } else {
        const qParentId = proxy?.$route?.query?.parentId
        if (qParentId != null) datas.model.parentId = parseInt(qParentId)
      }
    }

    await loadBankOptions()
    // 仅当选择了题库时才加载父类列表
    if (datas.model.questionBankId) {
      await loadParentList()
    }
  }

  const submitForm = () => {
    editFormRef.value.form.validate((valid) => {
      if (!valid) return

      const payload = { ...datas.model }
      if (Array.isArray(payload.parentId)) {
        payload.parentId = payload.parentId[payload.parentId.length - 1]
      }
      if (payload.parentId === 0) payload.parentId = null

      const isEdit = Boolean(currentId.value || (payload.id && payload.id > 0))
      const targetId = currentId.value || payload.id || 0
      const method = isEdit ? 'put' : 'post'
      const url = isEdit ? `/api/testing/question-categories/${targetId}` : `/api/testing/question-categories`
      const successMsg = isEdit ? '修改成功' : '新增成功'

      proxy.$api.request({
        method,
        url,
        data: payload,
        successMsg,
        beforeSend() { datas.loading = true },
        success(res) {
          if (props.asDialog) {
            emits('saved', res.data)
            closeDialog()
          } else {
            proxy.$common.linkUrl('/testing/category/list')
          }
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

<style scoped>
</style>

