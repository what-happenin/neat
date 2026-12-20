import type { ComputedRef, MaybeRefOrGetter } from 'vue'
import type { RouteLocationRaw } from 'vue-router'
import type { MenuTreeItem } from '@/stores/permission'
import { computed, onActivated, onBeforeUnmount, onDeactivated, shallowRef, toValue, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import { usePermissionStore } from '@/stores/permission'

export interface PageBreadcrumbItem {
  title: string
  to?: RouteLocationRaw
}

const overrideOwnerKey = shallowRef('')
const overrideBreadcrumbs = shallowRef<PageBreadcrumbItem[]>([])

function buildOwnerKey(routeName: string, fullPath: string) {
  return routeName ? `${routeName}:${fullPath}` : fullPath
}

function resolveMenuTitle(menu: MenuTreeItem, translate: (key: string) => string, hasKey: (key: string) => boolean) {
  if (menu.nameKey && hasKey(menu.nameKey))
    return translate(menu.nameKey)

  return menu.text || menu.name || ''
}

export function findMenuPath(
  menus: MenuTreeItem[],
  code: string,
  resolveTitle: (menu: MenuTreeItem) => string,
): PageBreadcrumbItem[] {
  for (const menu of menus) {
    if (menu.code === code) {
      return [{ title: resolveTitle(menu), to: menu.routePath || undefined }]
    }

    if (menu.children?.length) {
      const subPath = findMenuPath(menu.children, code, resolveTitle)
      if (subPath.length > 0) {
        return [{ title: resolveTitle(menu), to: menu.routePath || undefined }, ...subPath]
      }
    }
  }

  return []
}

export function usePageBreadcrumbs(source: MaybeRefOrGetter<PageBreadcrumbItem[]>) {
  const route = useRoute()
  const isActive = shallowRef(true)
  const ownerKey = computed(() => buildOwnerKey(String(route.name || ''), route.fullPath))

  watch(
    [ownerKey, () => toValue(source)],
    ([currentOwner, items]) => {
      if (!isActive.value)
        return

      if (items.length > 0) {
        overrideOwnerKey.value = currentOwner
        overrideBreadcrumbs.value = [...items]
        return
      }

      if (overrideOwnerKey.value === currentOwner) {
        overrideOwnerKey.value = ''
        overrideBreadcrumbs.value = []
      }
    },
    { immediate: true, deep: true },
  )

  onActivated(() => {
    isActive.value = true
    const items = toValue(source)
    if (items.length > 0) {
      overrideOwnerKey.value = ownerKey.value
      overrideBreadcrumbs.value = [...items]
    }
  })

  onDeactivated(() => {
    isActive.value = false
    if (overrideOwnerKey.value === ownerKey.value) {
      overrideOwnerKey.value = ''
      overrideBreadcrumbs.value = []
    }
  })

  onBeforeUnmount(() => {
    if (overrideOwnerKey.value === ownerKey.value) {
      overrideOwnerKey.value = ''
      overrideBreadcrumbs.value = []
    }
  })
}

export function useLayoutBreadcrumbs(): ComputedRef<PageBreadcrumbItem[]> {
  const route = useRoute()
  const permissionStore = usePermissionStore()
  const { t, te } = useI18n()

  const ownerKey = computed(() => buildOwnerKey(String(route.name || ''), route.fullPath))

  return computed(() => {
    if (overrideOwnerKey.value === ownerKey.value && overrideBreadcrumbs.value.length > 0)
      return overrideBreadcrumbs.value

    const routeName = String(route.name || '')
    if (!routeName)
      return []

    return findMenuPath(
      permissionStore.menuList,
      routeName,
      menu => resolveMenuTitle(menu, t, te),
    )
  })
}
