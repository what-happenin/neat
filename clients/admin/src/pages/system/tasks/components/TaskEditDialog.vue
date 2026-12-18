<script setup lang="ts">
import type { RecurringTask, TaskArgItem } from '../data'
/**
 * 任务配置编辑弹窗（原型）。
 * 富配置：任务名 / ID / Cron / 启停 / 超时 / 重试 / 参数键值对 / 描述。
 * 数据为本地表单，保存后 emit('saved')，由父组件回写（原型态不落库）。
 */
import { Delete, Plus, QuestionFilled } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { computed, reactive, watch } from 'vue'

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

function addArg() {
  form.args.push({ key: '', value: '' })
}

function removeArg(index: number) {
  form.args.splice(index, 1)
}

function save() {
  if (!form.displayName.trim()) {
    ElMessage.warning('请填写任务名称')
    return
  }
  if (!form.id.trim()) {
    ElMessage.warning('请填写任务 ID（JobId 唯一标识）')
    return
  }
  if (!ID_PREFIX_PATTERN.test(form.id.trim())) {
    ElMessage.warning('任务 ID 只能包含小写字母、数字、冒号、下划线、短横线')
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
  const now = new Date().toISOString().slice(0, 19).replace('T', ' ')
  // 编辑模式保留运行态字段；新增/复制用空运行态
  const base = props.task ?? {} as RecurringTask
  const saved: RecurringTask = {
    ...base,
    id: form.id.trim(),
    displayName: form.displayName.trim(),
    tag: form.tag.trim() || undefined,
    cron: form.cron.trim(),
    enabled: form.enabled,
    timeoutSeconds: Number(form.timeoutSeconds) || 0,
    maxRetry: Number(form.maxRetry) || 0,
    description: form.description.trim(),
    remark: form.remark.trim(),
    args: form.args.filter(a => a.key.trim()),
    createdAt: base.createdAt || now,
    lastRunAt: base.lastRunAt || '',
    lastRunResult: base.lastRunResult || 'none',
    nextRunAt: base.nextRunAt || '--',
    runCount: base.runCount ?? 0,
    successRate: base.successRate ?? 0,
    lastError: base.lastError,
  }
  emit('saved', saved)
  emit('update:visible', false)
  ElMessage.success('任务配置已保存（原型态仅本地生效，待接后端）')
}
</script>

<template>
  <el-dialog
    :model-value="visible"
    :title="dialogTitle"
    width="960px"
    @update:model-value="(v: boolean) => emit('update:visible', v)"
  >
    <el-form label-width="96px">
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
        <el-form-item>
          <template #label>
            <span>任务 ID</span>
            <el-tooltip content="任务唯一标识（JobId）。新增/复制时可编辑，编辑已有任务时不可修改；建议按「域:动作」命名" placement="top">
              <el-icon class="help-icon">
                <QuestionFilled />
              </el-icon>
            </el-tooltip>
          </template>
          <el-input v-model="form.id" :disabled="!!props.task" placeholder="如 system:cleanup-logs" />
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
            <el-tooltip content="单次执行超时时限，超过后强制终止并记为失败" placement="top">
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
            <el-tooltip content="执行失败后的最大自动重试次数，0 表示不重试" placement="top">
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
