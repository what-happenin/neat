<template>
    <div class="mainbody">
        <location-bar :data="[{ title: '教学管理' }, { title: '课程资源管理' }]"></location-bar>

        <toolbar-box style="margin-bottom: 0px;">
            <template #default>
                <div class="lc-toolbar">
                    <div class="filters-row">
                        <el-input class="w-240" placeholder="资源名称/内容" v-model="datas.keyword" @clear="initData"
                            @keyup.enter.native="initData" clearable />
                        <el-select class="w-200" v-model="datas.searchCourseId" placeholder="所属课程" clearable filterable @change="initData">
                            <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
                        </el-select>
                        <el-select class="w-160" v-model="datas.searchResourceType" placeholder="资源类型" clearable
                            @change="initData">
                            <el-option v-for="opt in resourceTypeOptions" :key="opt.value" :label="opt.label"
                                :value="opt.value" />
                        </el-select>
                        <el-select class="w-160" v-model="datas.searchActive" placeholder="启用状态" clearable @change="initData">
                            <el-option label="启用" :value="true" />
                            <el-option label="禁用" :value="false" />
                        </el-select>
                        <el-button type="primary" icon="Search" @click="initData">搜索</el-button>
                    </div>
                    <div class="actions-row">
                        <el-button type="primary" icon="Plus" @click="openAdd">新增</el-button>
                        <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">删除</el-button>
                    </div>
                </div>
            </template>
        </toolbar-box>

        <div class="content-box">
            <el-card class="table-card">
                <el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" row-key="id" stripe
                    class="table-list" @selection-change="handleSelectionChange" @sort-change="onSortChange">
                    <el-table-column type="selection" width="45"></el-table-column>
                    <el-table-column label="序号" type="index" width="100" :index="indexMethod" />
                    <el-table-column label="资源名称" prop="name" min-width="220"
                        :show-overflow-tooltip="true">
                    </el-table-column>
                    <el-table-column label="所属课程" prop="courseNames" width="160" align="center" :show-overflow-tooltip="true">
                        <template #default="scope">
                            <el-tag v-if="scope.row.courseNames" type="primary" size="small" effect="light">{{ scope.row.courseNames }}</el-tag>
                            <span v-else>-</span>
                        </template>
                    </el-table-column>
                    <el-table-column label="资源类型" prop="resourceType" width="120">
                        <template #default="scope">
                            <el-tag :type="getResourceTypeMeta(scope.row.resourceType).tag">
                                {{ getResourceTypeMeta(scope.row.resourceType).label }}
                            </el-tag>
                        </template>
                    </el-table-column>

                    <el-table-column label="文件大小" prop="fileSize" width="120">
                        <template #default="scope">
                            {{ formatFileSize(scope.row.fileSize) }}
                        </template>
                    </el-table-column>

                    <el-table-column label="浏览量" prop="pageView" width="100" align="center"></el-table-column>

                    <el-table-column label="启用" width="80" align="center">
                        <template #default="scope">
                            <el-switch :active-value="true" :inactive-value="false" v-model="scope.row.isActive"
                                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"></el-switch>
                        </template>
                    </el-table-column>

                    <el-table-column label="排序" width="120" prop="sortOrder" :sortable="'custom'">
                        <template #default="scope">
                            <el-input-number size="small" v-model="scope.row.sortOrder"
                                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)" :min="0"
                                :max="99999999"></el-input-number>
                        </template>
                    </el-table-column>

                    <el-table-column prop="createdTime" label="创建时间" width="160" :sortable="'custom'"></el-table-column>

                    <el-table-column fixed="right" label="操作" width="120">
                        <template #default="scope">
                            <el-button size="small" icon="Edit" @click="openEdit(scope.row.id)"></el-button>
                            <el-button size="small" plain type="danger" icon="Delete"
                                @click="deleteItem(scope.row.id)"></el-button>
                        </template>
                    </el-table-column>
                </el-table>
            </el-card>

            <!-- 分页组件 -->
            <Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
                @update:pageSize="val => handleSizeChange(val)" @update:pageIndex="val => handleCurrentChange(val)" />
        </div>

        <!-- 编辑弹窗 -->
        <EditPage v-model="datas.dialogVisible" :asDialog="true" :id="datas.editId" @saved="handleSaved" />
    </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance, onMounted } from 'vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
