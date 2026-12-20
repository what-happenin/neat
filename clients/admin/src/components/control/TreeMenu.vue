<script setup lang="ts">
import type { VNode } from 'vue'
import type { TreeNode as SharedTreeNode } from '@/utils/tree'
import { ArrowDown } from '@element-plus/icons-vue'
import { ElCollapseTransition, ElIcon } from 'element-plus'
import { h, reactive, resolveComponent, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { isKnownIcon } from '@/components/control/icon-picker'
import { getItem, getJson, setItem, setJson, STORAGE_KEYS } from '../../utils/storage'

/** 菜单节点：在通用树节点基础上补充菜单字段（复用 utils/tree 的 TreeNode） */
export interface MenuNode extends SharedTreeNode {
  id: number
  text: string
  href?: string
  channelId?: number
  parentId?: number
  icon?: string
  isHidden?: boolean
  isExpand?: boolean
  isSelected?: boolean
  isAncestorOfSelected?: boolean
  children?: MenuNode[]
}

/** TreeMenu 属性 */
export interface TreeMenuProps {
  /** Mini 模式 */
  mini?: boolean
  /** 全局组件尺寸（对齐 ThemeSize：空串=默认 / large / default / small），用于侧栏菜单跟随全局尺寸 */
  size?: '' | 'large' | 'default' | 'small'
  /** 菜单树数据 */
  data?: MenuNode[]
}

/** 递归树节点组件的 props */
export interface TreeNodeComponentProps {
  item: MenuNode
  rootItem?: MenuNode
  siblings?: MenuNode[]
  [key: string]: unknown
}

const props = withDefaults(defineProps<TreeMenuProps>(), {
  mini: false,
  size: 'default',
  data: () => [],
})

const router = useRouter()
const route = useRoute()
const datas = reactive<{ listData: MenuNode[] }>({
  listData: [],
})

/**
 * mini（折叠）模式浮层状态：
 * - rootId：当前打开的根菜单 id（null = 无浮层）
 * - x/y：浮层相对 viewport 定位（fixed 定位，读取触发图标 rect 计算）
 * - source：打开来源（hover=悬停触发 / click=点击触发），用于区分"点击图标=固定打开"与"再点=切换收起"
 * - hoverTimer：mouseenter 后延迟打开、mouseleave 后延迟收起的定时器（防抖，避免移动过程误收）
 */
const popState = reactive<{ rootId: number | null, x: number, y: number, source: 'hover' | 'click' }>({ rootId: null, x: 0, y: 0, source: 'hover' })
let hoverTimer: ReturnType<typeof setTimeout> | null = null

/** 计算并打开浮层：以触发图标 right 为左边界、top 为上边界（fnItem 坐标系） */
function openPopup(item: MenuNode, triggerEl: HTMLElement | EventTarget | null, source: 'hover' | 'click' = 'click') {
  if (hoverTimer) {
    clearTimeout(hoverTimer)
    hoverTimer = null
  }
  const rect = (triggerEl as HTMLElement)?.getBoundingClientRect?.()
  popState.x = rect ? rect.right + 4 : 46
  popState.y = rect ? rect.top : 0
  popState.rootId = item.id
  popState.source = source
}

/** 收起浮层（保留悬停延迟唯一性） */
function closePopup(immediate = true) {
  if (hoverTimer) {
    clearTimeout(hoverTimer)
    hoverTimer = null
  }
  if (immediate) {
    popState.rootId = null
  }
  else {
    // 延迟收起：给鼠标从图标移入浮层留出时间，避免一移动就误收
    hoverTimer = setTimeout(() => {
      popState.rootId = null
    }, 150)
  }
}

/** mini 模式鼠标移入图标：立即打开浮层（随图标位置刷新） */
function onMiniHoverEnter(item: MenuNode, e: MouseEvent) {
  if (props.mini && hasVisibleChildren(item))
    openPopup(item, e.currentTarget, 'hover')
}

/** mini 模式鼠标移出图标：click 固定打开的浮层不自动收起；仅 hover 打开的延迟收起（给移入浮层留窗口） */
function onMiniHoverLeave() {
  if (!props.mini || popState.source === 'click')
    return
  closePopup(false)
}

/** mini 模式鼠标移入浮层内：清除收起定时器，浮层保持展开（hover 可保持的关键） */
function onPopupHoverEnter() {
  if (hoverTimer) {
    clearTimeout(hoverTimer)
    hoverTimer = null
  }
}

/** mini 模式鼠标移出浮层：仅 hover 来源的延迟收起（click 钉住的浮层移出仍保持） */
function onPopupHoverLeave() {
  if (popState.source === 'hover')
    closePopup(false)
}

/** mini 模式点击图标：click 已固定打开则切换收起；否则（hover 打开）固定打开 */
function onMiniClick(item: MenuNode, e: MouseEvent) {
  if (!props.mini)
    return
  // hover 已弹开的根项，点击视为"固定打开"（钉住，mouseleave 不收起）；click 打开的再点一次才收起
  if (popState.rootId === item.id) {
    if (popState.source === 'click') {
      closePopup(true)
      return
    }
    // hover 自动开的：转为 click 固定（不清定时器，keep open）
    popState.source = 'click'
    return
  }
  if (hasVisibleChildren(item))
    openPopup(item, e.currentTarget, 'click')
  else
    onSelect(item, item)
}

/** 有可见子菜单？ */
function hasVisibleChildren(item: MenuNode | null | undefined): boolean {
  return !!item && (item.children ? item.children.filter(c => !c.isHidden) : []).length > 0
}

/** 点击浮层外部区域时收起（挂 document，pointer 目标不在 .list-group 内） */
function onDocClick(e: MouseEvent) {
  if (popState.rootId === null)
    return
  const target = e.target as HTMLElement
  if (target && !target.closest('.list-group'))
    closePopup(true)
}
// 仅在 mini 模式下挂载/卸载 document 级点击监听（避免非 mini 无谓开销）
let docListenerAttached = false
watch(() => props.mini, (val) => {
  if (val && !docListenerAttached) {
    document.addEventListener('click', onDocClick)
    docListenerAttached = true
  }
  else if (!val && docListenerAttached) {
    document.removeEventListener('click', onDocClick)
    docListenerAttached = false
    popState.rootId = null
  }
}, { immediate: true })

// 菜单图标统一走 Element Plus 图标组件：Icon 字段存组件名（如 User / Setting），
// 未知/空图标名回退默认：有可见子项 = 文件夹，叶子 = 文档。
function iconFor(item: MenuNode | null | undefined): string {
  // 先过滤掉非法图标名（含存量脏数据），避免 resolveComponent 渲染空白并产生 Vue 告警
  if (item && item.icon && isKnownIcon(item.icon))
    return item.icon
  const visibleChildren = item && item.children ? item.children.filter(c => !c.isHidden) : []
  return visibleChildren.length > 0 ? 'Folder' : 'Document'
}

const EXPAND_STATE_KEY = STORAGE_KEYS.menuExpandedIds

// 静态正则提到模块作用域，避免每次调用重复编译
const TRAILING_SLASH_RE = /\/+$/
const CHANNEL_ID_RE = /:channelId(\(.*\))?/
const ID_PARAM_RE = /:id(\(.*\))?/

// 辅助函数：获取展开的菜单ID列表
function getExpandedIds(): number[] {
  const ids = getJson<number[]>(EXPAND_STATE_KEY, [])
  return Array.isArray(ids) ? ids : []
}

// 辅助函数：保存展开状态
function saveExpandState(id: number, isExpand: boolean) {
  const ids = getExpandedIds()
  const index = ids.indexOf(id)

  if (isExpand) {
    if (index === -1)
      ids.push(id)
  }
  else {
    if (index > -1)
      ids.splice(index, 1)
  }

  setJson(EXPAND_STATE_KEY, ids)
}

// 递归树节点组件
function TreeNode(nodeProps: TreeNodeComponentProps): VNode {
  // 处理 props (支持 rootItem 的驼峰和短横线命名)
  const item = nodeProps.item
  // 短横线命名兜底：props 无索引签名约束，按运行期形状取值（运行期不变）
  const rootItem = nodeProps.rootItem ?? (nodeProps as Record<string, unknown>)['root-item'] as MenuNode
  const siblings = nodeProps.siblings || []

  const visibleChildren = item.children ? item.children.filter(c => !c.isHidden) : []
  const hasChildren = visibleChildren.length > 0

  // 图标尺寸与间距交给样式统一控制（见 `a .menu-icon`），避免内联样式与 CSS 打架
  const renderNodeIcon = () => h(resolveComponent(iconFor(item)), {
    class: 'menu-icon',
    style: { width: '18px', height: '18px', verticalAlign: 'middle' },
  })

  return h('li', [
    h('a', {
      class: {
        'selected': !hasChildren && item.isSelected,
        // 有子项的节点位于“当前选中项”的祖先链上时，走弱高亮（加粗 + 主色文字，不加底色）
        'is-ancestor': hasChildren && item.isAncestorOfSelected,
      },
      onClick: (e: MouseEvent) => {
        e.stopPropagation()
        if (!hasChildren) {
          onSelect(rootItem, item)
        }
        else {
          // 切换展开
          const willExpand = !item.isExpand
          item.isExpand = willExpand
          saveExpandState(item.id, willExpand)

          // 手风琴效果：如果展开，关闭同级其他节点
          if (willExpand && siblings.length > 0) {
            siblings.forEach((sibling) => {
              if (sibling !== item) {
                sibling.isExpand = false
                saveExpandState(sibling.id, false)
              }
            })
          }
        }
      },
    }, [
      renderNodeIcon(),
      h('span', item.text),
      hasChildren
        ? h(ElIcon, {
            class: ['menu-arrow', item.isExpand ? 'is-expand' : ''],
          }, { default: () => h(ArrowDown) })
        : null,
    ]),
    hasChildren
      ? h(ElCollapseTransition, {}, {
          default: () => h('ul', {
            style: { display: item.isExpand ? 'block' : 'none' },
          }, visibleChildren.map(child => h(TreeNode, {
            key: child.id,
            item: child,
            rootItem,
            siblings: visibleChildren,
          }))),
        })
      : null,
  ])
}

// 事件处理
function onRootClick(item: MenuNode, index: number) {
  const visibleChildren = item.children ? item.children.filter(c => !c.isHidden) : []
  // 如果没有可见子菜单，直接跳转
  if (visibleChildren.length === 0) {
    onSelect(item, item)
    return
  }

  // 如果是 Mini 模式，可能需要做其他处理？目前逻辑相同。
  // 切换展开
  if (typeof item.isExpand === 'undefined') {
    item.isExpand = true
  }
  else {
    item.isExpand = !item.isExpand
  }
  saveExpandState(item.id, item.isExpand)

  // 手风琴效果：关闭其他
  if (item.isExpand) {
    datas.listData.forEach((other, idx) => {
      if (index !== idx) {
        other.isExpand = false
        saveExpandState(other.id, false)
      }
    })
    // 保存当前激活的根节点 ID（localStorage 只能存字符串，String(id) 与隐式转换结果一致）
    setItem(STORAGE_KEYS.activeRootMenuId, String(item.id))
  }
}

function onSelect(rootItem: MenuNode, item: MenuNode) {
  // mini 浮层内子项点击跳转后自动收起浮层
  closePopup(true)
  // 清除所有选中状态
  clearSelection(datas.listData)

  // 设置选中状态：叶子 + 一级分组（一级用于 Mini 模式与分组标题样式）
  item.isSelected = true
  rootItem.isSelected = true
  // 标记整条祖先链，让各级父菜单都能显示“含选中后代”的高亮
  markAncestors(datas.listData, item)

  // 构建 URL
  let linkUrl = item.href
  if (linkUrl && item.channelId && item.channelId > 0) {
    // 智能替换参数或追加ID（replace 第二参数为数字时会隐式转字符串，String() 结果一致）
    if (linkUrl.includes(':channelId') || linkUrl.includes(':id')) {
      linkUrl = linkUrl.replace(CHANNEL_ID_RE, String(item.channelId))
        .replace(ID_PARAM_RE, String(item.channelId))
    }
    else {
      linkUrl += `/${item.channelId}`
    }
  }

  // 存储并跳转
  if (linkUrl) {
    setItem(STORAGE_KEYS.menuUrl, linkUrl)
    router.push(linkUrl)
  }
}

function clearSelection(list: MenuNode[]) {
  list.forEach((item) => {
    item.isSelected = false
    item.isAncestorOfSelected = false
    if (item.children)
      clearSelection(item.children)
  })
}

// 查找目标节点在树中的完整路径（含自身），找不到返回 null
function findPath(nodes: MenuNode[], target: MenuNode, path: MenuNode[] = []): MenuNode[] | null {
  for (const node of nodes) {
    if (node === target)
      return [...path, node]
    if (node.children) {
      const result = findPath(node.children, target, [...path, node])
      if (result)
        return result
    }
  }
  return null
}

// 标记 target 的所有祖先（含一级分组），供父菜单“含选中后代”的高亮使用
function markAncestors(list: MenuNode[], target: MenuNode) {
  const path = findPath(list, target)
  if (!path)
    return
  // 去掉末尾的 target 自身，其余都是祖先
  path.slice(0, -1).forEach((node) => {
    node.isAncestorOfSelected = true
  })
}

// 归一化路径：去 query、去末尾斜杠、转小写
function normalizePath(url?: string): string {
  if (!url)
    return ''
  return url.split('?')[0].toLowerCase().replace(TRAILING_SLASH_RE, '')
}

// 精确匹配：菜单 URL 与当前路由 path 完全一致
function isExactMatch(linkUrl: string | undefined, targetPath: string): boolean {
  return !!linkUrl && normalizePath(linkUrl) === targetPath
}

// 模块匹配：列表菜单（以 /list 结尾）下的子页面（编辑/详情/授权等）本身不在菜单里，
// 用「去掉末尾 list 的模块前缀」做段级前缀匹配，保证进入子页面时对应菜单与上级仍高亮。
function isModuleMatch(linkUrl: string | undefined, targetPath: string): boolean {
  const menuPath = normalizePath(linkUrl)
  if (!menuPath.endsWith('/list'))
    return false
  const baseSegs = menuPath.split('/').filter(Boolean).slice(0, -1)
  const targetSegs = targetPath.split('/').filter(Boolean)
  if (baseSegs.length === 0 || baseSegs.length > targetSegs.length)
    return false
  return baseSegs.every((seg, i) => targetSegs[i] === seg)
}

// 按给定规则在菜单树中查找并选中（回溯时标记祖先链）
function matchUrl(list: MenuNode[], targetPath: string, predicate: (linkUrl: string | undefined, targetPath: string) => boolean): boolean {
  for (const item of list) {
    let linkUrl = item.href
    if (linkUrl && item.channelId && item.channelId > 0)
      linkUrl += `/${item.channelId}`

    if (predicate(linkUrl, targetPath)) {
      item.isSelected = true
      expandParents(datas.listData, item)
      return true
    }

    if (item.children && matchUrl(item.children, targetPath, predicate)) {
      item.isAncestorOfSelected = true
      return true
    }
  }
  return false
}

// 根据 URL 选中逻辑：先精确匹配；未命中再按“模块前缀”匹配子页面
function selectUrl(list: MenuNode[], href: string): boolean {
  const targetPath = normalizePath(href)
  if (!targetPath && href !== '/')
    return false
  return matchUrl(list, targetPath, isExactMatch) || matchUrl(list, targetPath, isModuleMatch)
}

function expandParents(list: MenuNode[], targetItem: MenuNode) {
  const path = findPath(list, targetItem)
  if (path) {
    path.forEach((node) => {
      node.isExpand = true
      // 同步保存到 LocalStorage
      saveExpandState(node.id, true)
      if (node.parentId === 0)
        node.isSelected = true
    })
    // 保存当前激活的根节点 ID（localStorage 只能存字符串，String(id) 与隐式转换结果一致）
    if (path.length > 0) {
      setItem(STORAGE_KEYS.activeRootMenuId, String(path[0].id))
    }

    // 关闭相邻的顶级节点
    if (path.length > 0) {
      const root = path[0]
      list.forEach((node) => {
        if (node !== root && node.parentId === 0) {
          node.isExpand = false
          // 同步更新 LocalStorage
          saveExpandState(node.id, false)
        }
      })
    }
  }
}

function initData() {
  // 1. 尝试恢复展开状态 (从 LocalStorage)
  const expandedIds = getExpandedIds()
  const restoreExpand = (nodes: MenuNode[]) => {
    nodes.forEach((node) => {
      // 如果ID在展开列表中，设置为展开
      if (expandedIds.includes(node.id)) {
        node.isExpand = true
      }
      if (node.children)
        restoreExpand(node.children)
    })
  }
  restoreExpand(datas.listData)

  // 优先使用当前路由 path
  let href: string | null = route.path
  // 根路径 '/' 即代表「首页」：优先用它匹配侧栏首页菜单
  // 只有匹配失败（菜单树里恰好没有首页项）时才回退“上次点击的菜单”，
  // 从而保证“回首页”时侧栏高亮同步回到首页，而不是停留在上一个菜单。
  if (!href) {
    href = getItem(STORAGE_KEYS.menuUrl)
  }

  // 先清除选中状态
  clearSelection(datas.listData)

  if (href) {
    let found = selectUrl(datas.listData, href)
    // 兜底：根路径未命中时回退上次点击的菜单，避免选中态空白
    if (!found && href === '/') {
      const last = getItem(STORAGE_KEYS.menuUrl)
      if (last)
        found = selectUrl(datas.listData, last)
    }
    if (!found && datas.listData.length > 0) {
      // 如果没找到 URL 的回退逻辑
      // datas.listData[0].isExpand = true
    }
  }
  else if (datas.listData.length > 0) {
    datas.listData[0].isExpand = true
  }
}

// props.data 变化时同步并重算选中态；immediate 保证首次加载即完成初始化
watch(() => props.data, (val) => {
  datas.listData = val
  initData()
}, { immediate: true })

// 监听路由变化，自动更新选中状态
watch(() => route.path, () => {
  // 路由切换时收起 mini 浮层（避免残留浮层遮挡新页面）
  closePopup(true)
  initData()
})
</script>

<template>
  <div :class="[{ mini }, `menu-size-${props.size || 'default'}`]">
    <div
      v-for="(item, index) in datas.listData"
      :key="item.id"
      class="list-group"
      :class="{ selected: item.isSelected }"
    >
      <!-- Mini 模式图标：hover 弹出 + click 开合双模 -->
      <h1
        :title="item.text"
        @click="onMiniClick(item, $event)"
        @mouseenter="onMiniHoverEnter(item, $event)"
        @mouseleave="onMiniHoverLeave"
      >
        <component :is="iconFor(item)" class="menu-icon" />
      </h1>

      <!-- 正常模式（mini 时复用为 fixed 浮层，位置由 popState 计算） -->
      <div
        class="list-wrap"
        :class="{ 'is-open': popState.rootId === item.id }"
        :style="props.mini ? { left: `${popState.x}px`, top: `${popState.y}px` } : undefined"
        @mouseenter="onPopupHoverEnter"
        @mouseleave="onPopupHoverLeave"
      >
        <h2 v-if="!props.mini" @click="onRootClick(item, index)">
          <component :is="iconFor(item)" class="menu-icon" />
          <span>{{ item.text }}</span>
          <ElIcon
            v-if="hasVisibleChildren(item)"
            class="menu-arrow"
            :style="{ transform: item.isExpand ? 'rotate(180deg)' : 'rotate(0deg)' }"
          >
            <ArrowDown />
          </ElIcon>
        </h2>

        <ElCollapseTransition>
          <ul v-show="(!props.mini && item.isExpand) || (props.mini && popState.rootId === item.id)">
            <template v-for="subItem in item.children" :key="subItem.id">
              <TreeNode v-if="!subItem.isHidden" :item="subItem" :root-item="item" :siblings="item.children" />
            </template>
          </ul>
        </ElCollapseTransition>
      </div>
    </div>
  </div>
</template>

<style scoped lang="scss">
.list-group {
    /* 底色由侧边栏容器统一提供；这里保持透明，避免出现一块块白色方块 */
    background-color: transparent;
    margin-bottom: 2px;
    transition: all 0.3s ease;

    /* 一级菜单标题 */
    h1 {
        padding: 10px 16px; /* 减小内边距 */
        margin: 0;
        cursor: pointer;
        color: var(--menu-text-color);
        display: none; /* 默认隐藏，仅Mini模式显示 */

        &:hover {
            color: var(--menu-primary-color);
        }
    }

    /* 列表包裹层 */
    .list-wrap {
        padding: 0;

        /* 一级菜单标题：内缩成圆角“胶囊”，取代原来的通栏色带 */
        h2 {
            margin: 1px 8px;
            padding: 0 12px;
            height: 40px;
            line-height: 40px;
            border-radius: 6px;
            font-size: 14px;
            font-weight: 500; /* 一级比子项更重，形成层级 */
            cursor: pointer;
            color: var(--menu-text-color);
            transition: background-color .2s, color .2s;
            display: flex;
            align-items: center;

            .menu-icon {
                margin-right: 10px;
                font-size: 16px;
                width: 18px;
                text-align: center;
                color: var(--menu-icon-color);
            }

            span {
                flex: 1;
                /* 一级标题也做省略号截断，与二级保持一致（原来只有二级做了） */
                overflow: hidden;
                text-overflow: ellipsis;
                white-space: nowrap;
            }

            .menu-arrow {
                flex: 0 0 auto;
                width: 1em;
                height: 1em;
                font-size: 12px;
                color: var(--menu-text-secondary);
                transition: transform .3s;
            }

            &:hover {
                background-color: var(--menu-hover-bg);
                color: var(--menu-primary-color);

                .menu-icon {
                    color: var(--menu-primary-color);
                }
            }
        }

        /* 子菜单列表 - 使用 :deep() 穿透到递归组件 */
        :deep(ul) {
            margin: 0;
            padding: 0;
            list-style: none;

            li {
                list-style: none;

                /* 子项与一级共用同一套“胶囊”语言，靠 margin-left 逐级缩进 */
                a {
                    display: flex;
                    align-items: center;
                    margin: 1px 8px 1px 28px;
                    padding: 0 12px;
                    height: 36px;
                    line-height: 36px;
                    border-radius: 6px;
                    color: var(--menu-text-color);
                    font-size: 13px;
                    overflow: hidden;
                    text-overflow: ellipsis;
                    white-space: nowrap;
                    text-decoration: none;
                    transition: background-color .2s, color .2s;
                    cursor: pointer;

                    .menu-icon {
                        /* 图标字形宽度不一，固定宽度才能让同层级文字纵向对齐 */
                        width: 18px;
                        margin-right: 8px;
                        font-size: 14px;
                        text-align: center;
                        color: var(--menu-text-secondary);
                    }

                    span {
                        flex: 1;
                    }

                    /* 展开指示器：与一级菜单统一为同一个箭头图标 */
                    .menu-arrow {
                        flex: 0 0 auto;
                        width: 1em;
                        height: 1em;
                        font-size: 12px;
                        color: var(--menu-text-secondary);
                        transition: transform .3s;

                        &.is-expand {
                            transform: rotate(180deg);
                        }
                    }

                    &:hover {
                        color: var(--menu-primary-color);
                        background-color: var(--menu-hover-bg);

                        .menu-icon {
                            color: var(--menu-primary-color);
                        }
                    }

                    /* 选中 = 主色胶囊，hover = 中性灰胶囊：形态一致、颜色不同，
                       比“同色底 + 左侧色条”更直观，因此不再需要色条。 */
                    &.selected {
                        color: var(--menu-active-text);
                        background-color: var(--menu-active-bg);
                        font-weight: 600;

                        .menu-icon {
                            color: var(--menu-active-text);
                        }
                    }

                    /* 祖先链弱高亮：只加粗 + 文字/图标转主色，不加底色 */
                    &.is-ancestor {
                        color: var(--menu-primary-color);
                        font-weight: 600;

                        .menu-icon {
                            color: var(--menu-primary-color);
                        }
                    }
                }

                /* 三级及更深：继续缩进，与一级/二级形成稳定的文字节奏 */
                ul li a {
                    margin-left: 48px;
                }
            }
        }
    }

    /* 组内有选中项时，一级标题同样进入祖先高亮：
       加粗 + 文字/图标转主色，对齐 el-menu 的 .el-sub-menu.is-active 约定。
       与当前项的“底色 + 左侧色条”区分开，不会产生两个同等强度的焦点。 */
    &.selected {
        .list-wrap h2 {
            color: var(--menu-primary-color);
            font-weight: 600;

            .menu-icon {
                color: var(--menu-primary-color);
            }
        }
    }
}

/* Mini 模式样式 */
.mini {
    .list-group {
        position: relative;

        h1 {
            display: block;
            margin: 1px 6px;
            padding: 12px 0;
            border-radius: 6px;
            text-align: center;
            cursor: pointer;

            .menu-icon {
                font-size: 20px;
                color: var(--menu-text-color);
                width: 20px;
                height: 20px;
            }

            &:hover {
                background-color: var(--menu-hover-bg);

                .menu-icon {
                    color: var(--menu-primary-color);
                }
            }
        }

        .list-wrap {
            /* mini 浮层：fixed 定位脱离 overflow 裁剪上下文（.menu-container/el-scrollbar__wrap 仍是 hidden），
               由 JS 计算图标位置并挂内联 left/top；visible 由 is-open + v-show 控制，避免纯 CSS :hover 与点击逻辑脱节 */
            display: none;
            position: fixed;
            width: 208px; /* 略宽于侧栏折叠态 46px + 间距，容下子菜单文字与缩进 */
            background: var(--menu-bg-color);
            box-shadow: 0 4px 16px 0 rgba(0, 0, 0, 0.12), 0 1px 4px 0 rgba(0, 0, 0, 0.06);
            z-index: 9999;
            border-radius: 6px;
            overflow: hidden; /* 配合内层滚动，圆角不被子项背景穿透 */

            &.is-open {
                display: block;
            }

            /* 限高滚动：子菜单多时不超出视口，超出显示纵向滚动条 */
            max-height: min(560px, calc(100vh - 24px));
            overflow-y: auto;

            /* 自定义滚动条（视觉与全局滚动条变量统一，加深后浅色浮层也可辨） */
            &::-webkit-scrollbar {
                width: 6px;
            }
            &::-webkit-scrollbar-thumb {
                background: var(--el-scrollbar-thumb-color);
                border-radius: 3px;
            }
            &::-webkit-scrollbar-thumb:hover {
                background: var(--el-scrollbar-thumb-hover-color);
            }

            h2 {
                position: relative;
                cursor: default;
                margin: 6px 8px 2px;
                padding: 0 12px;
                height: 38px;
                line-height: 38px;
                font-size: 14px;
                font-weight: 500;
                color: var(--menu-text-color);
                display: flex;
                align-items: center;

                .menu-icon {
                    margin-right: 10px;
                    font-size: 16px;
                    width: 18px;
                    color: var(--menu-icon-color);
                }

                span {
                    flex: 1;
                    overflow: hidden;
                    text-overflow: ellipsis;
                    white-space: nowrap;
                }

                &:hover {
                    background: none;
                    color: var(--menu-text-color);
                }

                .menu-arrow { display: none; }
            }

            :deep(ul) {
                /* 首尾留白：顶部第一个子项与浮层边缘保持间距；
                   子项自身 margin（含 28px / 48px 多级缩进）沿用正常模式深层规则，此处不覆盖 */
                padding: 4px 0 6px;
                margin: 0;
                list-style: none;
            }
        }

        &.selected h1 {
            background-color: var(--menu-active-bg);

            .menu-icon {
                color: var(--menu-active-text);
            }
        }
    }
}

/* ============ 全局组件尺寸跟随（problem #9） ============ */
/* size 通过 ElConfigProvider 联动全站组件，侧栏菜单为自绘结构不自动跟随，
   这里按 themeStore.size 显式调整菜单项高度与字号，与 Element 的 large/default/small 保持一致。 */
.menu-size-large {
    .list-wrap h2 { height: 44px; line-height: 44px; font-size: 15px; }
    .list-wrap :deep(a) { height: 40px; line-height: 40px; font-size: 14px; }
}
.menu-size-small {
    .list-wrap h2 { height: 34px; line-height: 34px; font-size: 13px; }
    .list-wrap :deep(a) { height: 30px; line-height: 30px; font-size: 12px; }
}
/* mini 模式下悬浮面板的尺寸同样跟随 */
.mini.menu-size-large .list-wrap { width: 220px; }
.mini.menu-size-small .list-wrap { width: 180px; }
</style>
