<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import FormBox from '../../../components/layout/FormBox.vue'

// 接收props传值
const props = defineProps({
  id: 0,
})
// 获取全局属性
const { proxy } = getCurrentInstance()
// Ref对象
const editFormRef = ref(null)

// 定义页面属性
const datas = reactive({
  loading: false,
  siteList: [], // 站点列表
  model: {
    id: 0,
    siteId: null,
    callIndex: null,
    title: null,
    sortId: 99,
    addBy: null,
    addTime: null,
  },
  rules: {
    siteId: [
      { required: true, message: '请选择所属站点', trigger: 'change' },
    ],
    callIndex: [
      { required: true, message: '请输入调用标识', trigger: 'blur' },
      { min: 2, max: 128, message: '长度在 2 到 128 个字符', trigger: 'blur' },
      { pattern: /^[a-z_-]+$/i, message: '只能字母和下划线', trigger: 'blur' },
    ],
    title: [
      { required: true, message: '请输入广告位名称', trigger: 'blur' },
    ],
    sortId: [
      { required: true, message: '请输入排序数字', trigger: 'blur' },
    ],
  },
})

// 初始化数据
async function initData() {
  // 修改时赋值
  if (props.id) {
    await proxy.$api.request({
      url: `/api/admin/application/adverts/${props.id}`,
      loading: true,
      success(res) {
        datas.model = res.data
      },
    })
  }
  // 加载站点列表
  await proxy.$api.request({
    url: '/api/admin/system/sites/view/0',
    success(res) {
      datas.siteList = res.data
    },
  })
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
          url: `/api/admin/application/adverts/${datas.model.id}`,
          data: datas.model,
          successMsg: '修改广告位已成功',
          beforeSend() {
            datas.loading = true
          },
          success(res) {
            proxy.$common.linkUrl('/apply/advert/list') // 跳转加列表页
          },
          complete() {
            datas.loading = false
          },
        })
      }
      else {
        proxy.$api.request({
          method: 'post',
          url: '/api/admin/application/adverts',
          data: datas.model,
          successMsg: '新增广告位已成功',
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
    <location-bar :data="[{ title: '应用管理' }, { title: '编辑广告位' }]" />
    <div class="content-box">
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content">
            <el-form-item prop="siteId" label="所属站点">
              <el-select v-model="datas.model.siteId" placeholder="请选择...">
                <el-option
                  v-for="item in datas.siteList"
                  :key="item.id"
                  :label="item.title"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item prop="callIndex" label="调用标识">
              <el-input v-model="datas.model.callIndex" placeholder="只允许英文字母数字" />
            </el-form-item>
            <el-form-item prop="title" label="广告位名称">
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
