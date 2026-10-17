<script setup lang="ts">
import type { UploadAlbumItem } from '@/components/upload/UploadAlbum.vue'
import { reactive, ref } from 'vue'
import ImportDialog from '@/components/import/ImportDialog.vue'
import UploadAlbum from '@/components/upload/UploadAlbum.vue'
import UploadAttach from '@/components/upload/UploadAttach.vue'
import UploadImage from '@/components/upload/UploadImage.vue'
import UploadText from '@/components/upload/UploadText.vue'

// --- 上传数据 ---
interface DemoUploadState {
  image: string | null
  textUrl: string | null
}

const uploadState = reactive<DemoUploadState>({
  image: '',
  textUrl: '',
})

// UploadAlbum 图集回显（v-model 双向绑定）
const albumList = ref<UploadAlbumItem[]>([])
const importVisible = ref(false)
</script>

<template>
  <div class="component-group">
    <el-row :gutter="20">
      <el-col :span="8">
        <el-card shadow="hover" header="UploadImage (单图上传)">
          <UploadImage v-model="uploadState.image" title="头像上传" />
          <div class="value-display">
            URL: {{ uploadState.image }}
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" header="UploadAlbum (图集上传)">
          <UploadAlbum v-model="albumList" action="/api/upload" :limit="5" />
          <div class="value-display text-ellipsis">
            已回显 {{ albumList.length }} 张
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" header="UploadText (文本框上传)">
          <UploadText v-model="uploadState.textUrl" placeholder="输入或上传文件" />
          <div class="value-display">
            URL: {{ uploadState.textUrl }}
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-row :gutter="20" class="mt-20">
      <el-col :span="12">
        <el-card shadow="hover" header="UploadAttach (附件列表)">
          <UploadAttach action="/api/upload" :limit="3" placeholder="上传附件" exts="zip,rar,doc,pdf" :size="5000" />
        </el-card>
      </el-col>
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
