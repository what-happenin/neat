/**
 * 布局与列表页通用常量
 *
 * 目的：把《需求-前端新骨架定稿与组件标准化》里的"标准数值"落成可执行常量，
 * 避免页面再散落 600、[10,20,50] 之类的裸值。
 *
 * 约定：这里只放**跨页面复用的度量与格式**，不放业务字段。
 */

/** 列表默认分页大小 */
export const DEFAULT_PAGE_SIZE = 10

/** 分页每页条数可选项 */
export const PAGE_SIZE_OPTIONS = [10, 20, 50]

/** 弹窗宽度四档（编辑表单统一走这里，不要各页随手写 width） */
export const DIALOG_WIDTH = {
  /** 确认框 / 单字段 */
  sm: 520,
  /** 单列表单 */
  md: 720,
  /** 两列表单 / 字段较多 */
  lg: 880,
  /** 大表单（字段数 ≥ 12，如代码生成的多字段编辑页） */
  xl: 1040,
}

/** 表格时间列统一格式 */
export const TIME_FORMAT = 'YYYY-MM-DD HH:mm:ss'

/** 搜索区 label 宽度 */
export const SEARCH_LABEL_WIDTH = 100

/** 搜索区每行展示的列数（对应 el-col :span="24 / SEARCH_COLS_PER_ROW"） */
export const SEARCH_COLS_PER_ROW = 4

/** 搜索区默认折叠行数 */
export const SEARCH_COLLAPSE_ROWS = 1

/** 表格常用列宽 */
export const TABLE_COL_WIDTH = {
  selection: 50,
  id: 80,
  status: 90,
  time: 180,
  action: 160,
}
