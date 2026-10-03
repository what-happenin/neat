<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import MemberSelect from '../../../components/control/MemberSelect.vue'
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
  model: {
    id: 0,
    userId: 0,
    userName: null,
    currAmount: null,
    value: null,
    description: null,
    addTime: null,
  },
  rules: {
    userId: [
      { required: true, message: '请选择充值账户', trigger: 'blur' },
    ],
    value: [
      { required: true, message: '请输入操作金额', trigger: 'blur' },
      { pattern: /(^-?[1-9](\d+)?(\.\d{1,2})?$)|(^(0)$)|(^\d\.\d(\d)?$)/, message: '请输入正确金额，可保留两位小数', trigger: 'blur' },
    ],
    description: [
      { required: true, message: '请输入备注说明', trigger: 'blur' },
    ],
  },
})

// 初始化数据
async function initData() {
  // 赋值
  if (props.id) {
    await proxy.$api.request({
      url: `/api/admin/member/members/balance/${props.id}`,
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
      proxy.$api.request({
        method: 'post',
        url: '/api/admin/member/members/balance',
        data: datas.model,
        successMsg: '消费记录添加成功',
        beforeSend() {
          datas.loading = true
        },
        success(res) {
          proxy.$common.linkUrl('/member/balance/list')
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
    <location-bar :data="[{ title: '会员明细' }, { title: '消费日志' }]" />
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
            <el-form-item v-if="datas.model.id > 0" label="账户余额">
              {{ datas.model.currAmount }} 元
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" label="操作金额">
              {{ datas.model.value }} 元
            </el-form-item>
            <el-form-item v-else prop="value" label="操作金额">
              <el-input v-model="datas.model.value" placeholder="必填，负数扣减正数增加">
                <template #append>
                  元
                </template>
              </el-input>
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" label="备注说明">
              {{ datas.model.description }}
            </el-form-item>
            <el-form-item v-else prop="description" label="消息内容">
              <el-input v-model="datas.model.description" type="textarea" :rows="5" placeholder="必填，500字符内" />
            </el-form-item>
            <el-form-item v-if="datas.model.id > 0" label="操作时间">
              {{ datas.model.addTime }}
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
