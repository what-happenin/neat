<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { StorageConfig } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { ConfigApi } from '@/api/generated/system'

/** 上传设置配置子表单：文件类型/大小/尺寸/缩略图/水印（存储介质由服务器静态配置决定，不在此设置） */
defineOptions({ name: 'StorageForm' })

const configApi = createApi(ConfigApi)
const formRef = ref<FormInstance | null>(null)

const rules: FormRules = {
  filePath: [{ required: true, message: '请填写上传目录名', trigger: 'blur' }],
  fileExtension: [{ required: true, message: '请填写文件上传类型', trigger: 'blur' }],
}

const model = reactive<Partial<StorageConfig>>({
  fileSave: 2,
  fileRemote: 0,
  watermarkType: 0,
})

async function load() {
  const res = await configApi.apiAdminSystemConfigStorageGet()
  const data = (res.data as unknown as StorageConfig) || {}
  Object.assign(model, data)
}

async function save() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) {
    throw new Error('表单校验未通过')
  }
  const {
    filePath,
    fileSave,
    fileRemote,
    fileExtension,
    videoExtension,
    attachSize,
    videoSize,
    imgSize,
    imgMaxHeight,
    imgMaxWidth,
    thumbnailHeight,
    thumbnailWidth,
    thumbnailMode,
    watermarkType,
    watermarkPosition,
    watermarkPic,
    watermarkImgQuality,
    watermarkTransparency,
    watermarkFont,
    watermarkText,
    watermarkFontSize,
  } = model
  const payload = {
    filePath,
    fileSave,
    fileRemote,
    fileExtension,
    videoExtension,
    attachSize,
    videoSize,
    imgSize,
    imgMaxHeight,
    imgMaxWidth,
    thumbnailHeight,
    thumbnailWidth,
    thumbnailMode,
    watermarkType,
    watermarkPosition,
    watermarkPic,
    watermarkImgQuality,
    watermarkTransparency,
    watermarkFont,
    watermarkText,
    watermarkFontSize,
  }
  await configApi.apiAdminSystemConfigStoragePost(payload)
}

defineExpose({ load, save })
</script>

