<script setup lang="ts">
import type { ElTable } from 'element-plus'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'

/** 字段可编辑模型：后端 table-meta 推导 + 前端展示层扩展项 */
export interface EditableField {
  name: string
  camelName?: string
  clrType: string
  tsType?: string
  comment: string
  isPrimaryKey: boolean
  isAuditField: boolean
  isRequired: boolean
  maxLength?: number
  controlType: string
  /** 展示层可编辑扩展（纯前端，后端就绪后切后端消费） */
  isUnique: boolean // 映射 parent uniqueFields
  inInsert: boolean
  inEdit: boolean
  inList: boolean
  inQuery: boolean
  dictType: string // 字典类型（展示层）
}

defineOptions({ name: 'CodegenFieldStep' })

const props = defineProps<{
  fields: EditableField[]
  loading: boolean
}>()

const emit = defineEmits<{
  (e: 'uniqueChange', row: EditableField, checked: boolean): void
  (e: 'reset'): void
}>()

const { t } = useI18n()

/** 控件类型候选（对齐后端 MapToControlType 支持集合） */
const controlTypeOptions = ['input', 'number', 'textarea', 'select', 'radio', 'checkbox', 'date', 'datetime', 'switch', 'upload', 'editor']

/** 行勾选（批量设置用） */
const selectedRows = ref<EditableField[]>([])
const tableRef = ref<InstanceType<typeof ElTable> | null>(null)

const configuredCount = computed(() => props.fields.filter(f => !f.isAuditField).length)
const listCount = computed(() => props.fields.filter(f => f.inList && !f.isAuditField).length)

/** 批量设置弹层状态 */
const batchVisible = ref(false)
const batchConfig = reactive({
  controlType: '' as string,
  isRequired: null as boolean | null,
  inList: null as boolean | null,
  inQuery: null as boolean | null,
})

function toggleUnique(row: EditableField, checked: boolean) {
  row.isUnique = checked
  emit('uniqueChange', row, checked)
}

function flipRow(row: EditableField, key: 'inInsert' | 'inEdit' | 'inList' | 'inQuery') {
  row[key] = !row[key]
}

function applyBatch() {
  selectedRows.value.forEach((row) => {
    if (batchConfig.controlType) 
row.controlType = batchConfig.controlType
    if (batchConfig.isRequired !== null) 
row.isRequired = batchConfig.isRequired
    if (batchConfig.inList !== null) 
row.inList = batchConfig.inList
    if (batchConfig.inQuery !== null) 
row.inQuery = batchConfig.inQuery
  })
  selectedRows.value.forEach(row => tableRef.value?.toggleRowSelection(row, false))
  selectedRows.value = []
  batchVisible.value = false
}

/** 可编辑/禁用的判定 */
const isLocked = (row: EditableField) => row.isPrimaryKey || row.isAuditField
</script>

