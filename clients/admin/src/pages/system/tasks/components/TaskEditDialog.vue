<script setup lang="ts">
import type { RecurringTask, TaskArgItem } from '../data'
import type { RecurringJobCatalogDto, RecurringJobSaveDto } from '@/api/generated/system'
/**
 * 任务配置编辑弹窗。
 * 富配置：任务名 / ID（新增/复制从 catalog 选型）/ Cron / 启停 / 超时 / 重试 / 参数键值对 / 描述。
 * 保存走后端任务管理 API：新增/复制 → POST；编辑 → PUT。
 */
import { Delete, Plus, QuestionFilled } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { computed, onMounted, reactive, ref, watch } from 'vue'
import { createApi } from '@/api/client-factory'
import { RecurringJobApi } from '@/api/generated/system'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

const props = defineProps<{
  visible: boolean
  task: RecurringTask | null
  /** 模式：新增 / 编辑 / 复制（决定弹窗标题与部分字段可用性） */
  mode?: 'create' | 'edit' | 'copy'
}>()

const emit = defineEmits<{
  (e: 'update:visible', v: boolean): void
  (e: 'saved', task: RecurringTask): void
}>()

const taskApi = createApi(RecurringJobApi)

/** 表单 label 宽度统一口径（随语言切换自动重算，避免散落硬编码像素值） */
const { formLabelWidth } = useFormLabelWidth()

const dialogTitle = computed(() => {
  const name = props.task?.displayName ?? ''
  if (props.mode === 'create')
    return '新增任务'
  if (props.mode === 'copy')
    return `复制任务：${name}`
  return `编辑任务：${name}`
})

interface FormState {
  displayName: string
  id: string
  tag: string
  cron: string
  enabled: boolean
  timeoutSeconds: number
  maxRetry: number
  description: string
  remark: string
  args: TaskArgItem[]
}

/** 可编辑的 ID 前缀（新增/复制模式），复用表单校验输入是否合法 */
const ID_PREFIX_PATTERN = /^[a-z0-9:_-]+$/

/** Cron 简易校验（5 段字符集合法） */
const CRON_PATTERN = /^[0-9,*/\-?\s]+$/

/** Cron 分段（按空白拆分） */
const CRON_SPLIT = /\s+/

/** 可注册任务目录（新增/复制选型，仅列出已支持的任务类型） */
const catalog = ref<RecurringJobCatalogDto[]>([])

/** 目录按 JobId 去重后的下拉选项（仅 Registered 的任务，避免选到不可调度的预留项） */
const catalogOptions = computed(() =>
  catalog.value
    .filter(item => isRegistered(item))
    .map(item => ({
      label: item.displayName || item.jobId!,
      value: item.jobId!,
    })),
)

/** 判断目录项是否可调度（catalog 描述含「预留」的不可真正调度，禁止新增选择） */
function isRegistered(item: RecurringJobCatalogDto): boolean {
  return !(item.description || '').includes('预留')
}

async function loadCatalog() {
  try {
    const res = await taskApi.apiAdminSystemTasksCatalogGet()
    const body = res.data as unknown as RecurringJobCatalogDto[]
    if (Array.isArray(body))
      catalog.value = body
  }
  catch {
    catalog.value = []
  }
}

onMounted(loadCatalog)

/** 新建默认空表单 */
function emptyForm(): FormState {
  return {
    displayName: '',
    id: '',
    tag: '',
    cron: '',
    enabled: true,
    timeoutSeconds: 600,
    maxRetry: 3,
    description: '',
    remark: '',
    args: [],
  }
}

const form = reactive<FormState>(emptyForm())

watch(
  () => [props.visible, props.task] as const,
  ([visible, selected]) => {
    if (!visible)
      return
    if (!selected) {
      // 新增模式：空表单
      Object.assign(form, emptyForm())
      return
    }
    const t = selected
    form.displayName = t.displayName
    form.id = t.id
    form.tag = t.tag || ''
    form.cron = t.cron
    form.enabled = t.enabled
    form.timeoutSeconds = t.timeoutSeconds
    form.maxRetry = t.maxRetry
    form.description = t.description
    form.remark = t.remark
    form.args = (t.args || []).map(a => ({ ...a }))
  },
  { immediate: true },
)

/** 选择目录项时自动带出中文名与分组 */
function onCatalogChange(jobId: string) {
  const item = catalog.value.find(c => c.jobId === jobId)
  if (item) {
    if (!form.displayName.trim())
      form.displayName = item.displayName || ''
    if (!form.tag.trim())
      form.tag = item.tag || ''
    if (!form.description.trim())
      form.description = item.description || ''
  }
}

