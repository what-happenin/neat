<script setup lang="ts">
import { ElMessage } from 'element-plus'
import { reactive } from 'vue'
import PageForm from '@/components/layout/PageForm.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

// --- 布局（PageForm 表单骨架演示） ---
interface DemoProjectForm {
  name: string
  owner: string
  status: string
}

const projectForm = reactive<DemoProjectForm>({
  name: 'Neat Admin',
  owner: '思睿智训',
  status: '1',
})

const { formLabelWidth } = useFormLabelWidth()

function handleSubmitForm() {
  ElMessage.success('演示提交成功')
}

function handleResetForm() {
  projectForm.name = 'Neat Admin'
  projectForm.owner = '思睿智训'
  projectForm.status = '1'
}
</script>

<template>
  <div class="component-group">
    <el-card shadow="never">
      <el-card shadow="hover" header="PageContainer / PageForm (页面容器 + 表单卡片)">
        <PageForm title="新增项目（表单骨架）">
          <el-form :model="projectForm" :label-width="formLabelWidth">
            <el-form-item label="项目名称">
              <el-input v-model="projectForm.name" placeholder="请输入项目名称" />
            </el-form-item>
            <el-form-item label="负责人">
              <el-input v-model="projectForm.owner" placeholder="请输入负责人" />
            </el-form-item>
            <el-form-item label="状态">
              <el-radio-group v-model="projectForm.status">
                <el-radio value="1">
                  启用
                </el-radio>
                <el-radio value="0">
                  停用
                </el-radio>
              </el-radio-group>
            </el-form-item>
          </el-form>
          <template #footer>
            <el-button @click="handleResetForm">
              取消
            </el-button>
            <el-button type="primary" @click="handleSubmitForm">
              保存
            </el-button>
          </template>
        </PageForm>
      </el-card>
    </el-card>
  </div>
</template>

<style lang="scss" scoped>
.component-group {
  padding: 10px;
}
</style>
