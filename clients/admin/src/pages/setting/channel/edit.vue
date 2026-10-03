<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import FormBox from '../../../components/layout/FormBox.vue'

// 接收props传值
const props = defineProps({
  id: { type: Number, default: 0 },
})
// 通知父组件响应
const emit = defineEmits(['loadMenu'])
// 获取全局属性
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)
const fieldTableRef = ref(null)
const fieldFormRef = ref(null)

// 定义表单属性
const datas = reactive({
  loading: false,
  fieldDialogIndex: -1, // 正在编辑的索引号
  fieldShowDialog: false, // 编辑对话框
  siteList: [], // 站点列表
  multipleSelection: [],
  model: {
    id: 0,
    siteId: null,
    name: '',
    title: '',
    isComment: false,
    isAlbum: false,
    isAttach: false,
    isContribute: false,
    sortOrder: 99,
    status: 0,
    fields: [],
  },
  field: {
    id: 0,
    channelId: 0,
    name: null,
    title: null,
    controlType: null,
    itemOption: null,
    defaultValue: null,
    isPassword: false,
    isRequired: false,
    editorType: 0,
    validTipMsg: null,
    validErrorMsg: null,
    validPattern: null,
    sortOrder: 99,
  },
  rules: {
    siteId: [
      { required: true, message: '请选择所属站点', trigger: 'change' },
    ],
    name: [
      { required: true, message: '请输入频道名称', trigger: 'blur' },
      { min: 2, max: 128, message: '长度在 2 到 128 个字符', trigger: 'blur' },
      { pattern: /^[a-z_]+$/i, message: '只能字母和下划线', trigger: 'blur' },
    ],
    title: [
      { required: true, message: '请输入频道标题', trigger: 'blur' },
      { min: 2, max: 128, message: '长度在 2 到 128 个字符', trigger: 'blur' },
    ],
    sortOrder: [
      { required: true, message: '请输入排序数字', trigger: 'blur' },
    ],
    fields: {
      name: [
        { required: true, message: '请填写字段名称', trigger: 'blur' },
        { min: 2, max: 128, message: '长度在 2 到 128 个字符', trigger: 'blur' },
        { pattern: /^\w+$/, message: '只能字母数字和下划线', trigger: 'blur' },
      ],
      title: [
        { required: true, message: '请输入字段标题', trigger: 'blur' },
        { min: 2, max: 128, message: '长度在 2 到 128 个字符', trigger: 'blur' },
      ],
      controlType: [
        { required: true, message: '请选择控件类型', trigger: 'change' },
      ],
      itemOption: [
        { required: true, message: '请填写选择列表', trigger: 'change' },
      ],
      sortOrder: [
        { required: true, message: '请输入排序数字', trigger: 'blur' },
      ],
    },
  },
})

// 加载数据
async function loadData() {
  await proxy.$api.request({
    url: '/api/admin/system/sites/view/0',
    loading: true,
    success(res) {
      datas.siteList = res.data
    },
  })
  // 初始化数据
  await initData()
}
// 初始化数据
async function initData() {
  // 赋值表单
  if (props.id) {
    await proxy.$api.request({
      url: `/api/admin/system/site-channels/${props.id}`,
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
          url: `/api/admin/system/site-channels/${datas.model.id}`,
          data: datas.model,
          successMsg: '修改频道已成功',
          beforeSend() {
            datas.loading = true
          },
          success(res) {
            emit('loadMenu') // 通知父组件重新加载菜单
            proxy.$common.linkUrl('/setting/channel/list') // 跳转列表页
          },
          complete() {
            datas.loading = false
          },
        })
      }
      else {
        proxy.$api.request({
          method: 'post',
          url: '/api/admin/system/site-channels',
          data: datas.model,
          successMsg: '新增频道已成功',
          beforeSend() {
            datas.loading = true
          },
          success(res) {
            editFormRef.value.form.resetFields() // 重置表单
            datas.model.fields = []
            emit('loadMenu') // 通知父组件重新加载菜单
          },
          complete() {
            datas.loading = false
          },
        })
      }
    }
  })
}
// 删除一行
function deleteRow(index) {
  datas.model.fields.splice(index, 1)
}
// 删除多行
function removeRow() {
  const list = datas.multipleSelection // 拿到选中的数据
  // 检查是否有选中
  if (!list.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return false
  }
  if (list) {
    list.forEach((item, index) => {
      // 遍历源数据
      datas.model.fields.forEach((v, i) => {
        // 如果选中数据和源数据的某一条唯一标识符相等，删除对应的源数据
        if (item == v) {
          datas.model.fields.splice(i, 1)
        }
      })
    })
  }
  // 清除选中状态
  fieldTableRef.value.clearSelection()
}
// 新增编辑扩展字段
function editRow(i, item) {
  datas.fieldShowDialog = true
  // nextTick(() => {
  // 如果有值则修改
  if (typeof i === 'number' && !isNaN(i)) {
    // 赋值给model
    Object.keys(datas.field).forEach((key) => { datas.field[key] = item[key] })
    datas.fieldDialogIndex = i
  }
  // })
}
// 提交扩展字段
function submitField() {
  // 表单验证
  fieldFormRef.value.form.validate((valid) => {
    if (valid) {
      if (datas.fieldDialogIndex >= 0) {
        // 赋值给扩展字段
        Object.keys(datas.field).forEach((key) => {
          datas.model.fields[datas.fieldDialogIndex][key] = datas.field[key]
        })
      }
      else {
        // 检查字段是否重复
        const findObj = datas.model.fields.find(item => item.name == datas.field.name)
        if (findObj) {
          proxy.$message({ type: 'warning', message: '字段名称已重复，请修改重试' })
          return false
        }
        // 注意要重新创建一个对象复制，直接赋值的话拿到的是空值
        const obj = JSON.parse(JSON.stringify(datas.field))
        datas.model.fields.push(obj)
      }
      datas.fieldShowDialog = false
    }
  })
}
// 关闭弹窗及重置字段
function resetDialog() {
  datas.fieldDialogIndex = -1
  fieldFormRef.value.form.resetFields()
}
// 扩展字段选中事件
function handleSelectionChange(val) {
  datas.multipleSelection = val
}

