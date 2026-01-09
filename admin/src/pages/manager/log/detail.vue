<template>
    <el-dialog top="5vh" v-model="visible" title="日志详情" width="1280px" append-to-body destroy-on-close>
        <div v-if="currentLog" class="detail-container">
            <el-tabs v-model="activeTab" type="border-card">
                <!-- 基本信息 Tab -->
                <el-tab-pane label="基本信息" name="basic">
                    <el-descriptions :column="2" border>
                        <el-descriptions-item label="操作用户" label-class-name="w-100">{{ currentLog.userName }}</el-descriptions-item>
                        <el-descriptions-item label="IP地址" label-class-name="w-100">{{ currentLog.ip }}</el-descriptions-item>
                        <el-descriptions-item label="控制器">{{ currentLog.controllerName || '-' }}</el-descriptions-item>
                        <el-descriptions-item label="动作">{{ currentLog.actionName || '-' }}</el-descriptions-item>
                        <el-descriptions-item label="请求方式">
                            <el-tag size="small">{{ currentLog.method }}</el-tag>
                        </el-descriptions-item>
                        <el-descriptions-item label="状态码">
                            <el-tag :type="currentLog.statusCode >= 400 ? 'danger' : 'success'">{{ currentLog.statusCode }}</el-tag>
                        </el-descriptions-item>
                        <el-descriptions-item label="耗时">
                            <span :style="{color: currentLog.duration > 1000 ? 'orange' : 'inherit'}">{{ currentLog.duration }}ms</span>
                        </el-descriptions-item>
                        <el-descriptions-item label="操作时间">{{ currentLog.createdTime }}</el-descriptions-item>
                        <el-descriptions-item label="操作系统">{{ currentLog.osInfo || '-' }}</el-descriptions-item>
                        <el-descriptions-item label="浏览器">{{ currentLog.browserInfo || '-' }}</el-descriptions-item>

                        <el-descriptions-item label="请求地址" :span="2">
                            {{ currentLog.path }}
                        </el-descriptions-item>
                        <el-descriptions-item label="URL参数" :span="2">
                            <div style="word-break: break-all;">{{ currentLog.query || '-' }}</div>
                        </el-descriptions-item>

                        <el-descriptions-item label="请求头">
                            <div v-if="parsedHeaders.length > 0" class="headers-box">
                                <div v-for="(item, index) in parsedHeaders" :key="index" class="header-row">
                                    <span class="header-key">{{ item.key }}</span>
                                    <span class="header-val">{{ item.value }}</span>
                                </div>
                            </div>
                            <div v-else style="word-break: break-all;">
                                {{ currentLog.requestHeaders || '-' }}
                            </div>
                        </el-descriptions-item>
                    </el-descriptions>
                </el-tab-pane>

                <!-- 请求/响应信息 Tab -->
                <el-tab-pane label="请求/响应信息" name="req_res">
                    <el-descriptions :column="1" border direction="vertical">
                        
                        
                        <el-descriptions-item label="请求Body">
                             <div class="json-wrapper">
                                <div class="json-tools">
                                    <el-button link type="primary" size="small" icon="FullScreen" @click="openFull('请求Body', currentLog.body)">全屏查看</el-button>
                                </div>
                                <div class="json-scroll">
                                    <json-viewer :value="parseJson(currentLog.body)" copyable boxed sort :expanded="false" :expand-depth="3"></json-viewer>
                                </div>
                            </div>
                        </el-descriptions-item>

                        <el-descriptions-item label="响应Body">
                             <div class="json-wrapper">
                                <div class="json-tools">
                                    <el-button link type="primary" size="small" icon="FullScreen" @click="openFull('响应Body', currentLog.responseBody)">全屏查看</el-button>
                                </div>
                                <div class="json-scroll">
                                    <json-viewer :value="parseJson(currentLog.responseBody)" copyable boxed sort :expanded="false" :expand-depth="3"></json-viewer>
                                </div>
                            </div>
                        </el-descriptions-item>
                    </el-descriptions>
                </el-tab-pane>

                <!-- 异常信息 Tab -->
                <el-tab-pane label="异常信息" name="error">
                     <div v-if="currentLog.errorMessage" class="error-box">
                        <pre>{{ currentLog.errorMessage }}</pre>
                    </div>
                    <el-empty v-else description="无异常信息"></el-empty>
                </el-tab-pane>
            </el-tabs>
        </div>
        <div v-else v-loading="loading" style="height: 200px;"></div>
    </el-dialog>

    <!-- 全屏查看 JSON 的弹窗 -->
    <el-dialog v-model="fullVisible" :title="fullTitle" fullscreen append-to-body destroy-on-close>
        <div class="full-json-box">
            <json-viewer :value="fullData" copyable boxed sort expanded :expand-depth="3"></json-viewer>
        </div>
    </el-dialog>