function addArg() {
  form.args.push({ key: '', value: '' })
}

function removeArg(index: number) {
  form.args.splice(index, 1)
}

function buildPayload(): RecurringJobSaveDto {
  return {
    jobId: props.mode === 'edit' ? undefined : form.id.trim(),
    displayName: form.displayName.trim(),
    description: form.description.trim() || undefined,
    remark: form.remark.trim() || undefined,
    tag: form.tag.trim() || undefined,
    cron: form.cron.trim(),
    enabled: form.enabled,
    timeoutSeconds: Number(form.timeoutSeconds) || 600,
    maxRetry: Number(form.maxRetry) || 3,
    args: form.args.filter(a => a.key.trim()).map(a => ({ key: a.key.trim(), value: a.value.trim() })),
  }
}

async function save() {
  if (!form.displayName.trim()) {
    ElMessage.warning('请填写任务名称')
    return
  }
  if (props.mode !== 'edit' && !form.id.trim()) {
    ElMessage.warning('请选择任务 ID（JobId 唯一标识）')
    return
  }
  if (props.mode !== 'edit' && !ID_PREFIX_PATTERN.test(form.id.trim())) {
    ElMessage.warning('任务 ID 只能包含小写字母、数字、冒号、下划线、短横线')
    return
  }
  if (!form.cron.trim()) {
    ElMessage.warning('请填写 Cron 表达式')
    return
  }
  if (!CRON_PATTERN.test(form.cron.trim()) || form.cron.trim().split(CRON_SPLIT).length !== 5) {
    ElMessage.warning('Cron 必须是合法 5 段（分 时 日 月 周）')
    return
  }
  const invalidArg = form.args.find(a => a.key.trim())
  if (invalidArg && !invalidArg.value.trim()) {
    ElMessage.warning(`参数「${invalidArg.key.trim()}」缺少值`)
    return
  }

  const payload = buildPayload()
  try {
    if (props.mode === 'edit' && props.task) {
      await taskApi.apiAdminSystemTasksIdPut(props.task.dbId, payload)
    }
    else {
      await taskApi.apiAdminSystemTasksPost(payload)
    }
  }
  catch {
    return
  }

  const saved: RecurringTask = {
    ...(props.task ?? {
      dbId: 0,
      id: form.id.trim(),
      displayName: form.displayName.trim(),
      description: form.description.trim(),
      cron: form.cron.trim(),
      enabled: form.enabled,
      timeoutSeconds: Number(form.timeoutSeconds) || 600,
      maxRetry: Number(form.maxRetry) || 3,
      args: form.args.filter(a => a.key.trim()).map(a => ({ ...a })),
      tag: form.tag.trim() || undefined,
      lastRunAt: '',
      lastRunResult: 'none',
      nextRunAt: '--',
      createdAt: undefined,
      remark: form.remark.trim(),
      runCount: 0,
      successRate: 0,
    }),
    dbId: props.task?.dbId ?? 0,
    id: props.mode === 'edit' ? (props.task?.id ?? '') : form.id.trim(),
    displayName: form.displayName.trim(),
    cron: form.cron.trim(),
    enabled: form.enabled,
    timeoutSeconds: Number(form.timeoutSeconds) || 600,
    maxRetry: Number(form.maxRetry) || 3,
    args: form.args.filter(a => a.key.trim()).map(a => ({ ...a })),
  }
  emit('saved', saved)
  emit('update:visible', false)
  ElMessage.success(props.mode === 'edit' ? '任务配置已更新' : '任务创建成功')
}
</script>