<template>
  <el-form ref="formRef" :model="model" :rules="rules" label-width="150px">
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>上传与存储</span>
      </template>
      <el-row :gutter="16">
        <!-- 存储介质说明：由服务器静态配置决定，后台不可切换 -->
        <el-col :span="24">
          <el-alert
            type="info"
            :closable="false"
            show-icon
            title="上传文件的存储介质（本地磁盘 / 阿里云 OSS）由服务器配置 FileServer 决定，请勿在后台修改；切换介质需运维改配置并重启，且历史文件不自动迁移"
            style="margin-bottom: 8px;"
          />
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="fileSave">
            <template #label>
              <span class="label-help">
                <span>文件保存方式</span>
                <el-tooltip content="服务器上按时间组织目录的方式" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-select v-model="model.fileSave" placeholder="请选择..." style="width: 100%;">
              <el-option label="按年月日每天一个目录" :value="1" />
              <el-option label="按年月/日/存入不同目录" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>

        <el-col :xs="24" :sm="12">
          <el-form-item prop="filePath" label="上传目录名">
            <el-input v-model="model.filePath" placeholder="文件夹目录名称" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>编辑器图片</span>
                <el-tooltip content="富文本编辑器中图片的处理方式：禁止下载或自动下载到本地" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.fileRemote">
              <el-radio-button :value="0">
                禁止下载
              </el-radio-button>
              <el-radio-button :value="1">
                自动下载
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="fileExtension">
            <template #label>
              <span class="label-help">
                <span>文件上传类型</span>
                <el-tooltip content="允许上传的文件扩展名，逗号分隔（如 jpg,png）" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.fileExtension" placeholder="以英文逗号分隔开,如:“jpg,png”" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="videoExtension">
            <template #label>
              <span class="label-help">
                <span>视频上传类型</span>
                <el-tooltip content="允许上传的视频扩展名，逗号分隔（如 mp4,flv）" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.videoExtension" placeholder="以英文逗号分隔开,如:“mp4,flv”" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="attachSize">
            <template #label>
              <span class="label-help">
                <span>附件上传大小</span>
                <el-tooltip content="单个附件体积上限，0 表示不限制" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.attachSize" placeholder="单位KB，0不限制">
              <template #append>
                KB
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="videoSize">
            <template #label>
              <span class="label-help">
                <span>视频上传大小</span>
                <el-tooltip content="单个视频体积上限，0 表示不限制" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.videoSize" placeholder="单位KB，0不限制">
              <template #append>
                KB
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="imgSize">
            <template #label>
              <span class="label-help">
                <span>图片上传大小</span>
                <el-tooltip content="单张图片体积上限，0 表示不限制" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.imgSize" placeholder="单位KB，0不限制">
              <template #append>
                KB
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <!-- 组合尺寸输入独占一行 -->
        <el-col :span="24">
          <el-form-item label="图片最大尺寸">
            <el-col :span="11">
              <el-form-item prop="imgMaxHeight">
                <el-input v-model="model.imgMaxHeight" style="width:100%;" placeholder="高度">
                  <template #append>
                    高/px
                  </template>
                </el-input>
              </el-form-item>
            </el-col>
            <el-col class="line" :span="2">
              *
            </el-col>
            <el-col :span="11">
              <el-form-item prop="imgMaxWidth">
                <el-input v-model="model.imgMaxWidth" style="width:100%;" placeholder="宽度">
                  <template #append>
                    宽/px
                  </template>
                </el-input>
              </el-form-item>
            </el-col>
          </el-form-item>
        </el-col>
        <!-- 组合尺寸输入独占一行 -->
        <el-col :span="24">
          <el-form-item label="缩略图尺寸">
            <el-col :span="11">
              <el-form-item prop="thumbnailHeight">
                <el-input v-model="model.thumbnailHeight" style="width:100%;" placeholder="高度">
                  <template #append>
                    高/px
                  </template>
                </el-input>
              </el-form-item>
            </el-col>
            <el-col class="line" :span="2">
              *
            </el-col>
            <el-col :span="11">
              <el-form-item prop="thumbnailWidth">
                <el-input v-model="model.thumbnailWidth" style="width:100%;" placeholder="宽度">
                  <template #append>
                    宽/px
                  </template>
                </el-input>
              </el-form-item>
            </el-col>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="thumbnailMode">
            <template #label>
              <span class="label-help">
                <span>缩略图生成方式</span>
                <el-tooltip content="中心裁剪：裁掉多余边；两边补白：等比缩放并留白，图片不变形" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.thumbnailMode">
              <el-radio-button value="Cut">
                中心裁剪
              </el-radio-button>
              <el-radio-button value="HW">
                两边补白
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>

        <!-- 水印设置：types 1/2 分别配文字/图片水印，此处按需展开 -->
        <el-col :span="24">
          <el-form-item prop="watermarkType">
            <template #label>
              <span class="label-help">
                <span>图片水印类型</span>
                <el-tooltip content="上传图片自动叠加水印，可选文字或图片水印" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.watermarkType">
              <el-radio-button :value="0">
                不启用
              </el-radio-button>
              <el-radio-button :value="1">
                文字水印
              </el-radio-button>
              <el-radio-button :value="2">
                图片水印
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <el-col :span="24">
          <el-form-item v-if="model.watermarkType === 1" prop="watermarkText">
            <template #label>
              <span class="label-help">
                <span>水印文字</span>
                <el-tooltip content="叠加在图片上的水印文字内容" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.watermarkText" placeholder="文字水印的内容" />
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>
  </el-form>
</template>

<style scoped>
.label-help {
	display: inline-flex;
	align-items: center;
}
.setting-card {
	margin-bottom: 16px;
}
.setting-card :deep(.el-card__header) {
	font-weight: 600;
}
</style>
