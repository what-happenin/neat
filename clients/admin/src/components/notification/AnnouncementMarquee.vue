<script setup lang="ts">
import { BellFilled, CloseBold } from '@element-plus/icons-vue'
import { toRef } from 'vue'
import { useI18n } from 'vue-i18n'
import { useAnnouncementMarquee } from '@/composables/useAnnouncementMarquee'

defineOptions({ name: 'AnnouncementMarquee' })

const props = defineProps<{
  enabled?: boolean | null
}>()

const { t } = useI18n()
const {
  items,
  activeItem,
  detailVisible,
  firstGroupRef,
  shouldRender,
  trackStyle,
  onMouseEnter,
  onMouseLeave,
  openDetail,
  closeDetail,
  closeForToday,
} = useAnnouncementMarquee(toRef(props, 'enabled'))

function formatTime(value?: string | null) {
  if (!value) {
    return ''
  }

  const date = new Date(value)
  if (Number.isNaN(date.getTime())) {
    return value
  }

  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  const hours = String(date.getHours()).padStart(2, '0')
  const minutes = String(date.getMinutes()).padStart(2, '0')
  return `${month}-${day} ${hours}:${minutes}`
}
</script>

<template>
  <section
    v-if="shouldRender"
    class="announcement-marquee"
    @mouseenter="onMouseEnter"
    @mouseleave="onMouseLeave"
    @focusin="onMouseEnter"
    @focusout="onMouseLeave"
  >
    <div class="announcement-marquee__icon">
      <el-icon>
        <BellFilled />
      </el-icon>
      <span class="announcement-marquee__label">{{ $t('notification.marquee.label') }}</span>
    </div>

    <div class="announcement-marquee__viewport">
      <div class="announcement-marquee__track" :style="trackStyle">
        <div ref="firstGroupRef" class="announcement-marquee__group">
          <button
            v-for="item in items"
            :key="item.id"
            type="button"
            class="announcement-marquee__item"
            @click="openDetail(item)"
          >
            <span class="announcement-marquee__title">{{ item.title }}</span>
            <span v-if="item.summary" class="announcement-marquee__summary">{{ item.summary }}</span>
            <span class="announcement-marquee__time">{{ formatTime(item.pubTime) }}</span>
          </button>
        </div>

        <div class="announcement-marquee__group" aria-hidden="true">
          <button
            v-for="item in items"
            :key="`clone-${item.id}`"
            type="button"
            class="announcement-marquee__item"
            tabindex="-1"
            @click="openDetail(item)"
          >
            <span class="announcement-marquee__title">{{ item.title }}</span>
            <span v-if="item.summary" class="announcement-marquee__summary">{{ item.summary }}</span>
            <span class="announcement-marquee__time">{{ formatTime(item.pubTime) }}</span>
          </button>
        </div>
      </div>
    </div>

    <el-button
      text
      circle
      class="announcement-marquee__close"
      :title="$t('notification.marquee.closeForToday')"
      :aria-label="$t('notification.marquee.closeForToday')"
      @click.stop="closeForToday"
    >
      <el-icon>
        <CloseBold />
      </el-icon>
    </el-button>
  </section>

  <el-dialog
    v-model="detailVisible"
    :title="t('notification.marquee.detailTitle')"
    width="640px"
    destroy-on-close
    @closed="closeDetail"
  >
    <div v-if="activeItem" class="announcement-detail">
      <div class="announcement-detail__title">
        {{ activeItem.title }}
      </div>
      <div v-if="activeItem.pubTime" class="announcement-detail__time">
        {{ formatTime(activeItem.pubTime) }}
      </div>
      <div class="announcement-detail__content">
        {{ activeItem.content || activeItem.summary }}
      </div>
    </div>
  </el-dialog>
</template>

<style scoped lang="scss">
.announcement-marquee {
  display: flex;
  align-items: center;
  gap: 12px;
  height: 40px;
  margin: 0;
  padding: 0 12px 0 14px;
  border: 1px solid var(--el-color-primary-light-5);
  border-radius: 10px;
  background: var(--el-color-primary-light-9);
  overflow: hidden;
}

.announcement-marquee__icon {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  flex: 0 0 auto;
  color: var(--el-color-primary);
  font-size: 13px;
  font-weight: 600;
}

.announcement-marquee__label {
  white-space: nowrap;
}

.announcement-marquee__viewport {
  flex: 1;
  min-width: 0;
  overflow: hidden;
}

.announcement-marquee__track {
  display: inline-flex;
  align-items: center;
  min-width: max-content;
  will-change: transform;
}

.announcement-marquee__group {
  display: inline-flex;
  align-items: center;
  gap: 44px;
  padding-right: 44px;
}

.announcement-marquee__item {
  display: inline-flex;
  align-items: center;
  gap: 12px;
  max-width: 640px;
  padding: 0;
  border: none;
  background: transparent;
  color: var(--el-text-color-primary);
  cursor: pointer;
  font-size: 13px;
  line-height: 1;
}

.announcement-marquee__item:hover {
  color: var(--el-color-primary);
}

.announcement-marquee__title {
  flex: 0 0 auto;
  font-weight: 600;
}

.announcement-marquee__summary {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  color: var(--el-text-color-regular);
}

.announcement-marquee__time {
  flex: 0 0 auto;
  color: var(--el-text-color-secondary);
  font-size: 12px;
}

.announcement-marquee__close {
  flex: 0 0 auto;
  color: var(--el-text-color-secondary);
}

.announcement-detail {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.announcement-detail__title {
  font-size: 18px;
  font-weight: 700;
  color: var(--el-text-color-primary);
}

.announcement-detail__time {
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

.announcement-detail__content {
  line-height: 1.8;
  color: var(--el-text-color-regular);
  white-space: pre-wrap;
  word-break: break-word;
}
</style>
