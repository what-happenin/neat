import en from 'element-plus/dist/locale/en.mjs'
import common from './common'

/** 语言包模块名提取：'./modules/system.ts' -> 'system' */
const MODULE_NAME_RE = /(.*\/)*([^.]+)\.ts$/

/** eager glob 的返回形状：{ 模块路径: { default: 语言包对象 } } */
interface LocaleModule { default: Record<string, unknown> }

// Auto load all modules under ./modules (System, CMS, Learning, Testing etc.)
const modulesFiles = import.meta.glob('./modules/*.ts', { eager: true }) as Record<string, LocaleModule>
const modules: Record<string, unknown> = {}

for (const path in modulesFiles) {
  // Get filename as module name (e.g. ./modules/system.ts -> system)
  const moduleName = path.replace(MODULE_NAME_RE, '$2')
  modules[moduleName] = modulesFiles[path].default
}

export default {
  el: en,
  common,
  ...modules,
}
