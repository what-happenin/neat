import { defineConfig } from 'vitepress'
import { fileURLToPath } from 'url'
import { dirname, resolve, join, sep } from 'path'
import fs from 'fs'

const __filename = fileURLToPath(import.meta.url)
const __dirname = dirname(__filename)
const docsDir = resolve(__dirname, '..')

// Helper: 递归生成侧边栏
function getSidebarItems(relativePath) {
  const fullPath = join(docsDir, relativePath)
  if (!fs.existsSync(fullPath)) return []

  const items = []
  const files = fs.readdirSync(fullPath, { withFileTypes: true })

  // 简单的排序：文件夹优先，然后按名称排序
  files.sort((a, b) => {
    if (a.isDirectory() && !b.isDirectory()) return -1
    if (!a.isDirectory() && b.isDirectory()) return 1
    return a.name.localeCompare(b.name)
  })

  for (const file of files) {
    if (file.name.startsWith('.')) continue
    
    // 忽略一些特定的目录或文件
    if (['images', 'assets', 'img'].includes(file.name.toLowerCase())) continue

    const itemPath = join(relativePath, file.name).replace(/\\/g, '/')

    if (file.isDirectory()) {
      const children = getSidebarItems(itemPath)
      if (children.length > 0) {
        items.push({
          text: file.name,
          collapsed: true,
          items: children
        })
      }
    } else if (file.name.endsWith('.md')) {
      // 移除 .md 后缀
      const name = file.name.replace(/\.md$/, '')
      // 忽略 index.md 或 readme.md (通常作为目录的入口，不放在子项里，除非需要)
      if (name.toLowerCase() === 'index' || name.toLowerCase() === 'readme') {
          // 可选：如果希望 readme 显示为 "概述" 或其他名字，可以特殊处理
          items.unshift({
              text: '概述',
              link: '/' + itemPath.replace(/\.md$/, '')
          })
      } else {
          items.push({
            text: name,
            link: '/' + itemPath.replace(/\.md$/, '')
          })
      }
    }
  }

  return items
}

export default defineConfig({
  title: "Neat Template",
  description: "企业级全栈开发模版文档中心",
  lang: 'zh-CN',
  
  // 忽略死链接检查 (因为很多文档可能还在迁移中)
  ignoreDeadLinks: true,

  themeConfig: {
    logo: '/logo.png',
    siteTitle: 'Neat Template',
    
    // 开启本地搜索
    search: {
      provider: 'local'
    },

    nav: [
      { text: '指南', link: '/guide/getting-started' },
      { text: '开发规范', link: '/05-organized/01-dev-standards/01-项目核心开发原则' },
      { text: '运维手册', link: '/05-organized/02-ops-manual/readme' },
      { text: '架构设计', link: '/05-organized/03-arch-design/data-access/01-architecture/01-架构设计优化方案' },
      { text: '模块参考', link: '/05-organized/04-module-reference/dataorg/readme' },
    ],
    
    sidebar: {
      '/guide/': [
        {
          text: '基础指南',
          items: [
            { text: '快速开始', link: '/guide/getting-started' },
            { text: '目录结构', link: '/guide/directory-structure' },
            { text: '配置说明', link: '/guide/configuration' }
          ]
        }
      ],
      // 动态生成各模块的 Sidebar
      '/05-organized/01-dev-standards/': getSidebarItems('05-organized/01-dev-standards'),
      '/05-organized/02-ops-manual/': getSidebarItems('05-organized/02-ops-manual'),
      '/05-organized/03-arch-design/': getSidebarItems('05-organized/03-arch-design'),
      '/05-organized/04-module-reference/': getSidebarItems('05-organized/04-module-reference'),
    },
    
    socialLinks: [
      { icon: 'github', link: 'https://github.com/your-repo/neat-template' }
    ],
    
    footer: {
      message: 'Released under the MIT License.',
      copyright: 'Copyright © 2026-present Neat Team'
    },

    outline: {
        level: [2, 3],
        label: '页面导航'
    },

    docFooter: {
        prev: '上一篇',
        next: '下一篇'
    }
  }
})
