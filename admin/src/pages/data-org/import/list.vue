<template>
    <div class="main-container">
        <!-- 头部 -->
        <div class="page-header">
            <h3>导入任务</h3>
            <div class="actions">
                <el-button type="primary" icon="Plus" @click="handleCreate">新建导入任务</el-button>
            </div>
        </div>
        
        <!-- 筛选栏 -->
        <div class="search-bar">
            <el-form :inline="true" :model="searchParam">
                <el-form-item label="关键词">
                    <el-input v-model="searchParam.keyword" placeholder="搜索任务..." clearable />
                </el-form-item>
                <el-form-item>
                    <el-button type="primary" @click="loadData">查询</el-button>
                </el-form-item>
            </el-form>
        </div>

        <!-- 列表 -->
        <div class="page-content">
             <el-table :data="list" v-loading="loading" border stripe>
                <el-table-column prop="id" label="ID" width="80" align="center" />
                <el-table-column prop="jobCategory" label="任务类型" width="120" />
                <el-table-column prop="status" label="状态" width="100">
                     <template #default="{ row }">
                         <el-tag>{{ row.status }}</el-tag>
                     </template>
                </el-table-column>
                <el-table-column prop="total" label="总数" width="100" />
                <el-table-column prop="progress" label="进度" width="100">
                    <template #default="{ row }">
                        <el-progress :percentage="row.progress" />
                    </template>
                </el-table-column>
                <el-table-column prop="createdTime" label="创建时间" width="180" />
                <el-table-column label="操作" width="180" fixed="right">
                    <template #default="{ row }">
                        <el-button link type="primary" size="small">查看</el-button>
                        <el-button link type="danger" size="small">删除</el-button>
                    </template>
                </el-table-column>
            </el-table>
             <div class="pagination">
                <el-pagination
                    v-model:current-page="pageParam.pageIndex"
                    v-model:page-size="pageParam.pageSize"
                    :total="total"
                    layout="total, prev, pager, next"
                    @current-change="loadData"
                />
            </div>
        </div>
    </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'

const loading = ref(false)
const list = ref([])
const total = ref(0)
const searchParam = reactive({
    keyword: ''
})
const pageParam = reactive({
    pageIndex: 1,
    pageSize: 20
})

const loadData = async () => {
    loading.value = true
    // 模拟数据
    setTimeout(() => {
        list.value = [
            { id: 1, jobCategory: '智能导入', status: 'Pending', total: 100, progress: 0, createdTime: '2025-01-01 12:00:00' }
        ]
        total.value = 1
        loading.value = false
    }, 500)
}

const handleCreate = () => {
    // TODO: 打开上传/创建对话框
    console.log('Create task')
}

onMounted(() => {
    loadData()
})
</script>
