<template>
    <div class="mainbody">
        <dt-location :data="[{ title: '教学管理' }, { title: '章节管理' }]"></dt-location>

        <dt-toolbar-box style="margin-bottom: 0px;">
            <template #default>
                <!-- 章节管理工具栏：上方筛选，下方操作按钮 -->
                <div class="lc-toolbar">
                    <div class="filters-row">
                        <el-input class="w-240" placeholder="输入关键字（章节名/编码/描述）" v-model="datas.keyword" @clear="initData"
                            @keyup.enter.native="initData" clearable />

                        <!-- 课程筛选（限定章节范围） -->
                        <el-select class="w-220" v-model="datas.searchCourseId" placeholder="所属课程" clearable filterable
                            @change="onCourseChanged">
                            <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
                        </el-select>

                        <!-- 父级章节筛选（仅当选择了课程后可选） -->
                        <dt-dropdown-select v-model="datas.searchParentId" :data="datas.parentList"
                            :props-options="{ label: 'name' }" placeholder="父级章节" :disabled="!datas.searchCourseId"
                            :clearable="true" @change="initData" />

                        <!-- 启用状态（结构启用Enable） -->
                        <el-select class="w-160" v-model="datas.searchEnable" placeholder="结构启用" clearable
                            @change="initData">
                            <el-option label="启用" :value="true" />
                            <el-option label="禁用" :value="false" />
                        </el-select>

                        <!-- 业务启用（章节IsActive） -->
                        <el-select class="w-160" v-model="datas.searchIsActive" placeholder="业务启用" clearable
                            @change="initData">
                            <el-option label="启用" :value="true" />
                            <el-option label="禁用" :value="false" />
                        </el-select>

                        <el-button type="primary" icon="Search" @click="initData">搜索</el-button>
                    </div>
                    <div class="actions-row">
                        <el-button type="primary" icon="Plus" @click="openAddChild(null)">新增</el-button>
                        <el-button type="danger" icon="Delete" @click="deleteCheckAll">删除</el-button>
                    </div>
                </div>
            </template>
        </dt-toolbar-box>

        <div class="content-box">
            <el-card class="table-card">
                <el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" row-key="id"
                    :default-expand-all="false" stripe
                    :tree-props="{ children: 'children', hasChildren: 'hasChildren' }" class="table-list"
                    @selection-change="handleSelectionChange">
                    <el-table-column type="selection" width="45"></el-table-column>

                    <el-table-column label="章节ID" width="220">
                        <template #default="scope">
                            <span class="grey">{{ scope.row.id }}</span>
                        </template>
                    </el-table-column>

                    <el-table-column label="章节名称" min-width="200">
                        <template #default="scope">
                            <span>{{ scope.row.name }}</span>
                        </template>
                    </el-table-column>

                    <el-table-column prop="createdTime" label="创建时间" width="160"></el-table-column>

                    <el-table-column label="排序" width="120">
                        <template #default="scope">
                            <el-input-number size="small" v-model="scope.row.sortOrder"
                                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)" :min="-99999999"
                                :max="99999999"></el-input-number>
                        </template>
                    </el-table-column>

                    <el-table-column label="结构启用" width="100" align="center">
                        <template #default="scope">
                            <el-switch :active-value="true" :inactive-value="false" v-model="scope.row.enable"
                                @change="updateField(scope.row.id, '/enable', scope.row.enable)"></el-switch>
                        </template>
                    </el-table-column>

                    <el-table-column label="业务启用" width="100" align="center">
                        <template #default="scope">
                            <el-switch :active-value="true" :inactive-value="false" v-model="scope.row.isActive"
                                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"></el-switch>
                        </template>
                    </el-table-column>

                    <el-table-column fixed="right" label="操作" width="160">
                        <template #default="scope">
                            <el-button size="small" icon="Edit" @click="openEdit(scope.row.id)"></el-button>
                            <el-button size="small" icon="Plus" @click="openAddChild(scope.row.id)"></el-button>
                            <el-button size="small" type="danger" icon="Delete"
                                @click="deleteItem(scope.row.id)"></el-button>
                        </template>
                    </el-table-column>
                </el-table>
            </el-card>
        </div>

        <!-- 编辑弹框 -->
        <EditPage v-model="datas.dialogVisible" :asDialog="true" :id="datas.editId" :parentId="datas.parentId"
            :courseId="datas.searchCourseId" @saved="handleSaved" />
    </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance } from 'vue'
