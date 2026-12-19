<script lang="ts" setup>
// 任务中心 · 通用列表模板页：分段筛选 + 搜索 + 分页 + 下拉刷新 + 弹层详情
// 数据写死见 data.ts，不对接后端；后续业务列表页可直接套本页骨架
import type { ITask, TaskFilter } from './data'
import { filterTabs, TASK_PAGE_SIZE, tasks, taskStatusLabel } from './data'

definePage({
  style: {
    navigationBarTitleText: '任务中心',
    enablePullDownRefresh: true,
    backgroundTextStyle: 'dark',
  },
})

const activeFilter = ref<TaskFilter>('all')
const keyword = ref('')
const list = ref<ITask[]>([])
const page = ref(1)

/** 按分段 + 搜索词过滤后的全量（内存过滤，写死演示） */
const filteredAll = computed(() => {
  const source = activeFilter.value === 'all' ? tasks : tasks.filter(t => t.status === activeFilter.value)
  const kv = keyword.value.trim().toLowerCase()
  if (!kv)
    return source
  return source.filter(t => t.name.toLowerCase().includes(kv) || t.code.toLowerCase().includes(kv))
})

const finished = computed(() => list.value.length >= filteredAll.value.length)

/** 各分段数量（角标用） */
const countOf = (key: TaskFilter) => (key === 'all' ? tasks.length : tasks.filter(t => t.status === key).length)

/** 分段下的当前加载列表 */
const pageList = computed(() => list.value)

function load(reset = false) {
  if (reset) {
    page.value = 1
    list.value = []
  }
  const slice = filteredAll.value.slice(0, page.value * TASK_PAGE_SIZE)
  list.value = slice
  if (list.value.length < filteredAll.value.length)
    page.value += 1
}

onLoad(() => load())

function switchFilter(key: TaskFilter) {
  activeFilter.value = key
  load(true)
}

function onSearchInput() {
  // 搜索词变化立即重置回第一页（内存过滤演示）
  load(true)
}

function onReachBottom() {
  if (!finished.value)
    load()
}

function onPullDownRefresh() {
  load(true)
  setTimeout(() => {
    uni.stopPullDownRefresh()
    uni.showToast({ title: '已刷新', icon: 'none' })
  }, 400)
}

// ---- 详情弹层 ----
const showDetail = ref(false)
const current = ref<ITask | null>(null)

function openDetail(task: ITask) {
  current.value = task
  showDetail.value = true
}
</script>

<template>
  <view class="task-page">
    <!-- 分段筛选 -->
    <view class="task-seg">
      <view
        v-for="tab in filterTabs"
        :key="tab.key"
        class="task-seg-item"
        :class="{ 'is-active': activeFilter === tab.key }"
        @click="switchFilter(tab.key)"
      >
        {{ tab.label }}
        <text class="task-seg-count">{{ countOf(tab.key) }}</text>
      </view>
    </view>

    <!-- 搜索 -->
    <view class="task-search">
      <wd-search
        v-model="keyword"
        placeholder="搜索任务名 / 编号"
        input-align="left"
        bg-color="#f7f8fa"
        border-radius="12px"
        @input="onSearchInput"
      />
    </view>

    <!-- 列表 -->
    <view class="task-list">
      <view
        v-for="item in pageList"
        :key="item.id"
        class="task-card"
        @click="openDetail(item)"
      >
        <view class="task-title">
          <text class="task-name">{{ item.name }}</text>
          <text class="task-status" :class="`is-${item.status}`">
            {{ taskStatusLabel[item.status] }}
          </text>
        </view>
        <view class="task-code">
          {{ item.code }}
        </view>
        <view class="task-meta">
          <text>{{ item.owner }}</text>
          <text class="task-time">{{ item.createTime }}</text>
        </view>
      </view>

      <view v-if="pageList.length === 0" class="task-empty">
        <PageEmpty
          title="没有匹配的任务"
          description="试试切换筛选或更换搜索词"
        />
      </view>

      <view v-else class="task-more">
        <text v-if="finished">— 没有更多任务 —</text>
        <text v-else>加载中…</text>
      </view>
    </view>

    <!-- 详情弹层 -->
    <wd-popup
      v-model="showDetail"
      position="bottom"
      round
      safe-area-inset-bottom
      custom-style="padding: 40rpx 40rpx 24rpx;"
    >
      <template v-if="current">
        <view class="task-detail-title">
          {{ current.name }}
          <text class="task-detail-status" :class="`is-${current.status}`">
            {{ taskStatusLabel[current.status] }}
          </text>
        </view>
        <view class="task-detail-code">
          编号：{{ current.code }}
        </view>

        <view class="task-detail-block">
          <view class="task-detail-label">
            任务描述
          </view>
          <view class="task-detail-text">
            {{ current.description }}
          </view>
        </view>

        <view class="task-detail-block">
          <view class="task-detail-label">
            基础信息
          </view>
          <view class="task-detail-text">
            负责人：{{ current.owner }}｜创建：{{ current.createTime }}
          </view>
        </view>

        <view class="task-detail-block">
          <view class="task-detail-label">
            执行记录
          </view>
          <view
            v-for="(rec, i) in current.records"
            :key="i"
            class="task-record"
          >
            <view class="task-record-line">
              <text class="task-detail-status sm" :class="`is-${rec.status}`">
                {{ taskStatusLabel[rec.status] }}
              </text>
              <text class="task-record-time">{{ rec.time }}</text>
            </view>
            <view class="task-record-result">
              {{ rec.result }}
            </view>
          </view>
        </view>
      </template>
    </wd-popup>
  </view>
