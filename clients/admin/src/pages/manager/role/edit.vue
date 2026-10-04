<script setup>
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, nextTick, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { ManagerRoleApi } from '@/api/generated/system'
import PageForm from '@/components/layout/PageForm.vue'

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 },
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
// 获取全局属性
const { proxy } = getCurrentInstance()
const { t } = useI18n()
const managerRoleApi = createApi(ManagerRoleApi)
const editFormRef = ref(null)
const activeTab = ref('info')

// 工厂方法：创建默认实体模型
function createDefaultModel(id = 0) {
  return {
    id,
    name: '',
    title: '',
    sortOrder: 100,
    isActive: true,
    description: '',
    isSystem: 0,
  }
}

// 定义页面属性
const datas = reactive({
  loading: false,
  model: createDefaultModel(props.id),
  rules: computed(() => ({
    name: [{ required: true, message: t('manager.role.tips.inputName'), trigger: 'blur' }],
    title: [{ required: true, message: t('manager.role.tips.inputDisplayName'), trigger: 'blur' }],
  })),
})

const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const dialogTitle = computed(() => datas.model.id > 0 ? t('manager.role.editTitle') : t('manager.role.title'))

// Watch for dialog open to init data
watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    activeTab.value = 'info'
    datas.model = createDefaultModel(nid || 0)
    await initData()
  }
})

// 初始化
async function initData() {
  if (datas.model.id > 0) {
    datas.loading = true
    try {
      const res = await managerRoleApi.apiAdminManagerManagerRolesIdGet(datas.model.id).then(res => res.data)
      Object.assign(datas.model, res)
    }
    finally {
      datas.loading = false
    }
  }
}

function closeDialog() {
  dialogVisible.value = false
  emits('closed')
}

function handleClosed() {
  emits('closed')
}

// 提交表单
async function submitForm() {
  if (!editFormRef.value)
    return

  const valid = await editFormRef.value.validate().catch(() => false)
  if (!valid)
    return

  datas.loading = true
  try {
    if (datas.model.id > 0) {
      await managerRoleApi.apiAdminManagerManagerRolesIdPut(datas.model.id, datas.model)
      proxy.$message.success(t('manager.role.tips.saveSuccess'))
    }
    else {
      await managerRoleApi.apiAdminManagerManagerRolesPost(datas.model)
      proxy.$message.success(t('manager.role.tips.addSuccess'))
    }
    emits('saved')
    nextTick(() => {
      closeDialog()
    })
  }
  catch (e) {
    // Error handled by global interceptor
  }
  finally {
    datas.loading = false
  }
}

onMounted(async () => {
  if (!props.asDialog) {
    await initData()
  }
})
</script>

<template>
  <div class="dialog-box">
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      width="760px"
      top="15vh"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <PageForm pure>
        <el-form ref="editFormRef" :model="datas.model" :rules="datas.rules" label-width="150px" @submit.prevent>
          <el-tabs v-model="activeTab" class="pure-tabs">
            <el-tab-pane :label="$t('manager.role.basicInfo')" name="info">
              <div class="tab-content">
                <div class="form-wrapper" style="width:100%">
                  <el-row :gutter="20">
                    <el-col :span="12">
                      <el-form-item prop="name">
                        <template #label>
                          <span class="label-help">
                            <span>{{ $t('manager.role.name') }}</span>
                            <el-tooltip placement="top" effect="dark" :content="$t('manager.role.namePlaceholder')">
                              <el-icon class="qtip"><QuestionFilled /></el-icon>
                            </el-tooltip>
                          </span>
                        </template>
                        <el-input v-model="datas.model.name" :placeholder="$t('manager.role.namePlaceholder')" :disabled="datas.model.isSystem === 1" />
                      </el-form-item>
                    </el-col>
                    <el-col :span="12">
                      <el-form-item prop="title" :label="$t('manager.role.displayName')">
                        <el-input v-model="datas.model.title" :placeholder="$t('manager.role.displayNamePlaceholder')" :disabled="datas.model.isSystem === 1" />
                      </el-form-item>
                    </el-col>
                  </el-row>

                  <el-row :gutter="20">
                    <el-col :span="12">
                      <el-form-item prop="isActive" :label="$t('manager.role.isActive')">
                        <el-switch v-model="datas.model.isActive" />
                      </el-form-item>
                    </el-col>
                    <el-col :span="12">
                      <el-form-item prop="sortOrder" :label="$t('manager.role.sortOrder')">
                        <el-input-number
                          v-model="datas.model.sortOrder"
                          :min="0"
                          :max="9999"
                          :step="1"
                          :precision="0"
                          style="width: 100%"
                        />
                      </el-form-item>
                    </el-col>
                  </el-row>

                  <el-form-item prop="description" :label="$t('manager.role.description')">
                    <el-input v-model="datas.model.description" type="textarea" :rows="3" :placeholder="$t('manager.role.descriptionPlaceholder')" />
                  </el-form-item>
                </div>
              </div>
            </el-tab-pane>
          </el-tabs>
        </el-form>
      </PageForm>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="closeDialog">
            {{ $t('common.cancel') }}
          </el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            {{ $t('common.save') }}
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;
</style>
