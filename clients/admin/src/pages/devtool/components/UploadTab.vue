<script setup lang="ts">
import type { FileAssetItem } from '@/components/upload/FileUpload.vue'
import { reactive, ref } from 'vue'
import ImportDialog from '@/components/import/ImportDialog.vue'
import FileUpload from '@/components/upload/FileUpload.vue'
import ImageUpload from '@/components/upload/ImageUpload.vue'

// --- 上传数据 ---
interface DemoUploadState {
  image: string | null
}

const uploadState = reactive<DemoUploadState>({
  image: '',
})

// FileUpload 回显（v-model 双向绑定）
const pictureList = ref<FileAssetItem[]>([])
const attachList = ref<FileAssetItem[]>([])
const importVisible = ref(false)
</script>

<template>
  <div class="component-group">
    <el-row :gutter="20">
      <el-col :span="8">
        <el-card shadow="hover" header="ImageUpload (单图上传)">
          <ImageUpload v-model="uploadState.image" action="/api/admin/system/uploads" />
          <div class="value-display">
            URL: {{ uploadState.image }}
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" header="FileUpload picture-card (图集卡片)">
          <FileUpload
            v-model="pictureList"
            list-type="picture-card"
            action="/api/admin/system/uploads"
            :limit="5"
            accept="jpg,jpeg,png,gif,bmp,webp"
            drag
          />
          <div class="value-display text-ellipsis">
            已回显 {{ pictureList.length }} 个
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" header="FileUpload text (附件列表)">
          <FileUpload
            v-model="attachList"
            list-type="text"
            action="/api/admin/system/uploads"
            :limit="3"
            accept="zip,rar,doc,pdf,jpg,png"
            :size="5000"
          />
          <div class="value-display text-ellipsis">
            已回显 {{ attachList.length }} 个
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-row :gutter="20" class="mt-20">
      <el-col :span="12">
        <el-card shadow="hover" header="ImportDialog (导入弹窗)">
          <!-- 演示假端点：import-url / template-url 接入真实报表导入时替换为实际接口 -->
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
      <el-col :span="12">
        <el-card shadow="hover" header="FileUpload drag + 失败重试">
          <FileUpload
            v-model="attachList"
            list-type="text"
            action="/api/admin/system/uploads"
            :limit="8"
            accept="zip,rar,doc,pdf,jpg,png"
            :size="5000"
            drag
          />
          <div class="value-display">
            拖拽上传；上传失败条目可点击重试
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
