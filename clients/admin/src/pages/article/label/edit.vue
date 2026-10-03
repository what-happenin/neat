<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import FormBox from '../../../components/layout/FormBox.vue'

// 接收props传值
const props = defineProps({
  channelId: 0,
  id: 0,
})
// 获取全局属性
const { proxy } = getCurrentInstance()
// Ref对象
const editFormRef = ref(null)

// 定义页面属性
const datas = reactive({
  loading: false,
  model: {
    id: 0,
    title: null,
    sortId: 99,
    status: 0,
    addBy: null,
    addTime: null,
  },
  rules: {
    title: [
      { required: true, message: '请输入标签名称', trigger: 'blur' },
    ],
    sortId: [
      { required: true, message: '请输入排序数字', trigger: 'blur' },
      { pattern: /^\d+$/, message: '请输入正确的数字', trigger: 'blur' },
    ],
  },
})

// 初始化数据
async function initData() {
  // 修改时赋值
  if (props.id) {
    await proxy.$api.request({
      url: `/api/admin/article/articles/label/${props.channelId}/${props.id}`,
      loading: true,
      success(res) {
        datas.model = res.data
      },
    })
  }
}
// 提交表单
function submitForm() {
  // 调用组件验证表单
  editFormRef.value.form.validate((valid) => {
    if (valid) {
      // Id大于0则修改，否则添加
      if (datas.model.id > 0) {
        proxy.$api.request({
          method: 'put',
          url: `/api/admin/article/articles/label/${props.channelId}/${datas.model.id}`,
          data: datas.model,
          successMsg: '修改标签已成功',
          beforeSend() {
            datas.loading = true
          },
          success(res) {
            proxy.$common.linkUrl(`/article/label/list/${props.channelId}`) // 跳转加列表页
          },
          complete() {
            datas.loading = false
          },
        })
      }
      else {
        proxy.$api.request({
          method: 'post',
          url: `/api/admin/article/articles/label/${props.channelId}`,
          data: datas.model,
          successMsg: '新增标签已成功',
          beforeSend() {
            datas.loading = true
          },
          success(res) {
            editFormRef.value.form.resetFields() // 重置表单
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
    <location-bar :data="[{ title: '内容管理' }, { title: '编辑标签' }]" />
    <div class="content-box">
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content">
            <el-form-item label="是否启用">
              <el-switch v-model="datas.model.status" :active-value="0" :inactive-value="1" />
            </el-form-item>
            <el-form-item prop="title" label="标签名称">
              <el-input v-model="datas.model.title" placeholder="必填，128字符内" />
            </el-form-item>
            <el-form-item prop="sortId" label="排序数字">
              <el-input v-model="datas.model.sortId" placeholder="数字越小越排前" />
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" label="创建时间">
              {{ datas.model.addBy }} {{ datas.model.addTime }}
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
