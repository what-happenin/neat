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
        <dt-form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info">
          <el-tab-pane label="基本信息" name="info">
            <div class="tab-content">
              <div class="form-wrapper" style="width:100%">
                <el-form-item prop="parentId" label="所属父类">
                  <dt-dropdown-select v-model="datas.model.parentId" :data="datas.parentList" :props-options="{label:'name'}" :disabled-id="datas.model.id" placeholder="请选择"></dt-dropdown-select>
                </el-form-item>
                <el-row :gutter="20">
                  <el-col :span="12">
                    <el-form-item prop="name" label="分类名称">
                      <el-input v-model="datas.model.name" placeholder="必填，100字符内"></el-input>
                    </el-form-item>
                  </el-col>
                  <el-col :span="12">
                    <el-form-item prop="code" label="分类编码">
                      <el-input v-model="datas.model.code" placeholder="50个字符内"></el-input>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row :gutter="20">
                  <el-col :span="12">
                    <el-form-item prop="sortOrder" label="排序数字">
                      <el-input type="number" v-model="datas.model.sortOrder" placeholder="数字越小越排前"></el-input>
                    </el-form-item>
                  </el-col>
                  <el-col :span="12">
                    <el-form-item label="是否启用">
                      <el-switch v-model="datas.model.enable"></el-switch>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-form-item label="分类描述">
                  <el-input type="textarea" v-model="datas.model.description" placeholder="500个字符内" :rows="4"></el-input>
                </el-form-item>
                <el-form-item label="创建时间" v-if="datas.model.id>0">
                  <div class="create-info">
                    <span class="create-time">{{ datas.model.createdTime }}</span>
                  </div>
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

  // 定义页面属性
  const datas = reactive({
    loading: false,
    parentList: [], // 父类别列表
    model: {
      id: props.id,
      parentId: null,
      name: '',
      code: '',
      description: '',
      sortOrder: 100,
      enable: true,
    },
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
      url: `/admin/learning/category?includeNone=true`,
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
        url: `/admin/learning/category/${currentId.value}`,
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

  // 提交表单
  const submitForm = () => {
    // 调用组件验证表单
    editFormRef.value.form.validate((valid) => {
      if (valid) {
        // 如果是数组则取最后一个值
        if (Array.isArray(datas.model.parentId)) {
          datas.model.parentId = datas.model.parentId[datas.model.parentId.length - 1]
        }
        // 处理虚拟"无父级"节点（id=0 时转换为 null）
        if (datas.model.parentId === 0) {
          datas.model.parentId = null
        }
        // Id大于0则修改，否则添加
        if (currentId.value > 0 || (datas.model.id && datas.model.id > 0)) {
          const targetId = currentId.value || datas.model.id
          proxy.$api.request({
            method: 'put',
            url: `/admin/learning/category/${targetId}`,
            data: datas.model,
            successMsg: '修改分类已成功',
            beforeSend() {
              datas.loading = true
            },
            success(res) {
              if (props.asDialog) {
                emits('saved', res.data)
                closeDialog()
              } else {
                proxy.$common.linkUrl('/learning/category/list') // 跳转回列表页
              }
            },
            complete() {
              datas.loading = false
            }
          })
        } else {
          proxy.$api.request({
            method: 'post',
            url: `/admin/learning/category`,
            data: datas.model,
            successMsg: '新增分类已成功',
            beforeSend() {
              datas.loading = true
            },
            success(res) {
              if (props.asDialog) {
                emits('saved', res.data)
                closeDialog()
              } else {
                proxy.$common.linkUrl('/learning/category/list') // 跳转回列表页
              }
            },
            complete() {
              datas.loading = false
            }
          })
        }
      }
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
          enable: true,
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
