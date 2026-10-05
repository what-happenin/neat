import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import common from './common'

/** 语言包模块名提取：'./modules/system.ts' -> 'system' */
const MODULE_NAME_RE = /(.*\/)*([^.]+)\.ts$/

/** eager glob 的返回形状：{ 模块路径: { default: 语言包对象 } } */
interface LocaleModule { default: Record<string, unknown> }

// 自动导入 modules 下的所有模块 (System, CMS, Learning, Testing etc.)
const modulesFiles = import.meta.glob('./modules/*.ts', { eager: true }) as Record<string, LocaleModule>
const modules: Record<string, unknown> = {}

for (const path in modulesFiles) {
  // 获取文件名作为模块名 (e.g. ./modules/system.ts -> system)
  const moduleName = path.replace(MODULE_NAME_RE, '$2')
  modules[moduleName] = modulesFiles[path].default
}

export default {
  el: zhCn,
  common,
  ...modules,
}
