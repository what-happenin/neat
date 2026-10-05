<script setup>
import { ElCollapseTransition } from 'element-plus'
import { h, onMounted, reactive, resolveComponent, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'

const props = defineProps({
  mini: { type: Boolean, default: false },
  selected: { type: String, default: null },
  data: { type: Array, default: () => [] },
})

const router = useRouter()
const route = useRoute()
const datas = reactive({
  isLoad: true,
  listData: [],
})

// 检查是否为 iconfont 类名
function isIconFont(icon) {
  return icon && icon.includes('iconfont')
}

const EXPAND_STATE_KEY = 'neat_admin_menu_expanded_ids'

// 辅助函数：获取展开的菜单ID列表
function getExpandedIds() {
  try {
    const json = localStorage.getItem(EXPAND_STATE_KEY)
    return json ? JSON.parse(json) : []
  }
  catch (e) {
    return []
  }
}

// 辅助函数：保存展开状态
function saveExpandState(id, isExpand) {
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

  localStorage.setItem(EXPAND_STATE_KEY, JSON.stringify(ids))
}

// 递归树节点组件
function TreeNode(props) {
  // 处理 props (支持 rootItem 的驼峰和短横线命名)
  const item = props.item
  const rootItem = props.rootItem || props['root-item']
  const siblings = props.siblings || []

  const visibleChildren = item.children ? item.children.filter(c => !c.isHidden) : []
  const hasChildren = visibleChildren.length > 0

  // 图标渲染
  const renderNodeIcon = (icon) => {
    if (icon && icon.includes('iconfont')) {
      return h('i', { class: icon })
    }
    else if (icon) {
      const comp = resolveComponent(icon)
      return h(comp, { class: 'el-icon', style: { width: '1.2em', height: '1.2em', verticalAlign: 'middle', marginRight: '5px' } })
    }
    return h('i', { class: hasChildren ? 'iconfont icon-folder' : 'iconfont icon-file' })
  }

  return h('li', [
    h('a', {
      class: {
        'selected': !hasChildren && item.isSelected,
        // 有子项的节点位于“当前选中项”的祖先链上时，走弱高亮（加粗 + 主色文字，不加底色）
        'is-ancestor': hasChildren && item.isAncestorOfSelected,
      },
      onClick: (e) => {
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
      renderNodeIcon(item.icon),
      h('span', item.text),
      hasChildren
        ? h('b', {
            class: ['iconfont', 'icon-arrow-down', item.isExpand ? 'is-expand' : ''],
          })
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
function onRootClick(item, index) {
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
    // 保存当前激活的根节点 ID
    localStorage.setItem('active_root_menu_id', item.id)
  }
}

function onSelect(rootItem, item) {
  // 清除所有选中状态
  clearSelection(datas.listData)

  // 设置选中状态：叶子 + 一级分组（一级用于 Mini 模式与分组标题样式）
  item.isSelected = true
  rootItem.isSelected = true
  // 标记整条祖先链，让各级父菜单都能显示“含选中后代”的高亮
  markAncestors(datas.listData, item)

  // 构建 URL
  let linkUrl = item.href
  if (linkUrl && item.channelId > 0) {
    // 智能替换参数或追加ID
    if (linkUrl.includes(':channelId') || linkUrl.includes(':id')) {
      linkUrl = linkUrl.replace(/:channelId(\(.*\))?/, item.channelId)
        .replace(/:id(\(.*\))?/, item.channelId)
    }
    else {
      linkUrl += `/${item.channelId}`
    }
  }

  // 存储并跳转
  if (linkUrl) {
    localStorage.setItem('neat_admin_menu_url', linkUrl)
    router.push(linkUrl)
  }
}

function clearSelection(list) {
  list.forEach((item) => {
    item.isSelected = false
    item.isAncestorOfSelected = false
    if (item.children)
      clearSelection(item.children)
  })
}

// 标记 target 的所有祖先（含一级分组），供父菜单“含选中后代”的高亮使用
function markAncestors(list, target) {
  for (const node of list) {
    if (node === target)
      return true
    if (node.children && markAncestors(node.children, target)) {
      node.isAncestorOfSelected = true
      return true
    }
  }
  return false
}

// 根据 URL 选中逻辑
function selectUrl(list, href) {
  // 移除 query 参数，只匹配 path，统一转换为小写以忽略大小写差异
  const targetPath = href.split('?')[0].toLowerCase()

  for (const item of list) {
    let linkUrl = item.href
    if (linkUrl && item.channelId > 0)
      linkUrl += `/${item.channelId}`

    const currentPath = linkUrl ? linkUrl.toLowerCase() : ''

    // 找到匹配 (忽略 query 参数)
    // 只要 URL 匹配即可，不再强制要求是叶子节点（因为列表页可能包含隐藏的编辑页子节点）
    if (currentPath === targetPath) {
      item.isSelected = true

      // 找到父节点并展开
      expandParents(datas.listData, item)
      return true
    }

    // 递归回溯时把沿途节点都标记为“含选中后代”
    if (item.children && selectUrl(item.children, href)) { // 递归传递原始 href (内部会再次处理)
      item.isAncestorOfSelected = true
      return true
    }
  }
  return false
}

function expandParents(list, targetItem) {
  // 查找路径辅助函数
  const findPath = (nodes, target, path = []) => {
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

  const path = findPath(list, targetItem)
  if (path) {
    path.forEach((node) => {
      node.isExpand = true
      // 同步保存到 LocalStorage
      saveExpandState(node.id, true)
      if (node.parentId === 0)
        node.isSelected = true
    })
    // 保存当前激活的根节点 ID
    if (path.length > 0) {
      localStorage.setItem('active_root_menu_id', path[0].id)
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
  const restoreExpand = (nodes) => {
    const expandedIds = getExpandedIds()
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
  let href = route.path
  if (!href || href === '/') {
    // 如果当前是根路径，尝试从 localStorage 获取（可选，或者是默认首页）
    href = localStorage.getItem('neat_admin_menu_url')
  }

  // 先清除选中状态
  clearSelection(datas.listData)

  if (href) {
    const found = selectUrl(datas.listData, href)
    if (!found && datas.listData.length > 0) {
      // 如果没找到 URL 的回退逻辑
      // datas.listData[0].isExpand = true
    }
  }
  else if (datas.listData.length > 0) {
    datas.listData[0].isExpand = true
  }
  datas.isLoad = false
}

watch(() => props.data, (val) => {
  console.log('props.data', val)
  datas.listData = val
  initData()
}, { immediate: true })

// 监听路由变化，自动更新选中状态
watch(() => route.path, (val) => {
  initData()
})

onMounted(() => {
  if (props.data && props.data.length > 0) {
    datas.listData = props.data
    initData()
  }
})
</script>

<template>
  <div :class="{ mini }">
    <div
      v-for="(item, index) in datas.listData"
      :key="item.id"
      class="list-group"
      :class="{ selected: item.isSelected }"
    >
      <!-- Mini 模式图标 -->
      <h1 :title="item.text" @click="onRootClick(item, index)">
        <i v-if="isIconFont(item.icon)" :class="item.icon" />
        <component :is="item.icon" v-else-if="item.icon" class="el-icon" />
        <i v-else class="iconfont icon-folder" />
      </h1>

      <!-- 正常模式 -->
      <div class="list-wrap">
        <h2 @click="onRootClick(item, index)">
          <i v-if="isIconFont(item.icon)" :class="item.icon" />
          <component :is="item.icon" v-else-if="item.icon" class="el-icon" />
          <i v-else class="iconfont icon-folder" />
          <span>{{ item.text }}</span>
          <b
            v-if="item.children && item.children.some(c => !c.isHidden)"
            class="iconfont icon-arrow-down"
            :style="{ transform: item.isExpand ? 'rotate(180deg)' : 'rotate(0deg)' }"
          />
        </h2>

        <ElCollapseTransition>
          <ul v-show="item.isExpand">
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
    background-color: var(--menu-bg-color);
    border-radius: 4px;
    margin-bottom: 4px; /* 减小一级菜单间距 */
    transition: all 0.3s ease;

    &.selected {
        /* background-color: var(--menu-active-bg); 移除父级背景高亮 */
        /* color: var(--menu-active-text); */
    }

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

        /* 二级菜单标题 (实际上是一级菜单的展开头) */
        h2 {
            margin: 0;
            padding: 0 20px;
            height: 46px; /* 减小高度 */
            line-height: 46px;
            font-size: 14px;
            font-weight: normal;
            cursor: pointer;
            color: var(--menu-text-color);
            transition: all .3s;
            display: flex;
            align-items: center;

            i, .el-icon {
                margin-right: 10px;
                font-size: 16px;
                width: 24px;
                text-align: center;
                color: var(--menu-icon-color);
            }

            span {
                flex: 1;
            }

            b {
                font-weight: normal;
                font-size: 12px;
                transition: transform .3s;
                color: var(--menu-text-secondary);
            }

            &:hover {
                background-color: var(--menu-hover-bg);
                color: var(--menu-primary-color);

                i, .el-icon {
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

                a {
                    display: block;
                    padding: 0 20px 0 54px;
                    height: 40px;
                    line-height: 40px;
                    color: var(--menu-text-color);
                    font-size: 14px; /* 增大字体 */
                    overflow: hidden;
                    text-overflow: ellipsis;
                    white-space: nowrap;
                    text-decoration: none;
                    transition: all .3s;
                    cursor: pointer;
                    display: flex;
                    align-items: center;

                    i, .el-icon {
                        margin-right: 5px;
                        color: var(--menu-text-secondary);
                    }

                    span {
                        flex: 1;
                    }

                    /* 展开指示器：与一级菜单统一为同一个箭头图标 */
                    b {
                        font-size: 12px;
                        font-weight: normal;
                        color: var(--menu-text-secondary);
                        transition: transform .3s;

                        &.is-expand {
                            transform: rotate(180deg);
                        }
                    }

                    &:hover {
                        color: var(--menu-primary-color);
                        background-color: var(--menu-hover-bg);

                        i, .el-icon {
                            color: var(--menu-primary-color);
                        }
                    }

                    &.selected {
                        position: relative;
                        color: var(--menu-active-text);
                        background-color: var(--menu-active-bg);
                        font-weight: 500; /* 加粗当前选中项 */

                        /* 左侧色条：选中态独有的标记，hover 不会出现 */
                        &::before {
                            content: '';
                            position: absolute;
                            top: 6px;
                            bottom: 6px;
                            left: 0;
                            width: 3px;
                            border-radius: 0 2px 2px 0;
                            background-color: var(--menu-active-bar);
                        }

                        i, .el-icon {
                            color: var(--menu-active-text);
                        }
                    }

                    /* 祖先链弱高亮：只加粗 + 文字/图标转主色，不加底色。
                       与当前项的“底色 + 左侧色条”拉开层级差。 */
                    &.is-ancestor {
                        color: var(--menu-primary-color);
                        font-weight: 600;

                        i, .el-icon {
                            color: var(--menu-primary-color);
                        }
                    }
                }

                /* 多级嵌套缩进 */
                ul li a {
                    padding-left: 74px;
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

            i, .el-icon {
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
            margin: 0;
            padding: 13px 0;
            text-align: center;
            cursor: pointer;

            i, .el-icon {
                font-size: 20px;
                color: var(--menu-text-color);
                width: 20px;
                height: 20px;
            }

            &:hover {
                background-color: var(--menu-hover-bg);

                i, .el-icon {
                    color: var(--menu-primary-color);
                }
            }
        }

        .list-wrap {
            display: none;
            position: absolute;
            left: 46px;
            top: 0;
            width: 200px;
            background: var(--menu-bg-color);
            box-shadow: 0 2px 12px 0 rgba(0,0,0,.1);
            z-index: 9999;
            border-radius: 0 4px 4px 0;

            h2 {
                cursor: default;

                &:hover {
                    background: none;
                    color: var(--menu-text-color);
                }

                b { display: none; }
            }

            :deep(ul) { display: block !important; }
        }

        &:hover {
            .list-wrap {
                display: block;
            }
        }

        &.selected h1 {
            background-color: var(--menu-active-bg);

            i, .el-icon {
                color: var(--menu-active-text);
            }
        }
    }
}
</style>
