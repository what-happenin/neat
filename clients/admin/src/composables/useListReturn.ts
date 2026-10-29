import type { LocationQueryRaw, RouteLocationNormalizedLoaded } from 'vue-router'
import router from '@/router'

/**
 * 「列表页 → 独立编辑页 → 保存返回」页码保持封装。
 * ------------------------------------------------------------------
 * 背景：列表点「编辑」跳独立页面，保存后 linkUrl 回列表会重新挂载组件，
 * 分页回到第 1 页。统一约定：进入编辑页时把当前页码带到 URL（?page=N），
 * 返回列表时读取恢复 —— 行业常用写法（query 透传，无状态残留、可刷新直达）。
 *
 * 用法：
 *   list.vue：  const { restorePageFromQuery, editPageQuery } = useListPageReturn(route, p)
 *               onMounted(() => { restorePageFromQuery(); ... })
 *               编辑按钮 @click="$nav.linkUrl(`/xxx/edit/${id}`, editPageQuery())"
 *   edit.vue：  const { backToList } = useReturnToList(route, '/xxx/list')
 *               保存成功后 backToList()
 */

/** 与 usePagination 返回的 p（pageIndex/pageSize）兼容的最小形状 */
export interface PageIndexRef {
  pageIndex: number
}

/** 列表侧：挂载时按 ?page=N 恢复分页；生成跳编辑携带页码的 query（第 1 页不传，保持 URL 干净） */
export function useListPageReturn(route: RouteLocationNormalizedLoaded, p: PageIndexRef) {
  /** 编辑器返回时恢复原页码（仅当 URL 携带合法 ?page=N） */
  function restorePageFromQuery() {
    const page = Number(route.query.page)
    if (Number.isInteger(page) && page > 0) {
      p.pageIndex = page
    }
  }

  /** 供「编辑」按钮跳转：返回 query 对象或 undefined（linkUrl 第二参） */
  function editPageQuery(): LocationQueryRaw | undefined {
    return p.pageIndex > 1 ? { page: p.pageIndex } : undefined
  }

  return { restorePageFromQuery, editPageQuery }
}

/** 编辑侧：保存成功后返回列表，并带回来源页码（无则回第 1 页） */
export function useReturnToList(route: RouteLocationNormalizedLoaded, listPath: string) {
  function backToList() {
    const page = route.query.page
    router.push(page ? { path: listPath, query: { page: String(page) } } : { path: listPath })
  }

  return { backToList }
}