import DtToolbarBox from '@/components/layout/DtToolbarBox.vue'
import EditPage from './edit.vue'
import DtDropdownSelect from '@/components/control/DtDropdownSelect.vue'
import { useConfirmDelete, useListHelpers } from '@/utils/useListHelpers'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

const { confirmDelete } = useConfirmDelete(proxy)
const { fetchPagedList } = useListHelpers(proxy.$api)

// 定义属性
const datas = reactive({
    loading: false,
    keyword: '',
    listData: [],
    multipleSelection: [],
    // 弹框相关
    dialogVisible: false,
    editId: 0,
    parentId: null,
    // 筛选项
    courseOptions: [],
    searchCourseId: null,
    searchParentId: null,
    searchEnable: null,
    searchIsActive: null,
    parentList: [],
})

// 加载课程选项
const loadCourseOptions = async () => {
    await proxy.$api.request({
        url: `/learning/course/options?limit=200`,
        success (res) {
            const items = res.data?.items || []
            datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
        }
    })
}

// 加载父级章节（受课程筛选约束）
const loadParentList = async () => {
    if (!datas.searchCourseId) { datas.parentList = []; datas.searchParentId = null; return }
    await proxy.$api.request({
        url: `/learning/chapter`,
        data: { courseId: datas.searchCourseId, includeNone: false },
        success (res) { datas.parentList = res.data || [] }
    })
}

// 初始化数据（树结构）
const initData = async () => {
    const baseUrl = `/learning/chapter`
    let parentId = datas.searchParentId
    if (Array.isArray(parentId)) parentId = parentId[parentId.length - 1]
    const query = {
        keyword: datas.keyword,
        courseId: datas.searchCourseId,
        parentId,
        enable: datas.searchEnable,
        isActive: datas.searchIsActive,
        includeNone: false
    }
    await fetchPagedList({
        url: baseUrl,
        query,
        onBefore: () => { datas.loading = true },
        onSuccess: ({ items }) => { datas.listData = items || [] },
        onError: () => { datas.listData = [] },
        onFinally: () => { datas.loading = false }
    })
}

// 课程变化时，刷新父级列表与数据
const onCourseChanged = async () => {
    await loadParentList()
    await initData()
}

// 统一删除（单个/批量）
const deleteByIds = async (ids) => {
    if (!ids?.length) {
        proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
        return
    }
    await confirmDelete({
        url: `/learning/chapter?ids=${ids.join(',')}`,
        method: 'delete',
        successMsg: '已删除成功',
        onSuccess: () => {
            tableRef.value?.clearSelection?.()
            initData()
        }
    })
}

const deleteItem = (val) => deleteByIds([val])
const deleteCheckAll = () => {
    const ids = (datas.multipleSelection || []).map(x => x.id)
    deleteByIds(ids)
}

// 修改部分字段（JSON Patch）
const updateField = (id, path, val) => {
    proxy.$api.request({
        method: 'patch',
        url: `/learning/chapter/${id}`,
        data: [{ op: 'replace', path, value: val }],
        loading: true,
        success () { /* 成功后本地已更新 */ }
    })
}

const handleSelectionChange = (val) => { datas.multipleSelection = val }

// 打开编辑弹框
const openEdit = (id) => {
    datas.editId = id
    datas.parentId = null
    datas.dialogVisible = true
}
// 打开添加子章节弹框
const openAddChild = (parentId) => {
    datas.editId = 0
    datas.parentId = parentId
    datas.dialogVisible = true
}

// 保存回调（刷新列表）
const handleSaved = () => { initData() }

// 初始化
loadCourseOptions()
initData()
</script>

<style scoped></style>
