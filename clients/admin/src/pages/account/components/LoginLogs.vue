<script setup lang="ts">
import { useI18n } from 'vue-i18n'

/**
 * LoginLogs —— 登录记录表格 + 分页（个人资料「登录记录」Tab 内容）
 *
 * 纯展示组件：列表/加载/分页数据均由父组件提供（父需复用首条用于左侧概览摘要），
 * 此处仅负责渲染与分页事件上抛，不发起请求。
 */
interface LoginLogRow {
  loginTime?: string
  ip?: string
  userAgent?: string
  /** 浏览器（从 User-Agent 解析，旧记录为空） */
  browser?: string
  /** 操作系统（从 User-Agent 解析，旧记录为空） */
  operatingSystem?: string
  isSuccess?: boolean
  failReason?: string
}

interface LoginLogsProps {
  /** 登录记录行（父组件已加载） */
  rows: LoginLogRow[]
  /** 是否加载中 */
  loading?: boolean
  /** 当前页码 */
  currentPage: number
  /** 每页条数 */
  pageSize: number
  /** 总条数 */
  total: number
}

defineProps<LoginLogsProps>()

const emit = defineEmits<{
  pageChange: [page: number]
  sizeChange: [size: number]
}>()

const { t } = useI18n()
</script>

<template>
  <div class="login-logs">
    <el-table v-loading="loading" :data="rows" size="default" :empty-text="t('account.profile.loginLogs.empty')">
      <el-table-column type="index" label="#" width="56" align="center" />
      <el-table-column prop="loginTime" :label="t('account.profile.loginLogs.colLoginTime')" min-width="170" />
      <el-table-column prop="ip" :label="t('account.profile.loginLogs.colIp')" width="140" />
      <el-table-column prop="browser" :label="t('account.profile.loginLogs.colBrowser')" width="130" align="center">
        <template #default="scope">
          {{ scope.row.browser || '-' }}
        </template>
      </el-table-column>
      <el-table-column prop="operatingSystem" :label="t('account.profile.loginLogs.colOs')" width="120" align="center">
        <template #default="scope">
          {{ scope.row.operatingSystem || '-' }}
        </template>
      </el-table-column>
      <el-table-column :label="t('account.profile.loginLogs.colResult')" width="90" align="center">
        <template #default="scope">
          <!-- 单一 el-tag 动态 type：避免 v-if/v-else 双分支切换造成瞬时并存帧导致行高抖动 -->
          <el-tag
            size="small"
            :type="scope.row.isSuccess ? 'success' : 'danger'"
            effect="light"
          >
            {{ scope.row.isSuccess ? t('account.profile.loginLogs.success') : t('account.profile.loginLogs.fail') }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="failReason" :label="t('account.profile.loginLogs.colFailReason')" min-width="140" show-overflow-tooltip />
    </el-table>

    <div class="pager">
      <el-pagination
        :current-page="currentPage"
        :page-size="pageSize"
        :total="total"
        :page-sizes="[10, 20, 50]"
        layout="total, sizes, prev, pager, next"
        background
        @current-change="(page: number) => emit('pageChange', page)"
        @size-change="(size: number) => emit('sizeChange', size)"
      />
    </div>
  </div>
</template>

<style scoped lang="scss">
.pager {
  display: flex;
  justify-content: flex-end;
  margin-top: 16px;
}
</style>
