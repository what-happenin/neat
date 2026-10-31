<script setup lang="ts">
import type { CodeGenConfigDto } from '@/api/generated/system'
import { DocumentCopy } from '@element-plus/icons-vue'
import { useClipboard } from '@vueuse/core'
import { ElMessage, ElMessageBox } from 'element-plus'
import hljs from 'highlight.js/lib/core'
import csharp from 'highlight.js/lib/languages/csharp'
import javascript from 'highlight.js/lib/languages/javascript'
import xml from 'highlight.js/lib/languages/xml'
import { onMounted, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { CodeGenApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import service from '@/request/http'
import 'highlight.js/styles/atom-one-dark.css'

/** 生成客户端把响应体标注为 void，运行时 http 拦截器返回完整 AxiosResponse；此处按实际形状收窄 */
interface ApiResponse<T> { data?: T }

/** 代码生成实体元信息 */
interface CodeGenEntity {
  name: string
  description?: string | null
  fullName?: string | null
}

/** 代码预览结果（单个文件） */
interface CodeGenPreviewFile {
  fileName: string
  filePath: string
  content: string
}

/** 代码生成表单（对应 CodeGenConfigDto 的实际消费字段） */
interface CodeGenForm {
  entityName: string
  moduleName: string
  featureName: string
  chineseName: string
  generateService: boolean
  generateController: boolean
  generateVuePages: boolean
  uniqueFields: string[]
}

// 注册需要的语言
hljs.registerLanguage('csharp', csharp)
hljs.registerLanguage('javascript', javascript)
hljs.registerLanguage('xml', xml)
hljs.registerLanguage('vue', xml) // Vue template as XML/HTML

const { copy, isSupported } = useClipboard()

const codeGenApi = createApi(CodeGenApi)
const loading = ref(false)
const generating = ref(false)
const entities = ref<CodeGenEntity[]>([])
const previewResults = ref<CodeGenPreviewFile[]>([])
const activeTab = ref('')
const { formLabelWidth } = useFormLabelWidth()

const config = reactive<CodeGenForm>({
  entityName: '',
  moduleName: '',
  featureName: '',
  chineseName: '',
  generateService: true,
  generateController: true,
  generateVuePages: true,
  uniqueFields: [],
})

onMounted(() => {
  loadEntities()
})

/** 字段元数据（table-meta 接口返回） */
const fieldMeta = reactive<{ fields: any[] }>({ fields: [] })

/** 加载选中实体的字段配置 */
async function loadFieldMeta() {
  fieldMeta.fields = []
  try {
    const res: any = await service.post('/api/admin/system/code-gen/table-meta', config, { returnRaw: true } as never)
    const meta = res?.data
    if (meta && Array.isArray(meta.fields)) {
      fieldMeta.fields = meta.fields
    }
  }
  catch (err) {
    console.error('table-meta 加载失败', err)
  }
}

/** 切换字段是否唯一（对应 CodeGenConfigDto.UniqueFields，生成 ExistsAsync 防重校验） */
function toggleUnique(fieldName: string, checked: boolean) {
  const idx = config.uniqueFields.indexOf(fieldName)
  if (checked && idx < 0)
    config.uniqueFields.push(fieldName)
  else if (!checked && idx >= 0)
    config.uniqueFields.splice(idx, 1)
}

async function loadEntities() {
  try {
    const res = await codeGenApi.apiAdminSystemCodeGenEntitiesGet()
    const payload = res as unknown as ApiResponse<CodeGenEntity[]>
    entities.value = payload.data || (res as unknown as CodeGenEntity[])
  }
  catch (err) {
    console.error(err)
    ElMessage.error('加载实体列表失败')
  }
}

function handleEntityChange(val: string) {
  const entity = entities.value.find(e => e.name === val)
  if (entity) {
    // Auto fill chinese name from description
    config.chineseName = entity.description || entity.name

    // Auto guess module name (Domain.Entities.System.SysUser -> System)
    if (entity.fullName) {
      const parts = entity.fullName.split('.')
      // 例如 Domain.Entities.System.SysUser -> parts[0]=Domain, parts[1]=Entities, parts[2]=System
      if (parts.length >= 4) {
        config.moduleName = parts[parts.length - 2]
      }
    }

    // Auto guess feature name (SysUser -> User)
    // 简单的去除 Sys 前缀逻辑，视项目规范而定
    if (entity.name.startsWith('Sys')) {
      config.featureName = entity.name.substring(3)
    }
    else {
      config.featureName = entity.name
    }

    loadFieldMeta()
  }
}

async function handlePreview() {
  if (!config.entityName) {
    ElMessage.warning('请先选择实体')
    return
  }

  loading.value = true
  try {
    // CodeGenForm 与 CodeGenConfigDto 字段一致，可直接作为入参
    const dto: CodeGenConfigDto = config
    const res = await codeGenApi.apiAdminSystemCodeGenPreviewPost(dto)
    const payload = res as unknown as ApiResponse<CodeGenPreviewFile[]>
    previewResults.value = payload.data || (res as unknown as CodeGenPreviewFile[])
    if (previewResults.value.length > 0) {
      activeTab.value = previewResults.value[0].fileName
    }
  }
  catch (err) {
    console.error(err)
    ElMessage.error('预览失败')
  }
  finally {
    loading.value = false
  }
}

async function handleGenerate() {
  if (!config.entityName) {
    ElMessage.warning('请先选择实体')
    return
  }

  try {
    await ElMessageBox.confirm('确定要生成代码文件吗？这将覆盖同名文件，请谨慎操作！', '覆盖警告', {
      type: 'warning',
      confirmButtonText: '确定生成',
      cancelButtonText: '取消',
    })

    generating.value = true
    // CodeGenForm 与 CodeGenConfigDto 字段一致，可直接作为入参
    const dto: CodeGenConfigDto = config
    await codeGenApi.apiAdminSystemCodeGenGeneratePost(dto)
    ElMessage.success('代码生成成功！请在VS Code中查看生成的代码。')
  }
  catch (err) {
    if (err !== 'cancel') {
      console.error(err)
      ElMessage.error('生成失败')
    }
  }
  finally {
    generating.value = false
  }
}

async function handleCopyCode(content: string) {
  if (!isSupported.value) {
    ElMessage.warning('您的浏览器不支持自动复制')
    return
  }
  await copy(content)
  ElMessage.success('代码已复制到剪贴板')
}

// 代码高亮函数
function highlightCode(fileName: string, content: string): string {
  if (!content)
    return ''
  let language = 'csharp' // default

  if (fileName.endsWith('.js'))
    language = 'javascript'
  else if (fileName.endsWith('.vue'))
    language = 'xml'
  else if (fileName.endsWith('.cs'))
    language = 'csharp'

  try {
    return hljs.highlight(content, { language }).value
  }
  catch (e) {
    console.warn('Highlight error:', e)
    return content // fallback
  }
}
</script>

<template>
  <PageContainer>
    <el-row :gutter="20" class="codegen-container">
      <!-- Left: Configuration -->
      <el-col :span="8">
        <el-card header="配置生成选项" shadow="never" class="config-card">
          <el-form :model="config" :label-width="formLabelWidth">
            <el-form-item label="选择实体">
              <el-select
                v-model="config.entityName"
                filterable
                placeholder="请选择实体"
                style="width: 100%"
                @change="handleEntityChange"
              >
                <el-option
                  v-for="item in entities"
                  :key="item.name"
                  :label="`${item.name} (${item.description})`"
                  :value="item.name"
                />
              </el-select>
            </el-form-item>

            <el-divider>基本信息</el-divider>

            <el-form-item label="模块名称">
              <el-input v-model="config.moduleName" placeholder="e.g. System" />
            </el-form-item>
            <el-form-item label="功能名称">
              <el-input v-model="config.featureName" placeholder="e.g. Order" />
            </el-form-item>
            <el-form-item label="中文名称">
              <el-input v-model="config.chineseName" placeholder="e.g. 订单" />
            </el-form-item>

            <el-divider>生成内容</el-divider>

            <el-form-item>
              <div class="checkbox-group">
                <el-checkbox v-model="config.generateService">
                  Service Interface & Impl
                </el-checkbox>
                <el-checkbox v-model="config.generateController">
                  Controller
                </el-checkbox>
                <el-checkbox v-model="config.generateVuePages">
                  Vue Pages (List/Edit)
                </el-checkbox>
              </div>
            </el-form-item>

            <!-- 字段配置预览（table-meta 返回） -->
            <el-divider>字段清单</el-divider>
            <el-empty v-if="fieldMeta.fields.length === 0" description="选择实体后展示字段配置" :image-size="48" />
            <el-table
              v-else
              :data="fieldMeta.fields"
              size="small"
              border
              max-height="320"
            >
              <el-table-column prop="name" label="字段" width="120" />
              <el-table-column prop="clrType" label="类型" width="90" />
              <el-table-column prop="controlType" label="控件" width="90" />
              <el-table-column prop="comment" label="说明" min-width="120" show-overflow-tooltip />
              <el-table-column label="必填" width="60" align="center">
                <template #default="scope">
                  <el-tag v-if="scope.row.isRequired" size="small" type="danger">
                    是
                  </el-tag>
                  <el-tag v-else size="small" type="info">
                    否
                  </el-tag>
                </template>
              </el-table-column>
              <el-table-column label="唯一" width="60" align="center">
                <template #default="scope">
                  <el-checkbox
                    :model-value="config.uniqueFields.includes(scope.row.name)"
                    @change="(val: boolean | string | number) => toggleUnique(scope.row.name, Boolean(val))"
                  />
                </template>
              </el-table-column>
            </el-table>

            <el-form-item class="form-actions">
              <el-button type="primary" :loading="loading" @click="handlePreview">
                预览代码
              </el-button>
              <!-- 执行会写文件：单独权限码控制，只读角色（如审计/演示）看不到此按钮 -->
              <el-button
                v-permission="'system:devtool:codegen:execute'"
                type="success"
                :loading="generating"
                @click="handleGenerate"
              >
                执行生成
              </el-button>
            </el-form-item>
          </el-form>
        </el-card>
      </el-col>

      <!-- Right: Preview -->
      <el-col :span="16">
        <el-card header="代码预览" shadow="never" class="preview-card">
          <el-tabs v-if="previewResults.length > 0" v-model="activeTab">
            <el-tab-pane
              v-for="file in previewResults"
              :key="file.fileName"
              :label="file.fileName"
              :name="file.fileName"
            >
              <div class="code-header">
                <el-tag size="small">
                  {{ file.filePath }}
                </el-tag>
                <el-button
                  type="primary"
                  link
                  :icon="DocumentCopy"
                  @click="handleCopyCode(file.content)"
                >
                  复制
                </el-button>
              </div>
              <div class="code-preview-wrapper">
                <pre><code class="hljs" v-html="highlightCode(file.fileName, file.content)" /></pre>
              </div>
            </el-tab-pane>
          </el-tabs>
          <el-empty v-else description="请先配置并点击预览" />
        </el-card>
      </el-col>
    </el-row>
  </PageContainer>
</template>

<style scoped>
.codegen-container {
  padding: 0; /* PageContainer has padding */
}
.config-card {
  height: 100%;
}
/* 复选框组：竖排且拉开行距，便于阅读 */
.checkbox-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}
/* 底部操作按钮：与上方字段清单拉开间距，按钮组内边距统一 */
.form-actions {
  margin-top: 4px;
  :deep(.el-form-item__content) {
    justify-content: flex-start;
    gap: 8px;
  }
}
.preview-card {
  height: 100%;
  display: flex;
  flex-direction: column;
}
:deep(.el-card__body) {
  flex: 1;
  overflow: hidden;
  display: flex;
  flex-direction: column;
}
:deep(.el-tabs) {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: hidden;
}
:deep(.el-tabs__content) {
  flex: 1;
  overflow: auto;
}
.code-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 10px;
}
/* Code Preview Styles */
.code-preview-wrapper {
  background-color: #282c34;
  border-radius: 4px;
  padding: 12px;
  overflow: auto;
  height: calc(100vh - 300px); /* Adapt to screen */
}
.code-preview-wrapper pre {
  margin: 0;
  font-family: Consolas, Monaco, 'Andale Mono', 'Ubuntu Mono', monospace;
  font-size: 14px;
}
</style>
