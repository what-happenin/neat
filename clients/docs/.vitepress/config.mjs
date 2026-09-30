import fs from 'node:fs'
import { dirname, join, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'
import { defineConfig } from 'vitepress'

const __filename = fileURLToPath(import.meta.url)
const __dirname = dirname(__filename)
const docsDir = resolve(__dirname, '..')


// Helper: 解析 Markdown 元数据 (Title & Order)
function getFileMeta(filePath, fileName) {
  const meta = {
    title: fileName.replace(/\.md$/, ''),
    order: 999,
  }
  try {
    const content = fs.readFileSync(filePath, 'utf-8')

    // 1. 尝试匹配 Frontmatter title
    const titleMatch = content.match(/^---\s[\s\S]*?title:\s*(.+?)\s*[\r\n][\s\S]*?---/)
    if (titleMatch && titleMatch[1]) {
      meta.title = titleMatch[1].replace(/^['"]|['"]$/g, '').trim()
    }
    else {
      // 2. 尝试匹配第一个 H1 标题
      const h1Match = content.match(/^#\s+(.+)(\r|\n|$)/m)
      if (h1Match && h1Match[1]) {
        meta.title = h1Match[1].trim()
      }
    }

    // 3. 尝试匹配 Frontmatter order
    const orderMatch = content.match(/^---\s[\s\S]*?order:\s*(\d+)\s*[\r\n][\s\S]*?---/)
    if (orderMatch && orderMatch[1]) {
      meta.order = Number.parseInt(orderMatch[1], 10)
    }
  }
  catch (e) {
    // ignore error
  }

  return meta
}

// Helper: 递归生成侧边栏
function getSidebarItems(relativePath) {
  const fullPath = join(docsDir, relativePath)
  if (!fs.existsSync(fullPath))
    return []

  const rawItems = []
  const files = fs.readdirSync(fullPath, { withFileTypes: true })

  for (const file of files) {
    if (file.name.startsWith('.'))
      continue

    // 忽略一些特定的目录或文件
    if (['images', 'assets', 'img', 'public'].includes(file.name.toLowerCase()))
      continue

    const itemPath = join(relativePath, file.name).replace(/\\/g, '/')
    const absoluteItemPath = join(fullPath, file.name)

    let itemMeta = { title: file.name, order: 999 }
    const isDir = file.isDirectory()
    let sidebarItem = null

    if (isDir) {
      // 目录：尝试从 index.md 获取元数据
      const indexFile = ['index.md', 'readme.md', 'README.md'].find(f => fs.existsSync(join(absoluteItemPath, f)))
      if (indexFile) {
        itemMeta = getFileMeta(join(absoluteItemPath, indexFile), file.name)
      }

      const children = getSidebarItems(itemPath)
      if (children.length > 0) {
        sidebarItem = {
          text: itemMeta.title,
          collapsed: true,
          items: children,
          order: itemMeta.order,
          isDir: true,
        }
      }
    }
    else if (file.name.endsWith('.md')) {
      // 文件
      const name = file.name.replace(/\.md$/, '')
      // 忽略 index.md 或 readme.md (通常作为目录的入口，不放在子项里，除非需要)
      if (name.toLowerCase() === 'index' || name.toLowerCase() === 'readme')
        continue

      itemMeta = getFileMeta(absoluteItemPath, file.name)
      sidebarItem = {
        text: itemMeta.title,
        link: `/${itemPath.replace(/\.md$/, '')}`,
        order: itemMeta.order,
        isDir: false,
      }
    }

    if (sidebarItem) {
      rawItems.push(sidebarItem)
    }
  }

  // 排序：Order (asc) -> IsDir (Directory first) -> Title (asc)
  rawItems.sort((a, b) => {
    if (a.order !== b.order)
      return a.order - b.order
    if (a.isDir !== b.isDir)
      return a.isDir ? -1 : 1 // 目录在前
    return a.text.localeCompare(b.text)
  })

  // 清理掉 order 和 isDir 属性 (VitePress 不需要)
  return rawItems.map(({ order, isDir, ...rest }) => rest)
}

export default defineConfig({
  base: '/docs/',
  title: '简序 · Neat',
  description: '企业级 .NET 8 + Vue 3 全栈开发底座文档中心',
  lang: 'zh-CN',

  // 忽略死链接检查 (因为很多文档可能还在迁移中)
  ignoreDeadLinks: true,

  themeConfig: {
    logo: '/logo.png',
    siteTitle: '简序 · Neat',

    // 开启本地搜索
    search: {
      provider: 'local',
    },


    nav: [
      { text: '开发规范', link: '/standards/core-principles' },
      { text: '开发指南', link: '/guide/getting-started' },
      { text: '架构设计', link: '/architecture/data-access/architecture/arch-optimization' },
      { text: '业务模块', link: '/modules/index' },
      { text: '运维手册', link: '/ops/readme' },
      { text: '更新日志', link: '/changes/' },
    ],


    sidebar: {
      '/guide/': [
        {
          text: '基础指南',
          items: [
            { text: '快速开始', link: '/guide/getting-started' },
            { text: '目录结构', link: '/guide/directory-structure' },
            { text: '配置说明', link: '/guide/configuration' },
          ],
        },
        // 动态生成的组件指南
        ...getSidebarItems('guide'),
      ],
      // 动态生成各模块的 Sidebar
      '/standards/': getSidebarItems('standards'),
      '/ops/': getSidebarItems('ops'),
      '/architecture/': getSidebarItems('architecture'),
      '/modules/': getSidebarItems('modules'),
      '/changes/': getSidebarItems('changes'),
    },

    socialLinks: [
      { icon: 'github', link: 'https://gitee.com/allenhong/neat' },
    ],

    footer: {
      message: 'Released under the MIT License.',
      copyright: 'Copyright © 2026-present Neat Team',
    },

    outline: {
      level: [2, 3],
      label: '页面导航',
    },

    docFooter: {
      prev: '上一篇',
      next: '下一篇',
    },
  },
})
