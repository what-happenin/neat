import type { TreeNode } from './tree'
import { describe, expect, it, vi } from 'vitest'
import {
  computeNodeAggregate,
  filterTreeNode,
  normalizeTree,
  recalcSelf,
  setNodeAndDescendants,
  walk,
} from './tree'

/** el-tree Node 的最小结构（本模块只读 childNodes / data） */
interface FakeNode {
  data: TreeNode
  childNodes?: FakeNode[]
}

function makeNode(data: TreeNode, childNodes?: FakeNode[]): FakeNode {
  return { data, childNodes }
}

describe('walk', () => {
  it('先父后子深度遍历每个节点', () => {
    const tree: TreeNode[] = [
      { id: 1, children: [{ id: 2 }, { id: 3, children: [{ id: 4 }] }] },
    ]
    const seen: unknown[] = []
    walk(tree, n => seen.push(n.id))
    expect(seen).toEqual([1, 2, 3, 4])
  })

  it('非数组输入直接返回，不抛异常（防御上游传 null）', () => {
    const cb = vi.fn()
    walk(null as unknown as TreeNode[], cb)
    expect(cb).not.toHaveBeenCalled()
  })
})

describe('setNodeAndDescendants', () => {
  it('级联设置自身、后代与资源的选中态', () => {
    const node: TreeNode = {
      isSelected: false,
      resource: [{ isSelected: false }, { isSelected: false }],
      children: [{ isSelected: false }, { isSelected: false, children: [{ isSelected: false }] }],
    }

    setNodeAndDescendants(node, true)

    expect(node.isSelected).toBe(true)
    expect(node._indeterminate).toBe(false)
    expect((node.resource as TreeNode[]).every(r => r.isSelected)).toBe(true)

    const [first, second] = node.children as TreeNode[]
    expect(first.isSelected).toBe(true)
    expect(second.isSelected).toBe(true)
    expect((second.children as TreeNode[])[0].isSelected).toBe(true)
  })
})

describe('computeNodeAggregate', () => {
  it('无子节点无资源时按自身 isSelected 聚合', () => {
    expect(computeNodeAggregate({ isSelected: true })).toEqual({ any: true, all: true })
    expect(computeNodeAggregate({ isSelected: false })).toEqual({ any: false, all: false })
  })

  it('子节点部分选中 → any=true 且 all=false，并回写子节点状态', () => {
    const parent: TreeNode = { children: [{ isSelected: true }, { isSelected: false }] }

    const state = computeNodeAggregate(parent)

    expect(state).toEqual({ any: true, all: false })
    const [selected, unselected] = parent.children as TreeNode[]
    expect(selected.isSelected).toBe(true)
    expect(selected._indeterminate).toBe(false)
    expect(unselected.isSelected).toBe(false)
    expect(unselected._indeterminate).toBe(false)
  })

  it('资源数组有选中项即视为该节点有选中', () => {
    expect(computeNodeAggregate({ resource: [{ isSelected: true }, { isSelected: false }] }))
      .toEqual({ any: true, all: false })
  })

  it('资源为空数组时回落到自身 isSelected（不把"无资源"当成未选中）', () => {
    expect(computeNodeAggregate({ isSelected: true, resource: [] })).toEqual({ any: true, all: true })
  })
})

describe('recalcSelf', () => {
  it('全选子节点的父节点 → 选中；部分选中的父节点 → 半选', () => {
    const allSelected: TreeNode = { children: [{ isSelected: true }, { isSelected: true }] }
    recalcSelf(allSelected)
    expect(allSelected.isSelected).toBe(true)
    expect(allSelected._indeterminate).toBe(false)

    const partlySelected: TreeNode = { children: [{ isSelected: true }, { isSelected: false }] }
    recalcSelf(partlySelected)
    expect(partlySelected.isSelected).toBe(false)
    expect(partlySelected._indeterminate).toBe(true)
  })
})

describe('normalizeTree', () => {
  it('初始化 isSelected/_indeterminate，并自底向上聚合出父节点状态', () => {
    const tree: TreeNode[] = [
      { title: 'p', children: [{ title: 'a', isSelected: true }, { title: 'b', isSelected: true }] },
      { title: 'q', children: [{ title: 'c', isSelected: true }, { title: 'd' }] },
    ]

    normalizeTree(tree)

    expect(tree[0].isSelected).toBe(true)
    expect(tree[0]._indeterminate).toBe(false)
    expect(tree[1].isSelected).toBe(false)
    expect(tree[1]._indeterminate).toBe(true)
  })
})

describe('filterTreeNode', () => {
  it('空关键字视为匹配（清空搜索框即恢复全部）', () => {
    expect(filterTreeNode('', { title: 'anything' }, makeNode({ title: 'anything' }))).toBe(true)
    expect(filterTreeNode('   ', { title: 'anything' }, makeNode({ title: 'anything' }))).toBe(true)
  })

  it('关键字大小写不敏感，且后代命中时保留父节点', () => {
    const parent = makeNode({ title: 'Group' }, [makeNode({ title: 'Menu B' })])
    expect(filterTreeNode('menu', { title: 'Group' }, parent)).toBe(true)
    expect(filterTreeNode('menu', { title: 'Group' }, makeNode({ title: 'Group' }))).toBe(false)
  })

  it('showCheckedOnly=true 时只保留已选或后代已选的节点', () => {
    const unchecked = makeNode({ title: 'x', isSelected: false })
    expect(filterTreeNode('', { title: 'x', isSelected: false }, unchecked, { showCheckedOnly: true })).toBe(false)

    const parent = makeNode({ title: 'p', isSelected: false }, [makeNode({ title: 'x', isSelected: true })])
    expect(filterTreeNode('', { title: 'p', isSelected: false }, parent, { showCheckedOnly: true })).toBe(true)
  })

  it('资源标题命中关键字也能通过（菜单里的按钮权限项）', () => {
    const data: TreeNode = { title: 'Group', resource: [{ title: 'Btn Export' }] }
    expect(filterTreeNode('export', data, makeNode(data))).toBe(true)
    expect(filterTreeNode('nope', data, makeNode(data))).toBe(false)
  })
})