</template>

<style lang="scss" scoped>
.task-page {
  min-height: 100%;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

/* 分段 */
.task-seg {
  position: sticky;
  top: 0;
  z-index: 10;
  display: flex;
  background-color: var(--t-bg-card, #fff);

  .task-seg-item {
    flex: 1;
    padding: 26rpx 0;
    font-size: 28rpx;
    color: var(--t-text-sub, #666);
    text-align: center;
    transition: color 0.2s;

    &.is-active {
      font-weight: 600;
      color: var(--t-brand, #1c1c1c);

      &::after {
        content: '';
        display: block;
        width: 48rpx;
        height: 6rpx;
        margin: 10rpx auto 0;
        border-radius: 6rpx;
        background-color: var(--t-brand, #1c1c1c);
      }
    }
  }

  .task-seg-count {
    margin-left: 4rpx;
    font-size: 20rpx;
    color: var(--t-text-light, #c0c4cc);
  }
}

.task-search {
  padding: 20rpx 24rpx 4rpx;
}

/* 列表 */
.task-list {
  padding: 20rpx 24rpx;

  .task-card {
    margin-bottom: 20rpx;
    border-radius: 20rpx;
    padding: 28rpx;
    background-color: var(--t-bg-card, #fff);
    box-shadow: var(--t-shadow-card, 0 4rpx 16rpx rgb(0 0 0 / 4%));
  }

  .task-title {
    display: flex;
    align-items: center;
  }

  .task-name {
    flex: 1;
    font-size: 30rpx;
    font-weight: 500;
    color: var(--t-text-main, #1c1c1c);
  }

  .task-status,
  .task-detail-status {
    flex-shrink: 0;
    padding: 2rpx 12rpx;
    border-radius: 6rpx;
    font-size: 20rpx;

    &.sm {
      margin-right: 12rpx;
    }

    &.is-pending {
      background-color: var(--t-bg-fill, #f4f4f5);
      color: var(--t-info, #909399);
    }

    &.is-running {
      background-color: var(--t-bg-fill, #fdf6ec);
      color: var(--t-warning, #e6a23c);
    }

    &.is-success {
      background-color: var(--t-bg-fill, #f0f9eb);
      color: var(--t-success, #67c23a);
    }

    &.is-failed {
      background-color: var(--t-bg-fill, #fef0f0);
      color: var(--t-danger, #f56c6c);
    }
  }

  .task-code {
    margin-top: 10rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .task-meta {
    margin-top: 12rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .task-time {
    margin-left: 24rpx;
  }

  .task-more {
    padding: 24rpx 0 8rpx;
    font-size: 24rpx;
    color: var(--t-text-light, #c0c4cc);
    text-align: center;
  }

  .task-empty {
    margin-top: 80rpx;
  }
}

/* 详情弹层 */
.task-detail-title {
  display: flex;
  align-items: center;
  font-size: 34rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
}

.task-detail-status {
  margin-left: 12rpx;
}

.task-detail-code {
  margin-top: 10rpx;
  font-size: 22rpx;
  color: var(--t-text-aux, #999);
}

.task-detail-block {
  margin-top: 28rpx;

  .task-detail-label {
    margin-bottom: 10rpx;
    font-size: 26rpx;
    font-weight: 500;
    color: var(--t-text-sub, #666);
  }

  .task-detail-text {
    font-size: 26rpx;
    line-height: 1.7;
    color: var(--t-text-main, #333);
  }
}

.task-record {
  margin-top: 16rpx;

  .task-record-line {
    display: flex;
    align-items: center;
  }

  .task-record-time {
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .task-record-result {
    margin-top: 6rpx;
    font-size: 24rpx;
    color: var(--t-text-main, #333);
  }
}
</style>
