import type { PageMetaDatum } from '@uni-helper/vite-plugin-uni-pages'
import { pages } from '@/pages.json'

/**
 * 首页路径：通过 pages.json 里面 type 为 home 的页面获取，如果没有则默认第一个页面。
 * 通常为 /pages/index/index。
 *
 * 单独放在 constants 模块的原因：utils/index.ts 顶层 import 了 @/tabbar/store，
 * 而 tabbar/store 顶层又需要 HOME_PAGE —— 若 HOME_PAGE 仍留在 utils 里会形成循环引用，
 * 导致 ESM 在 HOME_PAGE 尚未初始化时就被 tabbar/store 取用（运行时报 Cannot access before initialization）。
 * 抽到独立无依赖模块后，utils 与 tabbar/store 都从这里取，环被切断。
 */
export const HOME_PAGE = `/${(pages as PageMetaDatum[]).find(page => page.type === 'home')?.path || (pages as PageMetaDatum[])[0].path}`
