/**
 * 枚举 i18n 映射（P0-2 种子/枚举数据多语言）
 *
 * 后端 `/api/admin/system/common/enums/{name}` 下发的 label 为中文（Description），
 * 切 en-US 后依然显示中文。本模块建立「枚举值 → i18n key 后缀」的静态映射，
 * 页面渲染时改用 `t('模块.xx.${key}')` 取词条（与登录日志页 loginType 的标杆做法一致）。
 * 注意：tagType 为 el-tag 的 type（success/warning/danger/info），不属于文案无需翻译。
 */

/** 用户账户状态（后端 UserAccountStatus：0=正常 1=待验证 2=待审核 3=禁用）→ identity.user.accountStatus. */
export const USER_ACCOUNT_STATUS_META: { value: number, key: string, tagType: string }[] = [
  { value: 0, key: 'normal', tagType: 'success' },
  { value: 1, key: 'pendingVerification', tagType: 'warning' },
  { value: 2, key: 'pendingReview', tagType: 'warning' },
  { value: 3, key: 'disable', tagType: 'danger' },
]

/** 数据范围（后端 DataScopeMode：1=全部 2=本部门及以下 3=本部门 4=仅本人 5=自定义）→ identity.role.dataScopes. */
export const DATA_SCOPE_META: { value: number, key: string }[] = [
  { value: 1, key: 'all' },
  { value: 2, key: 'deptAndChild' },
  { value: 3, key: 'dept' },
  { value: 4, key: 'self' },
  { value: 5, key: 'custom' },
]

/** 根据枚举值与映射表取 i18n key 后缀；未命中返回空串（调用方自行兜底） */
export function findEnumI18nKey(
  meta: { value: number, key: string }[],
  val: unknown,
): string {
  return meta.find(m => m.value === val)?.key ?? ''
}

/** 根据枚举值与映射表取 tagType；未命中返回默认 info */
export function findEnumTagType(
  meta: { value: number, key: string, tagType: string }[],
  val: unknown,
): string {
  return meta.find(m => m.value === val)?.tagType ?? 'info'
}
