<template>
  <div class="dialog-box">
    <el-dialog :title="dialogTitle" top="15vh" width="850px" v-model="dialogVisible" append-to-body destroy-on-close
      @closed="handleClosed">
      <form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" activeName="info" label-width="160px">
        <el-tab-pane :label="$t('common.tips')" name="info">
          <template #label>
            <span>{{ $t('setting.app.title') }}</span>
          </template>
          <div class="tab-content">
            <div class="form-wrapper" style="width:100%">
              <!-- 1. 应用名称单独一行 -->
              <el-form-item prop="name" :label="$t('setting.app.name')">
                <el-input v-model="datas.model.name" :placeholder="$t('setting.app.placeholder.inputName')" />
              </el-form-item>

              <!-- 2. AppKey 和 AppSecret 同一行，并防止自动填充 -->
              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="appKey" :label="$t('setting.app.appKey')">
                    <el-input v-model="datas.model.appKey" :placeholder="$t('setting.app.placeholder.inputAppKey')"
                      autocomplete="off" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="appSecret" :label="$t('setting.app.appSecret')">
                    <el-input v-model="datas.model.appSecret" show-password
                      :placeholder="$t('setting.app.placeholder.inputAppSecret')" autocomplete="new-password" />
                  </el-form-item>
                </el-col>
              </el-row>

              <!-- 3. 权限范围单独一行，并优化显示 -->
              <el-form-item prop="permissions" :label="$t('setting.app.permissions')">
                <el-input v-model="datas.model.permissions"
                  :placeholder="$t('setting.app.placeholder.inputPermissions')" />
              </el-form-item>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="callbackUrl" :label="$t('setting.app.callbackUrl')">
                    <el-input v-model="datas.model.callbackUrl" :placeholder="$t('common.placeholder.input')" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="rateLimitPerMinute" :label="$t('setting.app.rateLimit')">
                    <el-input-number v-model="datas.model.rateLimitPerMinute" :min="0" :max="99999999" :step="1"
                      :precision="0" :placeholder="$t('setting.app.placeholder.inputRateLimit')" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-row :gutter="20">
                <el-col :span="12">
                  <el-form-item prop="sortOrder" :label="$t('setting.app.sortOrder')">
                    <el-input-number v-model="datas.model.sortOrder" :min="0" :max="99999999" :step="1" :precision="0"
                      :placeholder="$t('setting.app.placeholder.inputSort')" />
                  </el-form-item>
                </el-col>
                <el-col :span="12">
                  <el-form-item prop="isActive" :label="$t('setting.app.isActive')">
                    <el-switch v-model="datas.model.isActive" />
                  </el-form-item>
                </el-col>
              </el-row>

              <el-form-item prop="description" :label="$t('setting.app.description')">
                <el-input type="textarea" v-model="datas.model.description"
                  :placeholder="$t('setting.app.placeholder.inputDesc')" :rows="3" />
              </el-form-item>
            </div>
          </div>
        </el-tab-pane>
      </form-box>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="closeDialog">{{ $t('common.cancel') }}</el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            {{ $t('common.confirm') }}
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance, computed, watch, onMounted } from 'vue'
import FormBox from '@/components/layout/FormBox.vue'
import { useI18n } from 'vue-i18n'
import { SettingAppApi } from '@/api/setting/app.js'

const { t } = useI18n()
const { proxy } = getCurrentInstance()
const editFormRef = ref(null)

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  asDialog: { type: Boolean, default: true },
  id: { type: Number, default: 0 }
})
const emits = defineEmits(['update:modelValue', 'saved', 'closed'])

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (val) => emits('update:modelValue', val)
})

const dialogTitle = computed(() =>
  datas.model.id > 0 ? t('setting.app.dialog.edit') : t('setting.app.dialog.add')
)

const createDefaultModel = (id = 0) => ({
  id,
  name: '',
  appKey: '',
  appSecret: '',
  permissions: '',
  callbackUrl: '',
  rateLimitPerMinute: 0,
  description: '',
  isActive: true,
  sortOrder: 100
})

const datas = reactive({
  loading: false,
  model: createDefaultModel(props.id),
  rules: {
    name: [
      { required: true, message: t('setting.app.validate.nameRequired'), trigger: 'blur' },
      { max: 200, message: t('setting.app.validate.nameMax'), trigger: 'blur' }
    ],
    appKey: [
      { required: true, message: t('setting.app.validate.appKeyRequired'), trigger: 'blur' },
      { max: 200, message: t('setting.app.validate.appKeyMax'), trigger: 'blur' }
    ],
    sortOrder: [
      { required: true, message: t('setting.app.validate.sortRequired'), trigger: 'blur' },
      { pattern: /^[+]{0,1}(\d+)$/, message: t('setting.app.validate.sortPattern'), trigger: 'blur' }
    ],
    rateLimitPerMinute: [
      { pattern: /^[+]{0,1}(\d+)$/, message: t('setting.app.validate.rateLimitPattern'), trigger: 'blur' }
    ]
  }
})

const currentId = computed(() => props.id || 0)

const initData = async () => {
  if (currentId.value) {
    datas.loading = true
    try {
      const res = await SettingAppApi.getApp(currentId.value)
      datas.model = res.data
    } finally {
      datas.loading = false
    }
  }
}

const submitForm = async () => {
  if (!editFormRef.value) return
  const valid = await editFormRef.value.form.validate().catch(() => false)
  if (!valid) return

  const payload = { ...datas.model }
  const isEdit = Boolean(currentId.value || (datas.model.id && datas.model.id > 0))
  const targetId = currentId.value || datas.model.id || 0

  datas.loading = true
  try {
    if (isEdit) {
      await SettingAppApi.updateApp(targetId, payload)
    } else {
      const res = await SettingAppApi.createApp(payload)
      datas.model = res.data
    }
    proxy.$message.success(t('common.success'))
    emits('saved', payload)
    closeDialog()
  } catch (e) {
  } finally {
    datas.loading = false
  }
}

const closeDialog = () => {
  emits('update:modelValue', false)
}

const handleClosed = () => {
  emits('closed')
}

watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    datas.model = createDefaultModel(nid || 0)
    await initData()
  }
})

onMounted(async () => {
  if (!props.asDialog) {
    await initData()
  }
})
</script>
