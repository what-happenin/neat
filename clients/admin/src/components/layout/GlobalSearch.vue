<script setup lang="ts">
import type { MenuTreeItem } from '@/stores/permission'
import { computed, nextTick, onBeforeUnmount, onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { usePermissionStore } from '@/stores/permission'

/**
 * 全局搜索（Ctrl+K / Cmd+K 唤起）：
 * - 数据源 = 当前账号可见的动态菜单（permissionStore.menuList，登录时权限过滤后下发），纯前端匹配，无新增后端接口；
 * - 匹配 = 菜单显示名（i18n 后）+ 路由路径（routePath）；
 * - 交互 = Esc/遮罩关闭、↑/↓ 选择、Enter 跳转；跳转走 router.push，多标签页由布局 watch 自动联动；
 * - 明确不做：最近使用/常用菜单/搜索历史等"快捷导航"子项（保持 P0 克制）。
 */
const { t } = useI18n()
const router = useRouter()
const permissionStore = usePermissionStore()

const visible = ref(false)
const keyword = ref('')
const activeIndex = ref(0)
const inputRef = ref<HTMLInputElement | null>(null)

/** 搜索结果项（扁平化 + 父级路径拼接） */
interface SearchItem {
  /** 显示标题（i18n 解析后的文本） */
  title: string
  /** 跳转路径（routePath 优先，回退 href） */
  path: string
  /** 图标名（Element Plus icon 组件名） */
  icon?: string | null
  /** 父级路径拼接，如 "系统管理 / 身份管理" */
  parents: string[]
}

/** 扁平化菜单树为可搜索列表（保留父级标题） */
function flattenMenus(menus: MenuTreeItem[], parents: string[]): SearchItem[] {
  const items: SearchItem[] = []
  for (const menu of menus) {
    const title = menu.text || menu.name || ''
    const path = menu.routePath || menu.href || ''
    if (title && path) {
      items.push({ title, path, icon: menu.icon, parents })
    }
    if (menu.children?.length) {
      items.push(...flattenMenus(menu.children, [...parents, title]))
    }
  }
  return items
}

/** 全量可搜索菜单（已含权限过滤，仅计算一次随 menuList 变化） */
const searchItems = computed(() => flattenMenus(permissionStore.menuList, []))

/** 按关键词过滤：标题 / 路由路径 / 父级路径任一命中 */
const filterdItems = computed<SearchItem[]>(() => {
  const kw = keyword.value.trim().toLowerCase()
  if (!kw) {
    return searchItems.value
  }
  return searchItems.value.filter((item) => {
    const titleHit = item.title.toLowerCase().includes(kw)
    const pathHit = item.path.toLowerCase().includes(kw)
    const parentHit = item.parents.some(p => p && p.toLowerCase().includes(kw))
    return titleHit || pathHit || parentHit
  })
})

function open() {
  visible.value = true
  keyword.value = ''
  activeIndex.value = 0
  void nextTick(() => inputRef.value?.focus())
}

/** 暴露给父组件（BasicLayout 顶栏搜索按钮、全局快捷键共用同一入口） */
defineExpose({ open })

function close() {
  visible.value = false
  keyword.value = ''
}

/** 跳转到目标菜单（router.push 触发布局 watch 自动同步多标签页） */
async function jumpTo(item: SearchItem) {
  close()
  await router.push({ path: item.path })
}

function onInputKeydown(e: KeyboardEvent) {
  if (e.key === 'Escape') {
    close()
    return
  }
  if (e.key === 'Enter') {
    e.preventDefault()
    const target = filterdItems.value[activeIndex.value]
    if (target) 
void jumpTo(target)
    return
  }
  if (e.key === 'ArrowDown') {
    e.preventDefault()
    activeIndex.value = Math.min(activeIndex.value + 1, filterdItems.value.length - 1)
    return
  }
  if (e.key === 'ArrowUp') {
    e.preventDefault()
    activeIndex.value = Math.max(activeIndex.value - 1, 0)
  }
}

/** 全局快捷键：Ctrl+K / Cmd+K 唤起（输入法态不拦截） */
function onGlobalKeydown(e: KeyboardEvent) {
  if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
    e.preventDefault()
    open()
  }
}

onMounted(() => window.addEventListener('keydown', onGlobalKeydown))
onBeforeUnmount(() => window.removeEventListener('keydown', onGlobalKeydown))
</script>

