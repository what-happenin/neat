<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import DropdownSelect from '../../../components/control/DropdownSelect.vue'
import FormBox from '../../../components/layout/FormBox.vue'

const props = defineProps({
  id: { type: Number, default: 0 },
})

const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

const datas = reactive({
  loading: false,
  listData: [],
  model: {
    id: 0,
    parentId: 0,
    name: '',
    sortOrder: 99,
  },
  rules: {
    name: [
      { required: true, message: '请输入地区名称', trigger: 'blur' },
    ],
    sortOrder: [
      { required: true, message: '请输入排序数字', trigger: 'blur' },
      { pattern: /^\+?(\d+)$/, message: '只能为正整数', trigger: 'blur' },
    ],
  },
})

// 加载待编辑记录与可选父级地区
async function initData() {
  const parentId = proxy.$route.query.parentId
  if (props.id) {
    await proxy.$api.request({
      url: `/api/admin/system/areas/${props.id}`,
      loading: true,
      success(res) {
        datas.model = res.data
      },
    })
  }
  else if (parentId) {
    datas.model.parentId = Number.parseInt(parentId)
  }

  await proxy.$api.request({
    url: '/api/admin/system/areas',
    loading: true,
    success(res) {
      datas.listData = res.data
    },
  })
}

// 级联选择器回传的是数组，提交前压平成单个父级 ID
function flattenParentId() {
  const { parentId } = datas.model
  if (Array.isArray(parentId)) {
    datas.model.parentId = parentId[parentId.length - 1]
  }
}

function submitForm() {
  editFormRef.value.form.validate((valid) => {
    if (!valid) {
      return
    }

    flattenParentId()
    const isUpdate = datas.model.id > 0
    proxy.$api.request({
      method: isUpdate ? 'put' : 'post',
      url: isUpdate ? `/api/admin/system/areas/${datas.model.id}` : '/api/admin/system/areas',
      data: datas.model,
      successMsg: isUpdate ? '修改地区已成功' : '新增地区已成功',
      beforeSend() {
        datas.loading = true
      },
      success() {
        // 修改后回列表；新增后留在当前页继续录入
        if (isUpdate) {
          proxy.$common.linkUrl('/setting/area/list')
        }
        else {
          editFormRef.value.form.resetFields()
          initData()
        }
      },
      complete() {
        datas.loading = false
      },
    })
  })
}

initData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统功能' }, { title: '编辑地区' }]" />
    <div class="content-box">
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content">
            <el-form-item prop="parentId" label="所属地区">
              <DropdownSelect
                v-model="datas.model.parentId"
                :disabled="datas.model.id"
                :data="datas.listData"
                placeholder="请选择"
              />
            </el-form-item>
            <el-form-item prop="name" label="地区名称">
              <el-input v-model="datas.model.name" placeholder="必填，100字符内" />
            </el-form-item>
            <el-form-item prop="sortOrder" label="排序数字">
              <el-input v-model="datas.model.sortOrder" placeholder="数字越小越排前" />
            </el-form-item>
          </div>
        </el-tab-pane>
      </FormBox>
    </div>

    <div class="footer-box">
      <div class="footer-btn">
        <el-button type="primary" :loading="datas.loading" @click="submitForm">
          确认保存
        </el-button>
        <el-button plain @click="$common.back()">
          返回上一页
        </el-button>
      </div>
    </div>
  </div>
</template>
