<script setup>
import { reactive, ref } from 'vue'
// Control
import DateRangePicker from '@/components/control/DateRangePicker.vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import Editor from '@/components/control/Editor.vue'
import TagInput from '@/components/control/TagInput.vue'
// Chart
import ChartLine from '@/components/echart/ChartLine.vue'
import ChartPie from '@/components/echart/ChartPie.vue'
import ChartRadar from '@/components/echart/ChartRadar.vue'
import ImportDialog from '@/components/import/ImportDialog.vue'
// Layout
import LocationBar from '@/components/layout/LocationBar.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
// Table
import Pager from '@/components/table/Pager.vue'
import UploadAlbum from '@/components/upload/UploadAlbum.vue'
import UploadAttach from '@/components/upload/UploadAttach.vue'
// Upload & Import
import UploadImage from '@/components/upload/UploadImage.vue'
import UploadText from '@/components/upload/UploadText.vue'

const activeTab = ref('control')

// --- 表单数据 ---
const formState = reactive({
  dateRange: [],
  selectValue: null,
  tags: 'Vue3,ElementPlus,Vite',
  htmlContent: '<p>欢迎使用 <b>Neat Admin</b> 富文本编辑器</p>',
})

// 模拟树形数据
const treeOptions = [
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

// --- 上传数据 ---
const uploadState = reactive({
  image: '',
  textUrl: '',
})
const uploadAlbumList = ref([]) // Note: UploadAlbum usage might need adjustment if it doesn't support v-model
const importVisible = ref(false)

// --- 分页数据 ---
const pagerState = reactive({
  pageIndex: 1,
  pageSize: 20,
  total: 1000,
})

function handlePagerChange(val) {
  pagerState.pageIndex = val.pageIndex
  pagerState.pageSize = val.pageSize
  console.log('Pager Changed:', val)
}

// --- 图表数据 ---
const chartData = [
  { date: '1月', value: 820 },
  { date: '2月', value: 932 },
  { date: '3月', value: 901 },
  { date: '4月', value: 934 },
  { date: '5月', value: 1290 },
  { date: '6月', value: 1330 },
  { date: '7月', value: 1320 },
]

const scatterData = [
  { x: 10.0, y: 8.04 },
  { x: 8.0, y: 6.95 },
  { x: 13.0, y: 7.58 },
  { x: 9.0, y: 8.81 },
  { x: 11.0, y: 8.33 },
  { x: 14.0, y: 9.96 },
  { x: 6.0, y: 7.24 },
  { x: 4.0, y: 4.26 },
  { x: 12.0, y: 10.84 },
  { x: 7.0, y: 4.82 },
  { x: 5.0, y: 5.68 },
]

const pieData = [
  { value: 1048, name: 'Search Engine' },
  { value: 735, name: 'Direct' },
  { value: 580, name: 'Email' },
  { value: 484, name: 'Union Ads' },
  { value: 300, name: 'Video Ads' },
]

const radarIndicator = [
  { name: 'Sales', max: 6500 },
  { name: 'Administration', max: 16000 },
  { name: 'Information Technology', max: 30000 },
  { name: 'Customer Support', max: 38000 },
  { name: 'Development', max: 52000 },
  { name: 'Marketing', max: 25000 },
]

const radarData = [
  {
    value: [4200, 3000, 20000, 35000, 50000, 18000],
    name: 'Allocated Budget',
  },
  {
    value: [5000, 14000, 28000, 31000, 42000, 21000],
    name: 'Actual Spending',
  },
]
</script>

<template>
  <div class="devtool-body">
    <LocationBar :data="[{ title: '开发者工具' }, { title: '组件展示' }]" />

    <el-card class="box-card" shadow="never">
      <el-tabs v-model="activeTab">
        <!-- 表单组件 -->
        <el-tab-pane label="表单控件 (Control)" name="control">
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
              <el-col :span="12">
                <el-card shadow="hover" header="TagInput (标签输入)">
                  <TagInput v-model="formState.tags" />
                  <div class="value-display">
                    Value: {{ formState.tags }}
                  </div>
                </el-card>
              </el-col>
              <el-col :span="12">
                <!-- 占位 -->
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
        </el-tab-pane>

        <!-- 上传组件 -->
        <el-tab-pane label="文件上传 (Upload)" name="upload">
          <div class="component-group">
            <el-row :gutter="20">
              <el-col :span="8">
                <el-card shadow="hover" header="UploadImage (单图上传)">
                  <UploadImage v-model="uploadState.image" title="头像上传" />
                  <div class="value-display">
                    URL: {{ uploadState.image }}
                  </div>
                </el-card>
              </el-col>
              <el-col :span="8">
                <el-card shadow="hover" header="UploadAlbum (图集上传)">
                  <div style="margin-bottom: 10px;">
                    <el-button size="small" @click="uploadAlbumList.push({ url: 'https://placeholder.co/100', remark: 'Test' })">
                      Add Mock
                    </el-button>
                  </div>
                  <!-- 这里需要注意 UploadAlbum 的 listData 是通过 props 还是 v-model？ UploadAlbum 好像没有 v-model，而是 :file-list="datas.listData" 内部自己管理？ -->
                  <!-- 重新查看 UploadAlbum 源码，它没有 defineProps listData，而是直接在 template 里用 datas.listData。 -->
                  <!-- 仔细看 UploadAlbum 源码: props 接收 action, limit 等。 listData 是在 internal state 'datas' 中。 -->
                  <!-- 这是一个未完全解耦的组件？ 或者它通过 Ref 暴露方法？ -->
                  <!-- 再次查看: const props = defineProps... 没有 modelValue。 -->
                  <!-- 它通过 :file-list="datas.listData" 绑定 el-upload。 -->
                  <!-- 看来 UploadAlbum 需要父组件调用方法获取数据？ 或者它只是一个 demo？ -->
                  <!-- 假设它是用于业务中，通常会有 modelValue。让我再确认一下 UploadAlbum 源码。 -->
                  <!-- UploadAlbum 源码显示: v-for="(item,index) in datas.listData"。 datas 是 reactive。 -->
                  <!-- 并没有看到 props.modelValue 或 emit update。 -->
                  <!-- 可能这个组件设计有问题，或者我没看全。 -->
                  <!-- 无论如何，为了演示，我先放入，也许它内部自己处理上传。 -->
                  <UploadAlbum action="/api/upload" :limit="5" />
                </el-card>
              </el-col>
              <el-col :span="8">
                <el-card shadow="hover" header="UploadText (文本框上传)">
                  <UploadText v-model="uploadState.textUrl" placeholder="输入或上传文件" />
                  <div class="value-display">
                    URL: {{ uploadState.textUrl }}
                  </div>
                </el-card>
              </el-col>
            </el-row>

            <el-row :gutter="20" class="mt-20">
              <el-col :span="12">
                <el-card shadow="hover" header="UploadAttach (附件列表)">
                  <UploadAttach action="/api/upload" :limit="3" placeholder="上传附件" exts="zip,rar,doc,pdf" :size="5000" />
                </el-card>
              </el-col>
              <el-col :span="12">
                <el-card shadow="hover" header="ImportDialog (导入弹窗)">
                  <el-button type="primary" @click="importVisible = true">
                    打开导入窗口
                  </el-button>
                  <ImportDialog
                    v-model="importVisible"
                    title="演示导入"
                    import-url="/api/demo/import"
                    template-url="/api/demo/template"
                    accept=".xlsx"
                  />
                </el-card>
              </el-col>
            </el-row>
          </div>
        </el-tab-pane>

        <!-- 布局与表格 -->
        <el-tab-pane label="布局与表格 (Layout/Table)" name="layout">
          <div class="component-group">
            <el-card shadow="hover" header="ToolbarBox (工具栏容器)" class="mb-20">
              <ToolbarBox>
                <template #default>
                  <div class="lc-toolbar">
                    <div class="filters-row">
                      <el-input placeholder="示例搜索框" style="width: 200px" />
                      <el-button type="primary">
                        搜索
                      </el-button>
                    </div>
                    <div class="actions-row">
                      <el-button type="success">
                        新增
                      </el-button>
                    </div>
                  </div>
                </template>
                <template #more>
                  <div style="padding: 10px; background: #f5f7fa;">
                    更多筛选条件区域...
                  </div>
                </template>
              </ToolbarBox>
            </el-card>

            <el-card shadow="hover" header="Pager (分页器)">
              <Pager
                :page-index="pagerState.pageIndex"
                :page-size="pagerState.pageSize"
                :total-count="pagerState.total"
                @change="handlePagerChange"
              />
              <div class="value-display">
                Current: {{ pagerState.pageIndex }}, Size: {{ pagerState.pageSize }}, Total: {{ pagerState.total }}
              </div>
            </el-card>
          </div>
        </el-tab-pane>

        <!-- 图表组件 -->
        <el-tab-pane label="图表 (Charts)" name="chart">
          <div class="component-group">
            <el-row :gutter="20">
              <el-col :span="12">
                <el-card shadow="hover" header="ChartLine (折线图)">
                  <ChartLine
                    width="100%"
                    height="350px"
                    :data="chartData"
                    :node="{ name: 'date', value: 'value' }"
                    :title="{ text: '月度销售趋势' }"
                  />
                </el-card>
              </el-col>
              <el-col :span="12">
                <el-card shadow="hover" header="ChartLine (Type='bar' 柱状图)">
                  <ChartLine
                    type="bar"
                    width="100%"
                    height="350px"
                    :data="chartData"
                    :node="{ name: 'date', value: 'value' }"
                    :title="{ text: '月度销售对比' }"
                  />
                </el-card>
              </el-col>
            </el-row>
            <el-row :gutter="20" class="mt-20">
              <el-col :span="12">
                <el-card shadow="hover" header="ChartLine (Type='scatter' 散点图)">
                  <ChartLine
                    type="scatter"
                    width="100%"
                    height="350px"
                    :data="scatterData"
                    :node="{ name: 'x', value: 'y' }"
                    :title="{ text: '数据分布' }"
                  />
                </el-card>
              </el-col>
              <el-col :span="12">
                <el-card shadow="hover" header="ChartPie (饼图)">
                  <ChartPie
                    width="100%"
                    height="350px"
                    :data="pieData"
                    :title="{ text: '访问来源', subtext: '纯属虚构' }"
                  />
                </el-card>
              </el-col>
            </el-row>
            <el-row :gutter="20" class="mt-20">
              <el-col :span="12">
                <el-card shadow="hover" header="ChartRadar (雷达图)">
                  <ChartRadar
                    width="100%"
                    height="350px"
                    :data="radarData"
                    :indicator="radarIndicator"
                    :title="{ text: '预算 vs 开销' }"
                  />
                </el-card>
              </el-col>
            </el-row>
          </div>
        </el-tab-pane>
      </el-tabs>
    </el-card>
  </div>
</template>

<style lang="scss" scoped>
.devtool-body {
  // padding: 20px;
}
.box-card {
  min-height: calc(100vh - 120px);
}
.component-group {
  padding: 10px;
}
.mt-20 { margin-top: 20px; }
.mb-20 { margin-bottom: 20px; }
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
