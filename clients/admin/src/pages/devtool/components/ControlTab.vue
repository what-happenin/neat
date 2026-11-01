<script setup lang="ts">
import type { DateRangeValue } from '@/components/control/DateRangePicker.vue'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import { reactive, ref } from 'vue'
import LangSwitch from '@/components/common/LangSwitch.vue'
// Control
import AreaCascader from '@/components/control/AreaCascader.vue'
import DateRangePicker from '@/components/control/DateRangePicker.vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import Editor from '@/components/control/Editor.vue'
import IconPicker from '@/components/control/IconPicker.vue'
import ScopeSelector from '@/components/control/ScopeSelector.vue'
import TagInput from '@/components/control/TagInput.vue'
import TreeSelect from '@/components/control/TreeSelect.vue'

// --- 表单数据 ---
interface DemoFormState {
  dateRange: DateRangeValue
  selectValue: number | null
  tags: string
  htmlContent: string
}

const formState = reactive<DemoFormState>({
  dateRange: [],
  selectValue: null,
  tags: 'Vue3,ElementPlus,Vite',
  htmlContent: '<p>欢迎使用 <b>Neat Admin</b> 富文本编辑器</p>',
})

// 模拟树形数据（DropdownSelect / TreeSelect 共用：字段名分别为 id / value）
const treeOptions: DropdownSelectNode[] = [
  {
    id: 1,
    label: '技术部',
    children: [
      { id: 11, label: '前端组' },
      { id: 12, label: '后端组' },
    ],
  },
  {
    id: 2,
    label: '市场部',
    children: [
      { id: 21, label: '销售一组' },
    ],
  },
]

// TreeSelect 单选绑定值（本地树演示）
const treeValue = ref<number | null>(null)
// ScopeSelector 演示（部门树多选）：走真实"组织架构"接口，需管理端登录态
const scopeValue = ref('')
// AreaCascader 演示（省市区级联）：走真实"行政区划"接口，按级懒加载
const areaValue = ref('')
// IconPicker 演示（element-plus 图标网格选择）
const iconValue = ref('Setting')
</script>

<template>
  <div class="component-group">
    <el-row :gutter="20">
      <el-col :span="12">
        <el-card shadow="hover" header="DateRangePicker (日期范围)">
          <DateRangePicker v-model="formState.dateRange" />
          <div class="value-display">
            Value: {{ formState.dateRange }}
          </div>
        </el-card>
      </el-col>
      <el-col :span="12">
        <el-card shadow="hover" header="DropdownSelect (下拉树选择)">
          <DropdownSelect
            v-model="formState.selectValue"
            :data="treeOptions"
            :props-options="{ label: 'label', children: 'children' }"
            placeholder="请选择部门"
          />
          <div class="value-display">
            Value: {{ formState.selectValue }}
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-row :gutter="20" class="mt-20">
      <el-col :span="8">
        <el-card shadow="hover" header="TagInput (标签输入)">
          <TagInput v-model="formState.tags" />
          <div class="value-display">
            Value: {{ formState.tags }}
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" header="LangSwitch (语言切换)">
          <LangSwitch />
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" header="TreeSelect (树形选择)">
          <TreeSelect
            v-model="treeValue"
            :data="treeOptions"
            value-prop="id"
            label-prop="label"
            placeholder="请选择部门"
          />
          <div class="value-display">
            Value: {{ treeValue }}
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-row :gutter="20" class="mt-20">
      <el-col :span="12">
        <el-card shadow="hover" header="ScopeSelector (人群范围选择)">
          <!-- 演示依赖"组织架构"真实接口（需管理端登录态）；接入业务时可自行替换数据源 -->
          <ScopeSelector v-model="scopeValue" mode="department" />
          <div class="value-display">
            Value: {{ scopeValue || '(未选择)' }}
          </div>
        </el-card>
      </el-col>
      <el-col :span="12">
        <el-card shadow="hover" header="AreaCascader (地区级联)">
          <!-- 演示依赖"行政区划"真实接口，按级懒加载；接入业务时可自行替换数据源 -->
          <AreaCascader v-model="areaValue" :depth="3" />
          <div class="value-display">
            Value: {{ areaValue || '(未选择)' }}
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-row :gutter="20" class="mt-20">
      <el-col :span="12">
        <el-card shadow="hover" header="IconPicker (图标选择)">
          <IconPicker v-model="iconValue" />
          <div class="value-display">
            Value: {{ iconValue || '(未选择)' }}
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-row :gutter="20" class="mt-20">
      <el-col :span="24">
        <el-card shadow="hover" header="Editor (富文本编辑器)">
          <Editor v-model="formState.htmlContent" :mini="false" />
          <div class="value-display text-ellipsis">
            Value: {{ formState.htmlContent }}
          </div>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<style lang="scss" scoped>
.component-group {
  padding: 10px;
}
.mt-20 { margin-top: 20px; }
.value-display {
  margin-top: 10px;
  padding: 8px;
  background-color: #f4f4f5;
  border-radius: 4px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
  font-family: monospace;
}
.text-ellipsis {
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
</style>