<template>
  <teleport to="body">
    <transition name="global-search-fade">
      <div v-if="visible" class="global-search" @click.self="close">
        <div class="global-search__panel" role="dialog" aria-modal="true">
          <div class="global-search__input">
            <el-icon class="global-search__icon">
              <Search />
            </el-icon>
            <input
              ref="inputRef"
              v-model="keyword"
              class="global-search__field"
              :placeholder="t('common.globalSearch.placeholder')"
              @keydown="onInputKeydown"
              @blur="close"
            >
            <kbd class="global-search__kbd">Esc</kbd>
          </div>

          <div class="global-search__body">
            <template v-if="filterdItems.length > 0">
              <ul class="global-search__list">
                <li
                  v-for="(item, index) in filterdItems"
                  :key="`${item.path}-${index}`"
                  class="global-search__item"
                  :class="{ 'is-active': index === activeIndex }"
                  @mouseenter="activeIndex = index"
                  @click="jumpTo(item)"
                >
                  <el-icon class="global-search__item-icon">
                    <component :is="item.icon || 'Menu'" />
                  </el-icon>
                  <span class="global-search__item-title">{{ item.title }}</span>
                  <span v-if="item.parents.length" class="global-search__item-parent">{{ item.parents.join(' / ') }}</span>
                </li>
              </ul>
            </template>
            <div v-else class="global-search__empty">
              <el-icon class="global-search__empty-icon">
                <Search />
              </el-icon>
              <span>{{ t('common.globalSearch.empty') }}</span>
            </div>
          </div>

          <div class="global-search__footer">
            <span><kbd class="global-search__kbd">↑↓</kbd> {{ t('common.globalSearch.navigate') }}</span>
            <span><kbd class="global-search__kbd">Enter</kbd> {{ t('common.globalSearch.confirm') }}</span>
            <span><kbd class="global-search__kbd">Ctrl K</kbd> {{ t('common.globalSearch.shortcut') }}</span>
          </div>
        </div>
      </div>
    </transition>
  </teleport>
</template>

<style scoped lang="scss">
.global-search {
  position: fixed;
  inset: 0;
  z-index: 3100; // 高于侧栏与多标签页，低于锁屏(4000)
  display: flex;
  justify-content: center;
  align-items: flex-start;
  padding-top: 12vh;
  background: rgba(0, 0, 0, 0.3);
  backdrop-filter: blur(2px);

  &__panel {
    width: 560px;
    max-width: calc(100vw - 40px);
    background: var(--el-bg-color);
    border-radius: 12px;
    box-shadow: 0 16px 48px rgba(0, 0, 0, 0.18);
    overflow: hidden;
  }

  &__input {
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 14px 16px;
    border-bottom: 1px solid var(--el-border-color-light);

    & .global-search__icon {
      font-size: 18px;
      color: var(--el-text-color-secondary);
      flex: 0 0 auto;
    }
  }

  &__field {
    flex: 1;
    min-width: 0;
    height: 28px;
    border: none;
    outline: none;
    background: transparent;
    font-size: 15px;
    color: var(--el-text-color-primary);

    &::placeholder {
      color: var(--el-text-color-placeholder);
    }
  }

  &__kbd {
    padding: 2px 6px;
    border: 1px solid var(--el-border-color);
    border-radius: 4px;
    background: var(--el-fill-color-blank);
    font-size: 12px;
    color: var(--el-text-color-secondary);
    font-family: inherit;
  }

  &__body {
    max-height: 360px;
    overflow-y: auto;
    padding: 6px;
  }

  &__list {
    margin: 0;
    padding: 0;
    list-style: none;
  }

  &__item {
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 10px 12px;
    border-radius: 8px;
    cursor: pointer;
    color: var(--el-text-color-primary);

    &.is-active {
      background: var(--el-color-primary-light-9);
      color: var(--el-color-primary);
    }

    &:hover {
      background: var(--el-color-primary-light-9);
    }
  }

  &__item-icon {
    flex: 0 0 auto;
    font-size: 15px;
    color: var(--el-text-color-secondary);
  }

  &__item-title {
    font-size: 14px;
    flex: 0 1 auto;
    min-width: 0;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  &__item-parent {
    margin-left: auto;
    flex: 0 0 auto;
    max-width: 45%;
    padding-left: 12px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    font-size: 12px;
    color: var(--el-text-color-secondary);
  }

  &__empty {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    gap: 10px;
    padding: 48px 0;
    color: var(--el-text-color-secondary);

    &-icon {
      font-size: 32px;
      color: var(--el-text-color-placeholder);
    }
  }

  &__footer {
    display: flex;
    align-items: center;
    gap: 18px;
    padding: 10px 16px;
    border-top: 1px solid var(--el-border-color-light);
    font-size: 12px;
    color: var(--el-text-color-secondary);
  }
}

.global-search-fade-enter-active,
.global-search-fade-leave-active {
  transition: opacity 0.2s ease;
}

.global-search-fade-enter-from,
.global-search-fade-leave-to {
  opacity: 0;
}
</style>
