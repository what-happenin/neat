<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import MemberSelect from '../../../components/control/MemberSelect.vue'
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
  paymentList: null, // 支付方式
  model: {
    id: 0,
    userId: 0,
    userName: null,
    paymentId: null,
    paymentTitle: null,
    tradeNo: null,
    amount: null,
    status: null,
    addTime: null,
  },
  rules: {
    userId: [
      { required: true, message: '请选择充值账户', trigger: 'blur' },
    ],
    amount: [
      { required: true, message: '请输入操作金额', trigger: 'blur' },
      { pattern: /(^[1-9](\d+)?(\.\d{1,2})?$)|(^(0)$)|(^\d\.\d(\d)?$)/, message: '请输入正确金额，可保留两位小数', trigger: 'blur' },
    ],
    paymentId: [
      { required: true, message: '请选择支付方式', trigger: 'change' },
    ],
  },
})

// 初始化数据
async function initData() {
  // 修改时赋值
  if (props.id) {
    await proxy.$api.request({
      url: `/api/admin/member/members/recharge/${props.id}`,
      loading: true,
      success(res) {
        datas.model = res.data
      },
    })
  }
  else {
    // 加载支付方式列表
    await proxy.$api.request({
      url: '/api/admin/payment/site-bindings/view/0',
      success(res) {
        datas.paymentList = res.data
      },
    })
  }
}
// 提交表单
function submitForm() {
  // 调用组件验证表单
  editFormRef.value.form.validate((valid) => {
    if (valid) {
      proxy.$api.request({
        method: 'post',
        url: `/api/admin/member/members/recharge`,
        data: datas.model,
        successMsg: '新增充值记录已成功',
        beforeSend() {
          datas.loading = true
        },
        success(res) {
          proxy.$common.linkUrl('/member/recharge/list') // 跳转加列表页
        },
        complete() {
          datas.loading = false
        },
      })
    }
  })
}

// 运行初始化
initData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '会员明细' }, { title: '充值记录' }]" />
    <div class="content-box">
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content">
            <el-form-item v-if="datas.model.id > 0" label="会员账户">
              {{ datas.model.userName }}
            </el-form-item>
            <el-form-item v-else prop="userId" label="会员账户">
              <MemberSelect v-model="datas.model.userId" />
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" label="支付方式">
              {{ datas.model.paymentTitle }}
            </el-form-item>
            <el-form-item v-else prop="paymentId" label="支付方式">
              <el-select v-model="datas.model.paymentId" placeholder="请选择...">
                <el-option
                  v-for="item in datas.paymentList"
                  :key="item.id"
                  :label="item.title"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" label="充值金额">
              {{ datas.model.amount }}
            </el-form-item>
            <el-form-item v-else prop="amount" label="充值金额">
              <el-input v-model="datas.model.amount" placeholder="必填，要充值的金额">
                <template #append>
                  元
                </template>
              </el-input>
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" label="充值单号">
              {{ datas.model.tradeNo }}
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" label="充值时间">
              {{ datas.model.addTime }}
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" label="订单状态">
              <el-tag v-if="datas.model.status == 1" size="small" type="warning" effect="dark">
                已完成
              </el-tag>
              <el-tag v-else-if="datas.model.status == 2" size="small" type="success" effect="dark">
                已取消
              </el-tag>
              <el-tag v-else size="small" type="info" effect="dark">
                待完成
              </el-tag>
            </el-form-item>
          </div>
        </el-tab-pane>
      </FormBox>
    </div>

    <div class="footer-box">
      <div class="footer-btn">
        <el-button v-if="!datas.model.id" type="primary" :loading="datas.loading" @click="submitForm">
          确认保存
        </el-button>
        <el-button plain @click="$common.back()">
          返回上一页
        </el-button>
      </div>
    </div>
  </div>
</template>