<template>
  <el-dialog
    :model-value="visible"
    :title="dialogTitle"
    width="960px"
    @update:model-value="(v: boolean) => emit('update:visible', v)"
  >
    <el-form :label-width="formLabelWidth">
      <div class="form-grid">
        <el-form-item label="任务名称">
          <el-input v-model="form.displayName" placeholder="如：清理系统日志" />
        </el-form-item>
        <el-form-item>
          <template #label>
            <span>分组标签</span>
            <el-tooltip content="任务分组用的标签（如 系统维护/认证清理），列表与筛选按它归类；留空则回退取任务 ID 前缀" placement="top">
              <el-icon class="help-icon">
                <QuestionFilled />
              </el-icon>
            </el-tooltip>
          </template>
          <el-input v-model="form.tag" placeholder="如：系统维护" />
        </el-form-item>

        <!-- 新增/复制：从可调度目录选型（避免选到预留不可调度任务） -->
        <el-form-item v-if="mode !== 'edit'">
          <template #label>
            <span>任务 ID</span>
            <el-tooltip content="选择已支持的任务类型（JobId）。选中后自动带出中文名与分组，可在下方继续编辑" placement="top">
              <el-icon class="help-icon">
                <QuestionFilled />
              </el-icon>
            </el-tooltip>
          </template>
          <el-select
            v-model="form.id"
            filterable
            placeholder="选择任务类型"
            style="width: 100%"
            @change="onCatalogChange"
          >
            <el-option
              v-for="opt in catalogOptions"
              :key="opt.value"
              :label="opt.label"
              :value="opt.value"
            />
          </el-select>
        </el-form-item>
        <el-form-item v-else label="任务 ID">
          <el-input v-model="form.id" disabled :placeholder="form.id || '—'" />
        </el-form-item>

        <el-form-item>
          <template #label>
            <span>Cron</span>
            <el-tooltip content="标准 5 段 Cron（分 时 日 月 周），如 0 2 * * * 表示每天 02:00" placement="top">
              <el-icon class="help-icon">
                <QuestionFilled />
              </el-icon>
            </el-tooltip>
          </template>
          <el-input v-model="form.cron" placeholder="5 段式，如 0 2 * * *（每天 02:00）" />
        </el-form-item>
        <el-form-item>
          <template #label>
            <span>启用</span>
            <el-tooltip content="关闭后从调度器移除该任务，不再按周期执行" placement="top">
              <el-icon class="help-icon">
                <QuestionFilled />
              </el-icon>
            </el-tooltip>
          </template>
          <el-switch v-model="form.enabled" />
        </el-form-item>
        <el-form-item>
          <template #label>
            <span>超时(秒)</span>
            <el-tooltip content="单次执行预留超时时限（配置字段，暂不影响调度语义）" placement="top">
              <el-icon class="help-icon">
                <QuestionFilled />
              </el-icon>
            </el-tooltip>
          </template>
          <el-input-number v-model="form.timeoutSeconds" :min="1" :max="86400" />
        </el-form-item>
        <el-form-item>
          <template #label>
            <span>重试次数</span>
            <el-tooltip content="失败预留重试次数（配置字段，暂不影响调度语义）" placement="top">
              <el-icon class="help-icon">
                <QuestionFilled />
              </el-icon>
            </el-tooltip>
          </template>
          <el-input-number v-model="form.maxRetry" :min="0" :max="10" />
        </el-form-item>
      </div>

      <el-form-item>
        <template #label>
          <span>任务参数</span>
          <el-tooltip content="任务专属的键值参数，如日志清理任务的 RetentionDays=90（保留天数）" placement="top">
            <el-icon class="help-icon">
              <QuestionFilled />
            </el-icon>
          </el-tooltip>
        </template>
        <div class="args-editor">
          <div v-for="(arg, i) in form.args" :key="i" class="arg-row">
            <el-input v-model="arg.key" placeholder="参数名，如 RetentionDays" class="arg-key" />
            <el-input v-model="arg.value" placeholder="参数值，如 90" class="arg-value" />
            <el-button link type="danger" :icon="Delete" title="删除参数" @click="removeArg(i)" />
          </div>
          <el-button type="primary" plain size="small" :icon="Plus" @click="addArg">
            添加参数
          </el-button>
        </div>
      </el-form-item>

      <el-form-item label="描述">
        <el-input v-model="form.description" type="textarea" :rows="2" placeholder="任务职责说明" />
      </el-form-item>
      <el-form-item label="备注">
        <el-input v-model="form.remark" type="textarea" :rows="2" placeholder="调度备注" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="emit('update:visible', false)">
        取消
      </el-button>
      <el-button type="primary" @click="save">
        保存
      </el-button>
    </template>
  </el-dialog>
</template>

<style scoped lang="scss">
.form-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  column-gap: 24px;
}

.args-editor {
  width: 100%;

  .arg-row {
    display: flex;
    gap: 8px;
    margin-bottom: 8px;

    .arg-key { width: 220px; }
    .arg-value { flex: 1; }
  }
}

.help-icon {
  cursor: help;
  font-size: 14px;
  color: var(--el-text-color-secondary);
  margin-left: 4px;
}
</style>
