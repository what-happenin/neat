<template>
  <div class="dialog-box">
    <!-- 弹框使用（仅对话框形态） -->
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
                <el-form-item prop="parentId" label="所属父类:">
                  <dropdown-select v-model="datas.model.parentId" :data="datas.parentList" :props-options="{label:'name'}" :disabled-id="datas.model.id" placeholder="请选择"></dropdown-select>
                </el-form-item>
                <el-row :gutter="20">
                  <el-col :span="12">
                    <el-form-item prop="name" label="分类名称:">
                      <el-input v-model="datas.model.name" placeholder="必填，100字符内"></el-input>
                    </el-form-item>
                  </el-col>
                  <el-col :span="12">
                    <el-form-item prop="code" label="分类编码:">
                      <el-input v-model="datas.model.code" placeholder="50个字符内"></el-input>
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

  // 获取全局属性
  const { proxy } = getCurrentInstance()
  const editFormRef = ref(null)

  // props & emits
  const props = defineProps({
    // 用作弹框时传入控制开关的 v-model
    modelValue: { type: Boolean, default: false },
    // 是否作为弹框渲染；false 时保持原页面布局
    asDialog: { type: Boolean, default: true },
    // 编辑 id（>0 表示编辑，0/空 表示新增）
    id: { type: Number, default: 0 },
    // 新增时的父类 id（可选）
    parentId: { type: [Number, String], default: null }
  })
  const emits = defineEmits(['update:modelValue', 'saved', 'closed'])

  // 弹框可见性（仅 dialog 模式使用）
  const dialogVisible = computed({
    get: () => props.modelValue,
    set: (val) => emits('update:modelValue', val),
  })

  const dialogTitle = computed(() => (datas.model.id > 0 ? '编辑' : '新增'))

  // 统一默认模型工厂，避免重复定义
  const createDefaultModel = (id = 0, parentId = null) => ({
    id,
    parentId,
    name: '',
    code: '',
    description: '',
    sortOrder: 100,
    isActive: true,
  })

  // 定义页面属性
  const datas = reactive({
    loading: false,
    parentList: [], // 父类别列表
    model: createDefaultModel(props.id, props.parentId != null ? Number(props.parentId) : null),
    rules: {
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

  // 计算当前实际 id（优先用 props.id，否则读路由）
  const currentId = computed(() => props.id || 0)

  // 加载父类列表（包含虚拟的"无父级"节点）
  const loadParentList = async () => {
    await proxy.$api.request({
      url: `/api/learning/course-categories?includeNone=false`,
      success(res) {
        datas.parentList = res.data
      }
    })
  }

  // 初始化数据
  const initData = async () => {
    const parentIdFromProps = props.parentId
    const parentIdFromRoute = proxy?.$route?.query?.parentId

    // 修改时赋值
    if (currentId.value) {
      await proxy.$api.request({
        url: `/api/learning/course-categories/${currentId.value}`,
        loading: true,
        success(res) {
          datas.model = res.data
        }
      })
    } else {
      if (parentIdFromProps != null) {
        datas.model.parentId = Number(parentIdFromProps)
      } else if (parentIdFromRoute != null) {
        datas.model.parentId = parseInt(parentIdFromRoute)
      }
    }

    // 加载父类列表（包含虚拟的"无父级"节点）
    await loadParentList()
  }

  // 提交表单（统一计算一次接口配置，避免重复分支）
  const submitForm = () => {
    editFormRef.value.form.validate((valid) => {
      if (!valid) return

      const payload = { ...datas.model }
      // 归一化 parentId：级联取最后一个；0 视为 null
      if (Array.isArray(payload.parentId)) {
        payload.parentId = payload.parentId[payload.parentId.length - 1]
      }
      if (payload.parentId === 0) payload.parentId = null

      const isEdit = Boolean(currentId.value || (payload.id && payload.id > 0))
      const targetId = currentId.value || payload.id || 0
      const method = isEdit ? 'put' : 'post'
      const url = isEdit ? `/api/learning/course-categories/${targetId}` : `/api/learning/course-categories`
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
            proxy.$common.linkUrl('/learning/category/list')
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

  // 监听 props.id/parentId 变化（打开弹窗时可能变更）
  watch(() => [props.id, props.parentId, props.modelValue], async ([nid, npid, vis]) => {
    if (props.asDialog) {
      if (vis) {
        // 打开弹框时根据最新 id/parentId 初始化
        datas.model = {
          id: nid || 0,
          parentId: npid != null ? Number(npid) : null,
          name: '',
          code: '',
          description: '',
          sortOrder: 100,
          isActive: true,
        }
        await initData()
      }
    }
  })

  // 页面直达时初始化
  onMounted(async () => {
    if (!props.asDialog) {
      await initData()
    }
  })
</script>

<style scoped>

</style>
