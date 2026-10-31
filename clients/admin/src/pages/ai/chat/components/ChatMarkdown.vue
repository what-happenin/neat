<script setup lang="ts">
import DOMPurify from 'dompurify'
import hljs from 'highlight.js/lib/core'
import bash from 'highlight.js/lib/languages/bash'
import csharp from 'highlight.js/lib/languages/csharp'
import css from 'highlight.js/lib/languages/css'
import javascript from 'highlight.js/lib/languages/javascript'
import json from 'highlight.js/lib/languages/json'
import python from 'highlight.js/lib/languages/python'
import sql from 'highlight.js/lib/languages/sql'
import typescript from 'highlight.js/lib/languages/typescript'
import xml from 'highlight.js/lib/languages/xml'
import MarkdownIt from 'markdown-it'
import { computed } from 'vue'
import { loadFile } from '@/utils/url/file-url'
import 'highlight.js/styles/atom-one-dark.css'

/**
 * AI 回复的 Markdown 渲染（预览态，而不是源码直出）。
 * ------------------------------------------------------------------
 * 渲染管道：markdown-it 解析 → DOMPurify 净化 → v-html 插入。
 * 安全策略（三重）：
 *   1. html: false —— 模型输出的原始 HTML 一律按文本转义，不进 DOM（第一道闸）；
 *   2. DOMPurify —— 兜底净化，禁 style/iframe/form 等标签与行内 style/on* 属性；
 *   3. 链接统一 target=_blank + rel=noopener noreferrer，阻断 window.opener 利用。
 *
 * 高亮复用项目已有的 highlight.js（按需注册语言 + hljs core，不引入全量包）：
 * 只有明确标注了语言且 hljs 认识的代码块才高亮，其余走默认转义——避免把纯文本误判成代码。
 */

const props = defineProps<{
  /** Markdown 源文本（流式过程中可能是不完整的片段） */
  content: string
  /** 是否流式输出中（在最后一个块元素尾部渲染闪烁光标） */
  streaming?: boolean
}>()

// ---- 语言注册（按需，够覆盖日常问答里的代码块）----
hljs.registerLanguage('bash', bash)
hljs.registerLanguage('shell', bash)
hljs.registerLanguage('csharp', csharp)
hljs.registerLanguage('css', css)
hljs.registerLanguage('javascript', javascript)
hljs.registerLanguage('js', javascript)
hljs.registerLanguage('json', json)
hljs.registerLanguage('python', python)
hljs.registerLanguage('sql', sql)
hljs.registerLanguage('typescript', typescript)
hljs.registerLanguage('ts', typescript)
hljs.registerLanguage('xml', xml)
hljs.registerLanguage('html', xml)

const md = new MarkdownIt({
  html: false,
  linkify: true,
  // 单个换行也断行：聊天里模型经常用单换行分段，不启用会挤成一段
  breaks: true,
  highlight(code, lang) {
    if (!lang || !hljs.getLanguage(lang))
      return ''
    try {
      return hljs.highlight(code, { language: lang, ignoreIllegals: true }).value
    }
    catch {
      return ''
    }
  },
})

// 链接：外链新窗口打开
const defaultLinkOpen = md.renderer.rules.link_open
md.renderer.rules.link_open = (tokens, idx, options, env, self) => {
  tokens[idx].attrSet('target', '_blank')
  tokens[idx].attrSet('rel', 'noopener noreferrer')
  return defaultLinkOpen ? defaultLinkOpen(tokens, idx, options, env, self) : self.renderToken(tokens, idx, options)
}

// 图片：相对路径经 loadFile 拼全地址（与附件/生图同口径），并延迟加载
const defaultImage = md.renderer.rules.image
md.renderer.rules.image = (tokens, idx, options, env, self) => {
  const src = tokens[idx].attrGet('src')
  if (typeof src === 'string' && src)
    tokens[idx].attrSet('src', loadFile(src))
  tokens[idx].attrSet('loading', 'lazy')
  return defaultImage ? defaultImage(tokens, idx, options, env, self) : self.renderToken(tokens, idx, options)
}

