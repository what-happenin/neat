/**
 * 树形结构通用工具类
 * 封装常用的树形数据处理方法，如遍历、状态计算、过滤等
 */

/**
 * 树节点通用形状：允许承载任意业务字段，选中态以可选字段表达
 */
export interface TreeNode {
  isSelected?: boolean
  _indeterminate?: boolean
  [key: string]: unknown
}

/** el-tree 的 Node 对象（本模块仅使用 childNodes / data 两个字段） */
interface ElTreeNode {
  data: TreeNode
  childNodes?: ElTreeNode[]
}

/**
 * 深度遍历树节点
 * @param {Array} nodes 节点数组
 * @param {Function} cb 回调函数 (node) => {}
 * @param {string} childrenKey 子节点键名，默认 'children'
 */
export function walk(nodes: TreeNode[], cb: (node: TreeNode) => void, childrenKey = 'children'): void {
  if (!Array.isArray(nodes))
    return
  nodes.forEach((n) => {
    cb && cb(n)
    const children = n[childrenKey]
    if (Array.isArray(children) && children.length)
      walk(children, cb, childrenKey)
  })
}

/**
 * 让一个节点及其所有后代（含资源）选中/取消
 * @param {object} nodeData 节点数据
 * @param {boolean} val 选中状态
 * @param {string} childrenKey 子节点键名
 * @param {string} resourceKey 资源键名 (可选)
 */
export function setNodeAndDescendants(nodeData: TreeNode, val: boolean, childrenKey = 'children', resourceKey = 'resource'): void {
  nodeData.isSelected = !!val
  nodeData._indeterminate = false
  // 处理资源(如果存在)
  const resources = resourceKey ? nodeData[resourceKey] : undefined
  if (Array.isArray(resources)) {
    resources.forEach((r: TreeNode) => r.isSelected = !!val)
  }
  // 递归处理子节点
  const children = nodeData[childrenKey]
  if (Array.isArray(children) && children.length) {
    children.forEach((ch: TreeNode) => setNodeAndDescendants(ch, val, childrenKey, resourceKey))
  }
}

/**
 * 计算某节点的选中聚合状态（含资源与子节点）
 * @param {object} nodeData 节点数据
 * @param {string} childrenKey 子节点键名
 * @param {string} resourceKey 资源键名
 * @returns {object} { any: Boolean, all: Boolean }
 */
export function computeNodeAggregate(nodeData: TreeNode, childrenKey = 'children', resourceKey = 'resource'): { any: boolean, all: boolean } {
  let any = false
  let all = true

  // 1. 检查资源项状态
  const resources = resourceKey ? nodeData[resourceKey] : undefined
  if (Array.isArray(resources) && resources.length) {
    const resAny = resources.some((r: TreeNode) => !!r.isSelected)
    const resAll = resources.every((r: TreeNode) => !!r.isSelected)
    any = any || resAny
    all = all && resAll
  }

  // 2. 检查子节点状态
  const children = nodeData[childrenKey]
  if (Array.isArray(children) && children.length) {
    const childStates = children.map((ch: TreeNode) => {
      // 递归计算子节点
      const st = computeNodeAggregate(ch, childrenKey, resourceKey)
      // 同步更新子节点的自身状态（这一步通常是业务逻辑，但也放在这里方便聚合）
      ch.isSelected = st.all
      ch._indeterminate = st.any && !st.all
      return st
    })
    const childAny = childStates.some((st: { any: boolean }) => st.any)
    const childAll = childStates.every((st: { all: boolean }) => st.all)
    any = any || childAny
    all = all && childAll
  }
  else {
    // 叶子节点若无资源，使用自身 isSelected
    const res = nodeData[resourceKey]
    const resIsNonEmptyArray = Array.isArray(res) && res.length > 0
    if (!resourceKey || !res || !resIsNonEmptyArray) {
      any = any || !!nodeData.isSelected
      all = all && !!nodeData.isSelected
    }
  }

  return { any, all }
}

/**
 * 仅重算当前节点（不级联后代），用于资源变化或子节点变化后回流
 * @param {object} nodeData 节点数据
 * @param {string} childrenKey 子节点键名
 * @param {string} resourceKey 资源键名
 */