// 全局注册的 LocationBar 直接使用，无需本地导入
import EditPage from './edit.vue'
import Pager from '@/components/table/Pager.vue'
import { usePagination, useConfirmDelete, useListHelpers, buildOrderByFromSort } from '@/composables/useListHelpers'
import { formatFileSize } from '@/utils/fileUtils'
// 资源模块内的枚举封装（仅本模块使用）
import { resourceTypeMeta, getResourceTypeMeta, resourceTypeOptions } from './data.js'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

// 通用删除确认
const { confirmDelete } = useConfirmDelete(proxy)

// 使用通用分页
const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)

// 通用列表请求工具
const { fetchPagedList } = useListHelpers(proxy.$api)

// 课程选项加载（供筛选使用，单选）
const loadCourseOptions = async () => {
    await proxy.$api.request({
        url: `/api/learning/courses/options?limit=200`,
        success(res) {
            const items = (res.data?.items) || []
            datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
        }
    })
}

// 计算序号：与分页联动
const indexMethod = (index) => {
    return (p.pageIndex - 1) * p.pageSize + index + 1
}

// 定义属性
const datas = reactive({
    loading: false,
    keyword: '',
    listData: [],
    multipleSelection: [],
    // 弹窗相关
    dialogVisible: false,
    editId: 0,
    // 筛选项
    courseOptions: [],
    searchCourseId: null, // 单选课程筛选
    searchResourceType: null, // 1=文档 2=视频 3=图片 4=音频 5=压缩包 6=代码 7=其他
    searchActive: null, // true=启用 false=禁用
    // 排序
    orderBy: 'SortOrder,-Id',
})

// 初始化数据（带筛选）
const initData = async () => {
    const baseUrl = `/api/learning/resources`
    const query = {
        keyword: datas.keyword,
        courseId: datas.searchCourseId,
        resourceType: datas.searchResourceType,
        isActive: datas.searchActive,
        orderBy: datas.orderBy,
    }
    await fetchPagedList({
        url: baseUrl,
        query,
        makeBaseParams: () => attachParams([]),
        onBefore: () => { datas.loading = true },
        onSuccess: ({ items, headers }) => {
            datas.listData = items || []
            setFromHeaders(headers && headers['x-pagination'])
        },
        onError: () => { datas.listData = [] },
        onFinally: () => { datas.loading = false }
    })
}

// 修改部分字段（JSON Patch）
const updateField = (id, path, val) => {
    proxy.$api.request({
        method: 'patch',
        url: `/api/learning/resources/${id}`,
        data: [{ op: 'replace', path, value: val }],
        loading: true,
        success () { /* 提交成功后列表已本地更新，无需刷新 */ }
    })
}

// 表头排序（Element Plus 自定义排序）
const onSortChange = ({ prop, order }) => {
    const orderBy = buildOrderByFromSort(
        { prop, order },
        {
            defaultOrderBy: 'SortOrder,-Id',
            mapField: { sortOrder: 'SortOrder', createdTime: 'CreatedTime' },
        }
    )
    datas.orderBy = orderBy || 'SortOrder,-Id'
    p.pageIndex = 1
    initData()
}

// 多选
const handleSelectionChange = (val) => {
    datas.multipleSelection = val
}

// 统一单个/批量删除
const deleteByIds = async (ids) => {
    if (!ids?.length) {
        proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
        return
    }
    await confirmDelete({
        url: `/api/learning/resources?ids=${ids.join(',')}`,
        method: 'delete',
        successMsg: '已删除成功',
        onSuccess: () => {
            tableRef.value?.clearSelection?.()
            initData()
        }
    })
}

const deleteItem = (id) => deleteByIds([id])
const deleteCheckAll = () => {
    const ids = (datas.multipleSelection || []).map(x => x.id)
    deleteByIds(ids)
}

// 分页事件
const handleSizeChange = (val) => onSizeChange(val, initData)
const handleCurrentChange = (val) => onCurrentChange(val, initData)

// 打开新增弹框
const openAdd = () => {
    datas.editId = 0
    datas.dialogVisible = true
}

// 打开编辑弹框
const openEdit = (id) => {
    datas.editId = id
    datas.dialogVisible = true
}

// 保存后回调（刷新列表）
const handleSaved = () => {
    initData()
}

// 执行初始化
loadCourseOptions()
initData()
</script>

<style scoped>

</style>
