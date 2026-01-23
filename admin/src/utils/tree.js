/**
 * 树形结构通用工具类
 * 封装常用的树形数据处理方法，如遍历、状态计算、过滤等
 */

/**
 * 深度遍历树节点
 * @param {Array} nodes 节点数组
 * @param {Function} cb 回调函数 (node) => {}
 * @param {string} childrenKey 子节点键名，默认 'children'
 */
export function walk(nodes = [], cb, childrenKey = 'children') {
  if (!Array.isArray(nodes))
    return
  nodes.forEach((n) => {
    cb && cb(n)
    if (Array.isArray(n[childrenKey]) && n[childrenKey].length) {
      walk(n[childrenKey], cb, childrenKey)
    }
  })
}

/**
 * 让一个节点及其所有后代（含资源）选中/取消
 * @param {object} nodeData 节点数据
 * @param {boolean} val 选中状态
 * @param {string} childrenKey 子节点键名
 * @param {string} resourceKey 资源键名 (可选)
 */
export function setNodeAndDescendants(nodeData, val, childrenKey = 'children', resourceKey = 'resource') {
  nodeData.isSelected = !!val
  nodeData._indeterminate = false
  // 处理资源(如果存在)
  if (resourceKey && Array.isArray(nodeData[resourceKey])) {
    nodeData[resourceKey].forEach(r => r.isSelected = !!val)
  }
  // 递归处理子节点
  if (Array.isArray(nodeData[childrenKey]) && nodeData[childrenKey].length) {
    nodeData[childrenKey].forEach(ch => setNodeAndDescendants(ch, val, childrenKey, resourceKey))
  }
}

/**
 * 计算某节点的选中聚合状态（含资源与子节点）
 * @param {object} nodeData 节点数据
 * @param {string} childrenKey 子节点键名
 * @param {string} resourceKey 资源键名
 * @returns {object} { any: Boolean, all: Boolean }
 */
export function computeNodeAggregate(nodeData, childrenKey = 'children', resourceKey = 'resource') {
  let any = false
  let all = true

  // 1. 检查资源项状态
  if (resourceKey && Array.isArray(nodeData[resourceKey]) && nodeData[resourceKey].length) {
    const resAny = nodeData[resourceKey].some(r => !!r.isSelected)
    const resAll = nodeData[resourceKey].every(r => !!r.isSelected)
    any = any || resAny
    all = all && resAll
  }

  // 2. 检查子节点状态
  if (Array.isArray(nodeData[childrenKey]) && nodeData[childrenKey].length) {
    const childStates = nodeData[childrenKey].map((ch) => {
      // 递归计算子节点
      const st = computeNodeAggregate(ch, childrenKey, resourceKey)
      // 同步更新子节点的自身状态（这一步通常是业务逻辑，但也放在这里方便聚合）
      ch.isSelected = st.all
      ch._indeterminate = st.any && !st.all
      return st
    })
    const childAny = childStates.some(st => st.any)
    const childAll = childStates.every(st => st.all)
    any = any || childAny
    all = all && childAll
  }
  else {
    // 叶子节点若无资源，使用自身 isSelected
    if (!resourceKey || !nodeData[resourceKey] || !nodeData[resourceKey].length) {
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
export function recalcSelf(nodeData, childrenKey = 'children', resourceKey = 'resource') {
  const { any, all } = computeNodeAggregate(nodeData, childrenKey, resourceKey)
  nodeData.isSelected = all
  nodeData._indeterminate = any && !all
}

/**
 * 树节点过滤逻辑
 * @param {string} value 过滤关键字
 * @param {object} data 当前节点数据
 * @param {object} node el-tree的Node对象 (用于获取childNodes)
 * @param {object} options 配置项 { showCheckedOnly: Boolean, childrenKey: 'children', resourceKey: 'resource', titleKey: 'title' }
 * @returns {boolean} 是否匹配
 */
export function filterTreeNode(value, data, node, options = {}) {
  const {
    showCheckedOnly = false,
    childrenKey = 'children',
    resourceKey = 'resource',
    titleKey = 'title',
  } = options

  const text = (value || '').toString().trim().toLowerCase()

  // 1. 判断自身是否匹配关键字
  // (1) 标题包含
  const titleMatch = data[titleKey] && data[titleKey].toLowerCase().includes(text)
  // (2) 资源包含 (如果有资源)
  const resourceMatch = resourceKey && Array.isArray(data[resourceKey])
    && data[resourceKey].some(r => (r[titleKey] || '').toLowerCase().includes(text))

  const selfMatch = !text || titleMatch || resourceMatch

  // 2. 判断是否满足"仅显示已选"
  const hasResourceSelected = resourceKey && Array.isArray(data[resourceKey])
    && data[resourceKey].some(r => !!r.isSelected)
  const selfSelected = !!data.isSelected || hasResourceSelected

  // 若需要仅显示已选，则自身或后代必须有选中
  let passSelected = !showCheckedOnly || selfSelected
  // 如果自身不满足已选条件，看看后代是否满足 (通过 el-tree node.childNodes 检查)
  if (!passSelected && node && Array.isArray(node.childNodes)) {
    passSelected = node.childNodes.some(cn => filterTreeNode(value, cn.data, cn, options))
  }

  // 3. 关键字匹配：自身或后代任一匹配即可
  let passKeyword = selfMatch
  if (!passKeyword && node && Array.isArray(node.childNodes)) {
    passKeyword = node.childNodes.some(cn => filterTreeNode(value, cn.data, cn, options))
  }

  return passSelected && passKeyword
}

/**
 * 树数据标准化：初始化 isSelected / _indeterminate 字段
 * @param {Array} nodes 节点数组
 * @param {string} childrenKey
 * @param {string} resourceKey
 */
export function normalizeTree(nodes, childrenKey = 'children', resourceKey = 'resource') {
  // 1. 初始化字段
  walk(nodes, (n) => {
    if (typeof n.isSelected === 'undefined')
      n.isSelected = false
    if (typeof n._indeterminate === 'undefined')
      n._indeterminate = false
    if (resourceKey && Array.isArray(n[resourceKey])) {
      n[resourceKey].forEach((r) => {
        if (typeof r.isSelected === 'undefined')
          r.isSelected = false
      })
    }
  }, childrenKey)

  // 2. 自底向上聚合一次，确保初始状态正确
  // 注意：walk是前序遍历，这里为了聚合，其实最好是后序遍历。
  // 但 computeNodeAggregate 内部是递归调用的（即包含深度优先），
  // 所以只要对顶层节点调用 recalcSelf 即可触发递归计算。
  // 为了简单起见，这里直接遍历所有节点调用 recalcSelf 也是可以的（虽然有重复计算），
  // 或者只对根节点调用（但 walk 是遍历所有）。
  // 优化：recalcSelf 内部本身就是递归计算子节点的 aggregate。
  // 如果我们在 walk 中调用 recalcSelf，那么每个节点都会触发一次深度遍历。
  // 实际上，computeNodeAggregate 只要从根节点调用一次即可。
  // 现有的 edit.vue 实现是 walk 调用 recalcSelf，这意味着 O(N*Depth)。
  // 考虑到树通常不大，可以保持兼容。
  walk(nodes, (n) => {
    recalcSelf(n, childrenKey, resourceKey)
  }, childrenKey)
}
