<script setup lang="ts">
import type { FileAssetItem } from '@/components/upload/FileUpload.vue'
import { reactive, ref } from 'vue'
import ImportDialog from '@/components/import/ImportDialog.vue'
import DialogUpload from '@/components/upload/DialogUpload.vue'
import FileUpload from '@/components/upload/FileUpload.vue'
import ImageUpload from '@/components/upload/ImageUpload.vue'

// --- 上传数据（按形态分列：单图 / 图片图集 / 附件文件 / 弹窗拖拽 / 导入） ---
interface DemoUploadState {
  image: string | null
}

const uploadState = reactive<DemoUploadState>({
  image: '',
})

const pictureList = ref<FileAssetItem[]>([])
const attachList = ref<FileAssetItem[]>([])
// DialogUpload 回显（v-model 双向绑定：确定后一次性回显，取消不污染）
const dialogList = ref<FileAssetItem[]>([])
const importVisible = ref(false)
</script>

<template>
  <div class="component-group">
    <!-- 第一行：三种直出形态等高对齐 -->
    <el-row :gutter="20">
      <el-col :span="8">
        <el-card shadow="hover" header="ImageUpload (单图)">
          <div class="demo-body">
            <ImageUpload v-model="uploadState.image" action="/api/admin/system/uploads" />
          </div>
          <div class="value-display text-ellipsis">
            URL: {{ uploadState.image || '(未上传)' }}
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" header="FileUpload · picture-card (图片图集)">
          <div class="demo-body">
            <FileUpload
              v-model="pictureList"
              list-type="picture-card"
              action="/api/admin/system/uploads"
              :limit="5"
              accept="jpg,jpeg,png,gif,bmp,webp"
              drag
            />
          </div>
          <div class="value-display text-ellipsis">
            约定：仅图片；已回显 {{ pictureList.length }} 个
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" header="FileUpload · text (附件文件)">
          <div class="demo-body">
            <FileUpload
              v-model="attachList"
              list-type="text"
              action="/api/admin/system/uploads"
              :limit="3"
              accept="zip,rar,doc,pdf,jpg,png"
              :size="5000"
            />
          </div>
          <div class="value-display text-ellipsis">
            约定：文件类；已回显 {{ attachList.length }} 个
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 第二行：弹窗拖拽 + 导入 -->
    <el-row :gutter="20" class="mt-20">
      <el-col :span="12">
        <el-card shadow="hover" header="DialogUpload (按钮→弹窗内拖拽)">
          <div class="demo-body">
            <DialogUpload
              v-model="dialogList"
              action="/api/admin/system/uploads"
              :limit="8"
              accept="zip,rar,doc,pdf,jpg,png"
              :size="5000"
              dialog-title="上传附件"
              button-text="选择并上传"
            />
          </div>
          <div class="value-display text-ellipsis">
            已回显 {{ dialogList.length }} 个；取消不污染外部值
          </div>
        </el-card>
      </el-col>
      <el-col :span="12">
        <el-card shadow="hover" header="ImportDialog (导入弹窗)">
          <div class="demo-body">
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
          </div>
          <div class="value-display">
            模板 + 校验 + 结果反馈（与上传分离）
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

// 第一行三卡等高：内容区统一最小高度，value-display 位置底部对齐
.demo-body {
  min-height: 200px;
  display: flex;
  align-items: flex-start;
}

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
