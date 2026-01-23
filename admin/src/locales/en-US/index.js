import en from 'element-plus/dist/locale/en.mjs'
import common from './common'

// Auto load all modules under ./modules (System, CMS, Learning, Testing etc.)
const modulesFiles = import.meta.glob('./modules/*.js', { eager: true })
const modules = {}

for (const path in modulesFiles) {
  // Get filename as module name (e.g. ./modules/system.js -> system)
  const moduleName = path.replace(/(.*\/)*([^.]+).js/, '$2')
  modules[moduleName] = modulesFiles[path].default
}

export default {
  el: en,
  common,
  ...modules,
}