<template>
  <div class="field-step">
    <div class="toolbar">
      <div class="toolbar-left">
        <el-text size="small" type="info">
          {{ t('system.devTool.codegen.fieldStats', { total: fields.length, biz: configuredCount, list: listCount }) }}
        </el-text>
      </div>
      <div class="toolbar-right">
        <el-button size="small" plain @click="emit('reset')">
          {{ t('system.devTool.codegen.resetDefault') }}
        </el-button>
        <el-button
          size="small"
          type="primary"
          plain
          :disabled="selectedRows.length === 0"
          @click="batchVisible = true"
        >
          {{ t('system.devTool.codegen.batchSet', { count: selectedRows.length }) }}
        </el-button>
        <el-tooltip :content="t('system.devTool.codegen.batchTip')" placement="top" effect="dark">
          <el-icon class="qtip">
            <QuestionFilled />
          </el-icon>
        </el-tooltip>
      </div>
    </div>

    <el-table
      ref="tableRef"
      v-loading="loading"
      :data="fields"
      border
      row-key="name"
      max-height="520"
      @selection-change="(rows: EditableField[]) => (selectedRows = rows)"
    >
      <el-table-column type="selection" width="44" />
      <el-table-column :label="t('system.devTool.codegen.columnName')" prop="name" width="160" show-overflow-tooltip fixed />
      <el-table-column :label="t('system.devTool.codegen.columnType')">
        <template #default="{ row }">
          <span class="clr-type">{{ row.clrType }}</span>
          <el-tag v-if="row.tsType" size="small" type="info" effect="plain" class="ts-tag">
            {{ row.tsType }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column :label="t('system.devTool.codegen.columnLabel')" min-width="150">
        <template #default="{ row }">
          <el-input
            v-if="!isLocked(row)"
            v-model="row.comment"
            :placeholder="t('system.devTool.codegen.columnLabel')"
          />
          <span v-else>{{ row.comment || row.name }}</span>
        </template>
      </el-table-column>
      <el-table-column :label="t('system.devTool.codegen.columnControl')" width="140">
        <template #default="{ row }">
          <el-tag v-if="isLocked(row)" size="small" type="info" effect="plain">
            {{ row.controlType }}
          </el-tag>
          <el-select v-else v-model="row.controlType" class="wide-select">
            <el-option v-for="c in controlTypeOptions" :key="c" :label="c" :value="c" />
          </el-select>
        </template>
      </el-table-column>
      <el-table-column :label="t('system.devTool.codegen.columnDict')" width="120">
        <template #default="{ row }">
          <el-input
            v-if="!isLocked(row)"
            v-model="row.dictType"
            :placeholder="t('system.devTool.codegen.batchKeep')"
          />
          <span v-else>—</span>
        </template>
      </el-table-column>
      <el-table-column :label="t('system.devTool.codegen.columnRequired')" width="56" align="center">
        <template #default="{ row }">
          <el-checkbox :model-value="row.isRequired" :disabled="isLocked(row)" @change="(v: boolean | string | number) => (row.isRequired = Boolean(v))" />
        </template>
      </el-table-column>
      <el-table-column :label="t('system.devTool.codegen.columnInsert')" width="52" align="center">
        <template #default="{ row }">
          <el-checkbox :model-value="row.inInsert" :disabled="isLocked(row)" @change="() => flipRow(row, 'inInsert')" />
        </template>
      </el-table-column>
      <el-table-column :label="t('system.devTool.codegen.columnEdit')" width="52" align="center">
        <template #default="{ row }">
          <el-checkbox :model-value="row.inEdit" :disabled="isLocked(row)" @change="() => flipRow(row, 'inEdit')" />
        </template>
      </el-table-column>
      <el-table-column :label="t('system.devTool.codegen.columnList')" width="52" align="center">
        <template #default="{ row }">
          <el-checkbox :model-value="row.inList" :disabled="isLocked(row)" @change="() => flipRow(row, 'inList')" />
        </template>
      </el-table-column>
      <el-table-column :label="t('system.devTool.codegen.columnQuery')" width="52" align="center">
        <template #default="{ row }">
          <el-checkbox :model-value="row.inQuery" :disabled="isLocked(row)" @change="() => flipRow(row, 'inQuery')" />
        </template>
      </el-table-column>
      <el-table-column :label="t('system.devTool.codegen.columnUnique')" width="52" align="center">
        <template #default="{ row }">
          <el-checkbox v-if="!row.isPrimaryKey && !row.isAuditField" :model-value="row.isUnique" @change="(v: boolean | string | number) => toggleUnique(row, Boolean(v))" />
          <el-tag v-else size="small" type="info" effect="plain">
            —
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column :label="t('system.devTool.codegen.columnLock')" width="86" align="center">
        <template #default="{ row }">
          <el-tag v-if="row.isPrimaryKey" size="small" type="warning" effect="light">
            {{ t('system.devTool.codegen.tagPrimary') }}
          </el-tag>
          <el-tag v-else-if="row.isAuditField" size="small" type="info" effect="light">
            {{ t('system.devTool.codegen.tagAudit') }}
          </el-tag>
          <span v-else>—</span>
        </template>
      </el-table-column>
    </el-table>

    <!-- 批量设置弹层 -->
    <el-dialog v-model="batchVisible" :title="t('system.devTool.codegen.batchDialogTitle')" width="440px" append-to-body>
      <el-form label-width="90px" size="default">
        <el-form-item :label="t('system.devTool.codegen.batchControl')">
          <el-select v-model="batchConfig.controlType" clearable :placeholder="t('system.devTool.codegen.batchKeep')" style="width: 100%">
            <el-option v-for="c in controlTypeOptions" :key="c" :label="c" :value="c" />
          </el-select>
        </el-form-item>
        <el-form-item :label="t('system.devTool.codegen.batchRequired')">
          <el-radio-group v-model="batchConfig.isRequired">
            <el-radio :value="true">
              {{ t('system.devTool.codegen.batchRequiredYes') }}
            </el-radio>
            <el-radio :value="false">
              {{ t('system.devTool.codegen.batchRequiredNo') }}
            </el-radio>
            <el-radio :value="null">
              {{ t('system.devTool.codegen.batchKeep') }}
            </el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item :label="t('system.devTool.codegen.batchList')">
          <el-radio-group v-model="batchConfig.inList">
            <el-radio :value="true">
              {{ t('system.devTool.codegen.batchListYes') }}
            </el-radio>
            <el-radio :value="false">
              {{ t('system.devTool.codegen.batchListNo') }}
            </el-radio>
            <el-radio :value="null">
              {{ t('system.devTool.codegen.batchKeep') }}
            </el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item :label="t('system.devTool.codegen.batchQuery')">
          <el-radio-group v-model="batchConfig.inQuery">
            <el-radio :value="true">
              {{ t('system.devTool.codegen.batchQueryYes') }}
            </el-radio>
            <el-radio :value="false">
              {{ t('system.devTool.codegen.batchQueryNo') }}
            </el-radio>
            <el-radio :value="null">
              {{ t('system.devTool.codegen.batchKeep') }}
            </el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="batchVisible = false">
          {{ t('system.devTool.codegen.cancel') }}
        </el-button>
        <el-button type="primary" @click="applyBatch">
          {{ t('system.devTool.codegen.apply') }}
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.field-step {
  width: 100%;
}
.field-stats {
  margin-left: 12px;
}
.toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 12px;
}
.toolbar-left {
  display: flex;
  gap: 8px;
}
.toolbar-right {
  display: flex;
  align-items: center;
  gap: 6px;
}
.clr-type {
  font-family: Consolas, Monaco, monospace;
  font-size: 13px;
  color: var(--el-text-color-regular);
}
.ts-tag {
  margin-left: 6px;
  font-family: Consolas, Monaco, monospace;
}
.wide-select {
  width: 100%;
}
.qtip {
  font-size: 14px;
  color: var(--el-text-color-secondary);
  cursor: help;
}
</style>