</template>

<script setup>
import { ref, getCurrentInstance, computed } from 'vue'

const { proxy } = getCurrentInstance()
const visible = ref(false)
const currentLog = ref(null)
const loading = ref(false)
const activeTab = ref('basic')

// 全屏查看相关状态
const fullVisible = ref(false)
const fullTitle = ref('')
const fullData = ref({})

const open = (id) => {
    visible.value = true
    currentLog.value = null
    loading.value = true
    activeTab.value = 'basic' // 重置为第一个tab
    
    proxy.$api.request({
        url: `/admin/manager/log/${id}`,
        method: 'get',
        success(res) {
            currentLog.value = res.data
            // 如果有异常信息，自动切换到异常Tab (可选，暂不开启，由用户自己切换)
            loading.value = false
        },
        error() {
            loading.value = false
        }
    })
}

// 打开全屏查看
const openFull = (title, jsonStr) => {
    fullTitle.value = title
    fullData.value = parseJson(jsonStr)
    fullVisible.value = true
}

// 解析JSON对象给viewer使用
// 增加对已经是对象的处理，以及双重序列化字符串的尝试解析
const parseJson = (jsonStr) => {
    if (!jsonStr) return {}
    if (typeof jsonStr === 'object') return jsonStr // 已经是对象直接返回
    
    try {
        const obj = JSON.parse(jsonStr)
        // 尝试检查是否是双重序列化的字符串 (例如: "{\"a\":1}")
        if (typeof obj === 'string') {
            try {
                return JSON.parse(obj)
            } catch (e) {
                return obj // 解析失败则返回第一层解析的字符串
            }
        }
        return obj
    } catch (e) {
        // 如果不是json，返回对象包裹内容，确保 viewer 能显示内容而不是报错
        return { content: jsonStr } 
    }
}

// 格式化请求头
const parsedHeaders = computed(() => {
    if (!currentLog.value || !currentLog.value.requestHeaders) return []
    const headers = currentLog.value.requestHeaders
    
    // 如果是对象直接转换
    if (typeof headers === 'object') {
        return Object.entries(headers).map(([key, value]) => ({ key, value }))
    }

    // 尝试 JSON 解析
    try {
        const obj = JSON.parse(headers)
        if (typeof obj === 'object' && obj !== null) {
            return Object.entries(obj).map(([key, value]) => ({ key, value }))
        }
    } catch (e) {
        // ignore
    }

    // 尝试按行解析 (Raw String)
    if (typeof headers === 'string') {
        return headers.split('\n')
            .map(line => {
                const idx = line.indexOf(':')
                if (idx > -1) {
                    return {
                        key: line.substring(0, idx).trim(),
                        value: line.substring(idx + 1).trim()
                    }
                }
                return null
            })
            .filter(item => item !== null)
    }
    
    return []
})

defineExpose({
    open
})
</script>

<style scoped>
:deep(.w-100) { width: 100px; }

/* JSON 查看器容器样式 */
.json-wrapper {
    position: relative;
    border: 1px solid #dcdfe6;
    border-radius: 4px;
}
.json-tools {
    position: absolute;
    top: 10px;
    right: 84px;
    z-index: 10;
    display: none;
}
.json-scroll {
    max-height: 580px; /* 限制最大高度 */
    overflow-y: auto;
    padding: 5px;
}

/* 请求头列表样式 */
.headers-box {
    max-height: 560px;
    overflow-y: auto;
}
.header-row {
    display: flex;
    border-bottom: 1px solid #eee;
    padding: 4px 0;
}
.header-row:last-child {
    border-bottom: none;
}
.header-key {
    font-weight: bold;
    color: #606266;
    margin-right: 10px;
    min-width: 120px;
    word-break: break-all;
}
.header-val {
    color: #333;
    word-break: break-all;
    flex: 1;
}

/* 全屏弹窗内容样式 */
.full-json-box {
    padding: 20px;
}

/* 详情容器 */
.detail-container {
    min-height: 600px;
    max-height: 1020px;
}
:deep(.el-tabs__content) {
    height: calc(100% - 40px);
    overflow-y: auto;
}
:deep(.el-tabs--border-card) {
    height: 100%;
}
.error-box pre {
    white-space: pre-wrap;
    word-break: break-all;
    color: #f56c6c;
    font-family: Consolas, Monaco, monospace;
    background: #fff0f0;
    padding: 10px;
    border-radius: 4px;
}
</style>