import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import common from './common'

// 自动导入 modules 下的所有模块 (System, CMS, Learning, Testing etc.)
const modulesFiles = import.meta.glob('./modules/*.js', { eager: true })
const modules = {}

for (const path in modulesFiles) {
  // 获取文件名作为模块名 (e.g. ./modules/system.js -> system)
  const moduleName = path.replace(/(.*\/)*([^.]+).js/, '$2')
  modules[moduleName] = modulesFiles[path].default
}

export default {
  el: zhCn,
  common,
  ...modules,
}
