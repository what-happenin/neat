<script setup lang="ts">
import { DocumentCopy, Refresh } from '@element-plus/icons-vue'
import { useClipboard } from '@vueuse/core'
import { ElMessage } from 'element-plus'
import hljs from 'highlight.js/lib/core'
import csharp from 'highlight.js/lib/languages/csharp'
import javascript from 'highlight.js/lib/languages/javascript'
import xml from 'highlight.js/lib/languages/xml'
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import 'highlight.js/styles/atom-one-dark.css'

defineOptions({ name: 'CodegenPreviewPanel' })
const props = defineProps<{
  files: PreviewFile[]
  loading?: boolean
  summary: FieldSummary
}>()
const emit = defineEmits<{
  (e: 'preview'): void
}>()
hljs.registerLanguage('csharp', csharp)
hljs.registerLanguage('javascript', javascript)
hljs.registerLanguage('xml', xml)
hljs.registerLanguage('vue', xml)

/** 代码预览文件项 */
export interface PreviewFile {
  fileName: string
  filePath: string
  content: string
}

interface FieldSummary {
  total: number
  inList: number
  inForm: number
  unique: number
}

const { t } = useI18n()
const { copy, isSupported } = useClipboard()

const activeName = ref('')
const fileCount = computed(() => props.files.length)

watch(
  () => props.files,
  (files) => {
    if (files.length > 0 && !activeName.value) {
      activeName.value = files[0].fileName
    }
  },
  { immediate: true },
)

function highlight(fileName: string, content: string): string {
  if (!content) 
return ''
  let language = 'csharp'
  if (fileName.endsWith('.js')) 
language = 'javascript'
  else if (fileName.endsWith('.vue') || fileName.endsWith('.html')) 
language = 'xml'
  else if (fileName.endsWith('.ts') || fileName.endsWith('.tsx')) 
language = 'javascript'
  else if (fileName.endsWith('.sql')) 
language = 'xml'
  try {
    return hljs.highlight(content, { language }).value
  }
  catch {
    return content
  }
}

async function copyCurrent(content: string) {
  if (!isSupported.value) {
    ElMessage.warning(t('system.devTool.codegen.copyUnsupported'))
    return
  }
  await copy(content)
  ElMessage.success(t('system.devTool.codegen.copySuccess'))
}
</script>

<template>
  <div class="preview-panel">
    <!-- 顶栏：文件数 + 加载/刷新 + 复制当前 -->
    <div class="preview-bar">
      <el-text size="small" type="info">
        {{ fileCount }} 个文件
      </el-text>
      <div class="bar-actions">
        <el-button size="small" text type="primary" :loading="loading" @click="emit('preview')">
          <template #icon>
            <Refresh />
          </template>
          刷新
        </el-button>
        <el-button
          v-if="activeName"
          size="small"
          text
          type="primary"
          :icon="DocumentCopy"
          @click="copyCurrent(props.files.find(f => f.fileName === activeName)?.content ?? '')"
        >
          {{ t('system.devTool.codegen.copy') }}
        </el-button>
      </div>
    </div>

    <div v-loading="loading" class="preview-body">
      <template v-if="files.length > 0">
        <el-tabs v-model="activeName" class="file-tabs" stretch>
          <el-tab-pane v-for="file in files" :key="file.fileName" :label="file.fileName" :name="file.fileName" lazy>
            <div class="code-wrap">
              <pre><code class="hljs" v-html="highlight(file.fileName, file.content)" /></pre>
            </div>
          </el-tab-pane>
        </el-tabs>
        <div class="file-path-bar">
          <el-tag size="small" type="info" effect="plain">
            {{ props.files.find(f => f.fileName === activeName)?.filePath }}
          </el-tag>
        </div>
      </template>
      <el-empty v-else :description="t('system.devTool.codegen.fileNotLoaded')" :image-size="56" />
    </div>

    <!-- 底部：字段摘要信息行（按钮统一在抽屉 footer） -->
    <div class="panel-summary">
      <el-text size="small" type="info">
        {{ t('system.devTool.codegen.fieldSummaryText', {
          total: summary.total, list: summary.inList, form: summary.inForm, unique: summary.unique,
        }) }}
      </el-text>
    </div>
  </div>
</template>

<style scoped>
.preview-panel {
  display: flex;
  flex-direction: column;
  height: 100%;
}
.preview-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 8px;
}
.bar-actions {
  display: flex;
  align-items: center;
  gap: 4px;
}
.preview-body {
  flex: 1;
  min-height: 0;
  display: flex;
  flex-direction: column;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 4px;
  overflow: hidden;
}
.file-tabs {
  flex: 1;
  min-height: 0;
  display: flex;
  flex-direction: column;
}
.file-tabs :deep(.el-tabs__content) {
  flex: 1;
  overflow: hidden;
}
.file-tabs :deep(.el-tab-pane) {
  height: 100%;
}
.code-wrap {
  height: 100%;
  background-color: #282c34;
  overflow: auto;
}
.code-wrap pre {
  margin: 0;
  padding: 14px;
  font-family: Consolas, Monaco, 'Andale Mono', 'Ubuntu Mono', monospace;
  font-size: 13px;
  line-height: 1.7;
}
.file-path-bar {
  padding: 6px 8px;
  border-top: 1px solid var(--el-border-color-lighter);
  background-color: var(--el-fill-color-light);
}
.panel-summary {
  padding-top: 8px;
}
</style>