export function recalcSelf(nodeData: TreeNode, childrenKey = 'children', resourceKey = 'resource'): void {
  const { any, all } = computeNodeAggregate(nodeData, childrenKey, resourceKey)
  nodeData.isSelected = all
  nodeData._indeterminate = any && !all
}

export interface FilterTreeOptions {
  showCheckedOnly?: boolean
  childrenKey?: string
  resourceKey?: string
  titleKey?: string
}

/**
 * 树节点过滤逻辑
 * @param {string} value 过滤关键字
 * @param {object} data 当前节点数据
 * @param {object} node el-tree的Node对象 (用于获取childNodes)
 * @param {object} options 配置项 { showCheckedOnly: Boolean, childrenKey: 'children', resourceKey: 'resource', titleKey: 'title' }
 * @returns {boolean} 是否匹配
 */
export function filterTreeNode(value: string, data: TreeNode, node: ElTreeNode, options: FilterTreeOptions = {}): boolean {
  const {
    showCheckedOnly = false,
    // 说明：childrenKey 在此不消费——递归依赖 el-tree 已构建的 node.childNodes，
    // 不通过 data[childrenKey] 自行遍历，因此无需从 options 解构（接口字段保留以兼容调用方）。
    resourceKey = 'resource',
    titleKey = 'title',
  } = options

  const text = (value || '').toString().trim().toLowerCase()

  // 1. 判断自身是否匹配关键字
  // (1) 标题包含
  const title = data[titleKey] as string | undefined
  const titleMatch = title && title.toLowerCase().includes(text)
  // (2) 资源包含 (如果有资源)
  const resources = resourceKey ? data[resourceKey] : undefined
  const resourceMatch = resourceKey && Array.isArray(resources)
    && resources.some((r: TreeNode) => ((r[titleKey] as string | undefined) || '').toLowerCase().includes(text))

  const selfMatch = !text || titleMatch || resourceMatch

  // 2. 判断是否满足"仅显示已选"
  const hasResourceSelected = resourceKey && Array.isArray(resources)
    && resources.some((r: TreeNode) => !!r.isSelected)
  const selfSelected = !!data.isSelected || hasResourceSelected

  // 若需要仅显示已选，则自身或后代必须有选中
  let passSelected = !showCheckedOnly || selfSelected
  // 如果自身不满足已选条件，看看后代是否满足 (通过 el-tree node.childNodes 检查)
  if (!passSelected && node && Array.isArray(node.childNodes)) {
    passSelected = node.childNodes.some((cn: ElTreeNode) => filterTreeNode(value, cn.data, cn, options))
  }

  // 3. 关键字匹配：自身或后代任一匹配即可
  let passKeyword = selfMatch
  if (!passKeyword && node && Array.isArray(node.childNodes)) {
    passKeyword = node.childNodes.some((cn: ElTreeNode) => filterTreeNode(value, cn.data, cn, options))
  }

  // selfMatch 的 titleMatch 在 title 缺失时会得到 undefined，故此处强制布尔化，
  // 保证任何分支都返回严格 boolean（作为过滤条件时真值语义不变）。
  return !!(passSelected && passKeyword)
}

/**
 * 树数据标准化：初始化 isSelected / _indeterminate 字段
 * @param {Array} nodes 节点数组
 * @param {string} childrenKey
 * @param {string} resourceKey
 */
export function normalizeTree(nodes: TreeNode[], childrenKey = 'children', resourceKey = 'resource'): void {
  // 1. 初始化字段
  walk(nodes, (n) => {
    if (typeof n.isSelected === 'undefined')
      n.isSelected = false
    if (typeof n._indeterminate === 'undefined')
      n._indeterminate = false
    const resources = resourceKey ? n[resourceKey] : undefined
    if (Array.isArray(resources)) {
      resources.forEach((r: TreeNode) => {
        if (typeof r.isSelected === 'undefined')
          r.isSelected = false
      })
    }
  }, childrenKey)

  // 2. 自底向上聚合一次，确保初始状态正确
  walk(nodes, (n) => {
    recalcSelf(n, childrenKey, resourceKey)
  }, childrenKey)
}
