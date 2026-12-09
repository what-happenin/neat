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
  description: '简洁、轻量、灵活的 .NET 10 + Vue 3 全栈开发框架文档中心',
  lang: 'zh-CN',

  // 站点 favicon 与主屏图标（资源落在 public/，base=/docs/ 需带前缀）
  head: [
    ['link', { rel: 'icon', href: '/docs/favicon.ico', sizes: '32x32' }],
    ['link', { rel: 'icon', type: 'image/svg+xml', href: '/docs/favicon.svg' }],
    ['link', { rel: 'apple-touch-icon', href: '/docs/apple-touch-icon.png' }],
  ],

  // 暂存区：inbox/ 承载「待整理」文档（待外迁/待重写/待删除），不参与站点构建与发布。
  // 治理区：governance/ 承载文档治理元数据（治理队列/治理台账），不参与站点构建。
  srcExclude: ['inbox/**', 'governance/**'],

  // 死链检查作为构建门禁：一旦出现断链即构建失败，防止继续累积坏账。
  // 例外：本机开发地址（http://localhost:xxxx）无法在构建期校验，这里用正则精准豁免；
  // 若还要保留其它链接，请继续往数组里加精确字符串/正则，不要把整项改回全局 true。
  ignoreDeadLinks: [/^https?:\/\/localhost(:\d+)?/],

  themeConfig: {
    logo: '/logo.png',
    siteTitle: '简序 · Neat',

    // 开启本地搜索
    search: {
      provider: 'local',
    },



    nav: [
      { text: '开发指南', link: '/guide/intro/快速开始' },
      { text: '架构与规范', link: '/architecture/' },
      { text: '业务模块', link: '/modules/' },
      { text: '运维手册', link: '/ops/' },
      {
        // 生态导航：站外链接均指向官方文档，VitePress 对 http 外链自动 target="_blank"
        text: '生态导航',
        items: [
          {
            // 在线演示优先：项目对用户最有价值的入口放最前
            text: '在线演示',
            items: [
              { text: '后台演示地址', link: 'https://admin.neatu.cn/#/account/login' },
              { text: '文档站（VitePress）', link: 'https://vitepress.dev/zh/' },
            ],
          },
          {
            text: '后端 · .NET',
            items: [
              { text: '.NET 官网', link: 'https://dotnet.microsoft.com/zh-cn/' },
              { text: 'ASP.NET Core', link: 'https://learn.microsoft.com/zh-cn/aspnet/core/overview?view=aspnetcore-10.0' },
              { text: 'SQL Server', link: 'https://learn.microsoft.com/zh-cn/sql/sql-server/?view=sql-server-ver17' },
              { text: 'Redis', link: 'https://redis.io/docs/' },
            ],
          },
          {
            text: '前端 · Vue',
            items: [
              { text: 'Vue 3', link: 'https://cn.vuejs.org/' },
              { text: 'Element Plus', link: 'https://cn.element-plus.org/zh-CN/' },
              { text: 'Vite', link: 'https://cn.vite.dev/' },
            ],
          },
          {
            text: 'AI 编程 · Vibe Coding',
            items: [
              { text: 'Trae（AI IDE，国内版）', link: 'https://www.trae.cn/' },
              { text: 'ECC（Everything Claude Code）', link: 'https://ecc.tools/' },
              { text: 'SkillMD（AI Agent Skills 库）', link: 'https://skillmd.com/' },
            ],
          },
        ],
      },
      { text: '更新日志', link: '/changes/' },
    ],


    sidebar: {
      // 各分区侧边栏均由 getSidebarItems() 递归扫描目录自动生成（标题取自各文档 front-matter title）
      '/guide/': getSidebarItems('guide'),
      '/architecture/': getSidebarItems('architecture'),
      '/modules/': getSidebarItems('modules'),
      '/ops/': getSidebarItems('ops'),
      '/changes/': getSidebarItems('changes'),
    },

    socialLinks: [
      { icon: 'github', link: 'https://github.com/what-happenin/neat' },
    ],

    footer: {
      message: '<a href="https://beian.miit.gov.cn" target="_blank" rel="noopener noreferrer">浙ICP备18047156号-3</a><span class="vp-footer-sep">｜</span><a href="https://beian.mps.gov.cn" target="_blank" rel="noopener noreferrer"><img class="vp-footer-mps" src="/docs/beian-mps-logo.png" alt="公安备案" />浙公网安备33070202666860号</a>',
      copyright: 'MIT 开源 · © 2026-present 简序 · Neat',
    },

    outline: {
      level: [2, 3],
      label: '页面导航',
    },

    // 页面底部显示"最近更新"（自动取 git 提交时间；front-matter 里 lastUpdated: true 即启用）
    lastUpdated: {
      text: '最近更新',
      formatOptions: {
        dateStyle: 'medium',
        timeStyle: 'short',
      },
    },

    docFooter: {
      prev: '上一篇',
      next: '下一篇',
    },
  },
})
