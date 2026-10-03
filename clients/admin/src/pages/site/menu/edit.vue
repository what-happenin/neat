<script setup>
import { computed, getCurrentInstance, reactive, ref, watch } from 'vue'
import { SiteMenuApi } from '@/api/site/siteMenu.js'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import FormBox from '@/components/layout/FormBox.vue'
import UploadText from '@/components/upload/UploadText.vue'

// props & emits
const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: [Number, String], default: 0 },
  parentId: { type: [Number, String], default: null },
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
// 获取全局属性
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

// 弹框可见性
const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const currentId = computed(() => Number(props.id) || 0)
const dialogTitle = computed(() => (currentId.value > 0 ? '编辑菜单' : '新增菜单'))

// 默认模型
function createDefaultModel(id = 0, parentId = null) {
  return {
    id,
    parentId: parentId || 0, // 0表示无父级
    name: '',
    subTitle: '',
    iconUrl: '',
    linkUrl: '',
    remark: '',
    sortOrder: 99,
    isActive: true,
  }
}

const datas = reactive({
  loading: false,
  parentList: [],
  model: createDefaultModel(),
  rules: {
    name: [{ required: true, message: '请输入显示名称', trigger: 'blur' }],
    sortOrder: [{ required: true, message: '请输入排序数字', trigger: 'blur' }],
  },
})

// 加载上级菜单树 (使用 lightweight options)
async function loadParentList() {
  try {
    const res = await SiteMenuApi.getOptions({ isActive: true }) // 仅加载启用的作为父级候选项
    datas.parentList = res.data.items || []
  }
  catch (e) {
    console.error(e)
  }
}

// 初始化
async function initData() {
  await loadParentList()

  // 加载详情或重置
  if (currentId.value > 0) {
    datas.loading = true
    try {
      const res = await SiteMenuApi.get(currentId.value)
      datas.model = res.data
      // 修正 parentId null 为 0 以适配 DropdownSelect
      if (!datas.model.parentId)
        datas.model.parentId = 0
    }
    finally {
      datas.loading = false
    }
  }
  else {
    datas.model = createDefaultModel(0, props.parentId ? Number(props.parentId) : 0)
  }
}

// 监听打开
watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    await initData()
  }
})

function closeDialog() {
  dialogVisible.value = false
  emits('closed')
}

function handleClosed() {
  emits('closed')
}

function submitForm() {
  editFormRef.value.form.validate(async (valid) => {
    if (valid) {
      datas.loading = true
      try {
        // 处理 parentId
        const submitData = { ...datas.model }
        if (Array.isArray(submitData.parentId)) {
          submitData.parentId = submitData.parentId.length > 0 ? submitData.parentId[submitData.parentId.length - 1] : 0
        }
        if (submitData.parentId === 0)
          submitData.parentId = null

        if (submitData.id > 0) {
          await SiteMenuApi.update(submitData.id, submitData)
          proxy.$message.success('修改菜单已成功')
        }
        else {
          await SiteMenuApi.create(submitData)
          proxy.$message.success('新增菜单已成功')
        }

        dialogVisible.value = false
        emits('saved')
      }
      catch (e) {
        // error handled by request interceptor
      }
      finally {
        datas.loading = false
      }
    }
  })
}
</script>

<template>
  <div class="dialog-box">
    <!-- 弹框使用 -->
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      width="820px"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content content-form">
            <div class="form-wrapper" style="width:100%">
              <!-- 第一行：上级菜单和显示名称 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="parentId" label="上级菜单:">
                    <DropdownSelect
                      v-model="datas.model.parentId"
                      :data="datas.parentList"
                      :props-options="{ label: 'name' }"
                      :disabled-id="datas.model.id"
                      placeholder="无 (作为根菜单)"
                      :clearable="true"
                    />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="name" label="显示名称:">
                    <el-input v-model="datas.model.name" placeholder="必填，128字符内" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第二行：副标题和链接地址 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item label="副标题:">
                    <el-input v-model="datas.model.subTitle" placeholder="可空，128字符内" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item label="链接地址:">
                    <el-input v-model="datas.model.linkUrl" placeholder="可空，512字符内" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第三行：图标和排序 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item label="图标样式:">
                    <UploadText v-model="datas.model.iconUrl" placeholder="图标地址或CSS样式名" exts="jpg,jpeg,png,gif,webp" :size="1024" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="sortOrder" label="排序数字:">
                    <el-input-number
                      v-model="datas.model.sortOrder"
                      :min="0"
                      :max="99999999"
                      :step="1"
                      :precision="0"
                      style="width: 100%"
                      controls-position="right"
                    />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 第四行：启用状态 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item label="是否显示:">
                    <el-switch v-model="datas.model.isActive" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-form-item label="备注说明:">
                <el-input v-model="datas.model.remark" type="textarea" placeholder="500个字符内" :rows="3" />
              </el-form-item>

              <el-form-item v-if="datas.model.id > 0" label="创建信息:">
                <span class="grey">由 {{ datas.model.createdBy }} 于 {{ datas.model.createdTime }} 创建</span>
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