// 运行初始化
loadData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统管理' }, { title: '编辑频道' }]" />
    <div class="content-box">
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="基本信息" name="info">
          <div class="tab-content">
            <el-form-item prop="siteId" label="所属站点">
              <el-select v-model="datas.model.siteId" :disabled="datas.model.id > 0" placeholder="请选择...">
                <el-option
                  v-for="item in datas.siteList"
                  :key="item.id"
                  :label="item.title"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item prop="name" label="频道标识">
              <el-input v-model="datas.model.name" :disabled="datas.model.id > 0" placeholder="只允许英文字母数字" />
            </el-form-item>
            <el-form-item prop="title" label="频道标题">
              <el-input v-model="datas.model.title" placeholder="任意字符，255个字符内" />
            </el-form-item>
            <el-form-item prop="sortOrder" label="排序数字">
              <el-input v-model="datas.model.sortOrder" placeholder="数字越小越排前" />
            </el-form-item>
            <el-form-item label="是否启用">
              <el-switch v-model="datas.model.status" :active-value="0" :inactive-value="1" />
            </el-form-item>
            <el-form-item label="允许评论">
              <el-switch v-model="datas.model.isComment" :active-value="true" :inactive-value="false" />
            </el-form-item>
            <el-form-item label="开启相册">
              <el-switch v-model="datas.model.isAlbum" :active-value="true" :inactive-value="false" />
            </el-form-item>
            <el-form-item label="开启附件">
              <el-switch v-model="datas.model.isAttach" :active-value="true" :inactive-value="false" />
            </el-form-item>
            <el-form-item label="允许投稿">
              <el-switch v-model="datas.model.isContribute" :active-value="true" :inactive-value="false" />
            </el-form-item>
          </div>
        </el-tab-pane>
        <el-tab-pane label="扩展字段" name="filed">
          <div class="tab-content">
            <el-row>
              <el-col :span="24">
                <el-button type="primary" icon="Plus" @click="editRow">
                  添加
                </el-button>
                <el-button type="danger" icon="Delete" @click="removeRow">
                  删除
                </el-button>
              </el-col>
            </el-row>
            <el-card class="table-card mat-20">
              <el-table ref="fieldTableRef" :data="datas.model.fields" class="table-form" @selection-change="handleSelectionChange">
                <el-table-column type="selection" width="55" />
                <el-table-column min-width="120" prop="name" label="字段名" />
                <el-table-column min-width="150" prop="title" label="标题" />
                <el-table-column min-width="100" label="控件类型">
                  <template #default="scope">
                    <el-tag v-if="scope.row.controlType == 'input'" size="small" type="success">
                      单行文本
                    </el-tag>
                    <el-tag v-if="scope.row.controlType == 'textarea'" size="small" type="info">
                      多行文本
                    </el-tag>
                    <el-tag v-if="scope.row.controlType == 'editor'" size="small" type="success">
                      编辑器
                    </el-tag>
                    <el-tag v-if="scope.row.controlType == 'images'" size="small" type="danger">
                      图片上传
                    </el-tag>
                    <el-tag v-if="scope.row.controlType == 'video'" size="small" type="success">
                      视频上传
                    </el-tag>
                    <el-tag v-if="scope.row.controlType == 'datetime'" size="small" type="info">
                      时间日期
                    </el-tag>
                    <el-tag v-if="scope.row.controlType == 'radio'" size="small" type="warning">
                      单选框
                    </el-tag>
                    <el-tag v-if="scope.row.controlType == 'checkbox'" size="small" type="danger">
                      复选框
                    </el-tag>
                  </template>
                </el-table-column>
                <el-table-column width="80" label="必填" align="center">
                  <template #default="scope">
                    <el-icon v-if="scope.row.isRequired">
                      <Check />
                    </el-icon>
                    <el-icon v-else>
                      <Minus />
                    </el-icon>
                  </template>
                </el-table-column>
                <el-table-column fixed="right" width="80" label="操作" align="center">
                  <template #default="scope">
                    <el-link :underline="false" icon="Edit" @click="editRow(scope.$index, scope.row)" />
                    <el-link :underline="false" icon="Delete" @click="deleteRow(scope.$index)" />
                  </template>
                </el-table-column>
              </el-table>
            </el-card>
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

    <el-dialog
      v-model="datas.fieldShowDialog"
      title="扩展字段"
      destroy-on-close
      append-to-body
      fullscreen
      @close="resetDialog"
    >
      <div class="dialog-box">
        <FormBox ref="fieldFormRef" v-model="datas.field" :rules="datas.rules" active-name="info">
          <el-tab-pane label="字段信息" name="info">
            <div class="tab-content">
              <el-form-item label="字段列名" prop="name" :rules="datas.rules.fields.name">
                <el-input v-model="datas.field.name" placeholder="只允许英文下划线" />
              </el-form-item>
              <el-form-item label="字段标题" prop="title" :rules="datas.rules.fields.title">
                <el-input v-model="datas.field.title" placeholder="任意字符，128个字符内" />
              </el-form-item>
              <el-form-item label="控件类型" prop="controlType" :rules="datas.rules.fields.controlType">
                <el-select v-model="datas.field.controlType" placeholder="请选择类型...">
                  <el-option label="单行文本" value="input" />
                  <el-option label="多行文本" value="textarea" />
                  <el-option label="编辑器" value="editor" />
                  <el-option label="图片上传" value="images" />
                  <el-option label="视频上传" value="video" />
                  <el-option label="时间日期" value="datetime" />
                  <el-option label="单选框" value="radio" />
                  <el-option label="复选框" value="checkbox" />
                </el-select>
              </el-form-item>
              <el-form-item v-if="datas.field.controlType == 'editor'" label="编辑器类型">
                <el-radio-group v-model="datas.field.editorType">
                  <el-radio-button :label="0">
                    标准型
                  </el-radio-button>
                  <el-radio-button :label="1">
                    简洁型
                  </el-radio-button>
                </el-radio-group>
              </el-form-item>
              <el-form-item label="是否必填">
                <el-switch v-model="datas.field.isRequired" :active-value="true" :inactive-value="false" />
              </el-form-item>
              <el-form-item v-if="datas.field.controlType == 'input'" label="是否密码框">
                <el-switch v-model="datas.field.isPassword" :active-value="true" :inactive-value="false" />
              </el-form-item>
              <el-form-item v-if="datas.field.controlType == 'radio' || datas.field.controlType == 'checkbox'" label="选项列表" prop="itemOption" :rules="datas.rules.fields.itemOption">
                <el-input v-model="datas.field.itemOption" type="textarea" placeholder="选项名称|值，以回车换行为一行。" />
              </el-form-item>
              <el-form-item label="默认值">
                <el-input v-model="datas.field.defaultValue" :placeholder="datas.field.controlType == 'checkbox' ? '初始化默认值,多个默认值用逗号分开，例如：1,2,5' : '初始化默认值'" />
              </el-form-item>
              <el-form-item label="排序数字" prop="sortOrder" :rules="datas.rules.fields.sortOrder">
                <el-input v-model="datas.field.sortOrder" placeholder="数字越小越排前" />
              </el-form-item>
              <el-form-item label="验证提示">
                <el-input v-model="datas.field.validTipMsg" placeholder="表单验证提示信息" />
              </el-form-item>
              <el-form-item label="错误提示">
                <el-input v-model="datas.field.validErrorMsg" placeholder="表单验证错误信息" />
              </el-form-item>
              <el-form-item label="正则表达式">
                <el-input v-model="datas.field.validPattern" placeholder="表单验证正则表达式" />
              </el-form-item>
            </div>
          </el-tab-pane>
        </FormBox>
      </div>

      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" icon="Edit" @click="submitField">
            确 定
          </el-button>
          <el-button type="warning" @click="datas.fieldShowDialog = false">
            取 消
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>
