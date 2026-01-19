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
  title: "Neat",
  description: "企业级全栈开发模版文档中心",
  lang: 'zh-CN',
  
  // 忽略死链接检查 (因为很多文档可能还在迁移中)
  ignoreDeadLinks: true,

  themeConfig: {
    logo: '/logo.png',
    siteTitle: 'Neat',
    
    // 开启本地搜索
    search: {
      provider: 'local'
    },

    nav: [
      { text: '开发规范', link: '/standards/01-项目核心开发原则' },
      { text: '组件指南', link: '/guide/01-core-setup/01-program重构技术方案' }, // 暂时链到第一个文件，后续调整
      { text: '架构设计', link: '/architecture/data-access/01-architecture/01-架构设计优化方案' },
      { text: '业务模块', link: '/modules/dataorg/readme' },
      { text: '运维手册', link: '/ops/readme' },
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
        },
        // 动态生成的组件指南
        ...getSidebarItems('guide')
      ],
      // 动态生成各模块的 Sidebar
      '/standards/': getSidebarItems('standards'),
      '/ops/': getSidebarItems('ops'),
      '/architecture/': getSidebarItems('architecture'),
      '/modules/': getSidebarItems('modules'),
      '/changes/': getSidebarItems('changes'),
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