/** DOMPurify 兜底策略：允许链接/图片必要属性，禁掉一切能执行脚本或破坏布局的标签与属性 */
const SANITIZE_CONFIG = {
  ADD_ATTR: ['target', 'rel', 'loading'],
  FORBID_TAGS: ['style', 'iframe', 'form', 'input', 'button', 'textarea', 'select'],
  FORBID_ATTR: ['style'],
}

/** 渲染结果（流式每帧重算；短文本下 markdown-it 开销可忽略） */
const html = computed(() => {
  if (!props.content)
    return ''
  return DOMPurify.sanitize(md.render(props.content), SANITIZE_CONFIG)
})
</script>

<template>
  <div class="md-body" :class="{ 'is-streaming': streaming }" v-html="html" />
</template>

<style scoped lang="scss">
/* Markdown 预览样式：作用域限定在 .md-body 内，避免污染全局 */
.md-body {
  font-size: 14px;
  line-height: 1.75;
  word-break: break-word;

  :deep(> :first-child) {
    margin-top: 0;
  }

  :deep(> :last-child) {
    margin-bottom: 0;
  }

  /* 流式光标：挂在最后一个块元素尾部，不用额外 DOM 节点 */
  &.is-streaming :deep(> :last-child)::after {
    content: '';
    display: inline-block;
    width: 2px;
    height: 1.05em;
    margin-left: 3px;
    vertical-align: text-bottom;
    background: var(--el-color-primary);
    animation: md-caret-blink 0.9s step-end infinite;
  }

  :deep(h1),
  :deep(h2),
  :deep(h3),
  :deep(h4) {
    margin: 14px 0 8px;
    font-weight: 600;
    line-height: 1.4;
  }

  :deep(h1) {
    font-size: 18px;
  }

  :deep(h2) {
    font-size: 16px;
  }

  :deep(h3),
  :deep(h4) {
    font-size: 14px;
  }

  :deep(p) {
    margin: 8px 0;
  }

  :deep(ul),
  :deep(ol) {
    margin: 8px 0;
    padding-left: 22px;
  }

  :deep(li) {
    margin: 3px 0;
  }

  :deep(blockquote) {
    margin: 8px 0;
    padding: 4px 12px;
    border-left: 3px solid var(--el-border-color);
    color: var(--el-text-color-regular);
    background: var(--el-fill-color-lighter);
    border-radius: 0 6px 6px 0;
  }

  :deep(a) {
    color: var(--el-color-primary);
    text-decoration: none;

    &:hover {
      text-decoration: underline;
    }
  }

  :deep(img) {
    max-width: 100%;
    height: auto;
    border-radius: 6px;
  }

  /* 行内代码 */
  :deep(code) {
    padding: 1px 5px;
    border-radius: 4px;
    background: var(--el-fill-color);
    font-family: 'JetBrains Mono', Consolas, Monaco, monospace;
    font-size: 12.5px;
  }

  /* 代码块：深色底（与生图/codegen 页保持同一套 hljs 主题） */
  :deep(pre) {
    margin: 10px 0;
    padding: 12px 14px;
    overflow-x: auto;
    border-radius: 8px;
    background: #282c34;

    > code {
      padding: 0;
      background: transparent;
      color: #abb2bf;
      font-size: 12.5px;
      line-height: 1.6;
    }
  }

  /* 表格：窄屏可横向滚动，不撑破气泡 */
  :deep(table) {
    display: block;
    max-width: 100%;
    margin: 10px 0;
    overflow-x: auto;
    border-collapse: collapse;
    font-size: 13px;
  }

  :deep(th),
  :deep(td) {
    padding: 6px 10px;
    border: 1px solid var(--el-border-color-light);
    text-align: left;
    white-space: nowrap;
  }

  :deep(th) {
    background: var(--el-fill-color-lighter);
    font-weight: 600;
  }

  :deep(hr) {
    margin: 14px 0;
    border: none;
    border-top: 1px solid var(--el-border-color-light);
  }
}

@keyframes md-caret-blink {
  0%, 100% { opacity: 1; }
  50% { opacity: 0; }
}
</style>
