<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import DropdownSelect from '../../../components/control/DropdownSelect.vue'
import FormBox from '../../../components/layout/FormBox.vue'

// 接收props传值
const props = defineProps({
  id: { type: Number, default: 0 },
})
// 获取全局属性
const { proxy } = getCurrentInstance()
// Ref对象
const editFormRef = ref(null)

// 定义页面属性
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

// 初始化数据
async function initData() {
  const parentId = proxy.$route.query.parentId // 获取父ID
  // 修改时赋值
  if (props.id) {
    await proxy.$api.request({
      url: `/admin/area/${props.id}`,
      loading: true,
      success(res) {
        datas.model = res.data
      },
    })
  }
  else if (parentId) {
    datas.model.parentId = Number.parseInt(parentId)
  }

  // 加载全部地区
  await proxy.$api.request({
    url: '/admin/area',
    loading: true,
    success(res) {
      datas.listData = res.data
    },
  })
}
// 提交表单
function submitForm() {
  // 调用组件验证表单
  editFormRef.value.form.validate((valid) => {
    if (valid) {
      // 如果是数组则取最后一个值
      if (Array.isArray(datas.model.parentId)) {
        datas.model.parentId = datas.model.parentId[datas.model.parentId.length - 1]
      }
      // Id大于0则修改，否则添加
      if (datas.model.id > 0) {
        proxy.$api.request({
          method: 'put',
          url: `/admin/area/${datas.model.id}`,
          data: datas.model,
          successMsg: '修改地区已成功',
          beforeSend() {
            datas.loading = true
          },
          success(res) {
            // 跳转加列表页
            proxy.$common.linkUrl('/setting/area/list')
          },
          complete() {
            datas.loading = false
          },
        })
      }
      else {
        proxy.$api.request({
          method: 'post',
          url: '/admin/area',
          data: datas.model,
          successMsg: '新增地区已成功',
          beforeSend() {
            datas.loading = true
          },
          success(res) {
            // 重置表单
            editFormRef.value.form.resetFields()
            initData()
          },
          complete() {
            datas.loading = false
          },
        })
      }
    }
  })
}

// 运行初始化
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
