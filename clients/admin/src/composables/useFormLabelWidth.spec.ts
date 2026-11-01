/**
 * composables/useFormLabelWidth.ts 单测：表单 label 宽度口径
 *
 * 被测对象：
 *   resolveFormLabelWidth  按语言取 label 宽度（纯函数，可在 node 环境直接跑）
 *   FORM_LABEL_WIDTH       宽度登记表
 *
 * 为什么值得测：
 *   1. 宽度口径被 25+ 个表单共用，值一旦写反（如中文取到英文宽度）不会有任何报错，
 *      只表现为某个语言下大面积留白或折行——人工点页面很难系统性地发现；
 *   2. 项目改过一次「各表单硬编码 label-width」的回归（见提交 7bb013d6），
 *      这里额外加一条静态守卫，防止后续又散落硬编码。
 */
import { readdirSync, readFileSync, statSync } from 'node:fs'
import { join } from 'node:path'
import { fileURLToPath } from 'node:url'
import { describe, expect, it } from 'vitest'
import { FORM_LABEL_WIDTH, resolveFormLabelWidth } from './useFormLabelWidth'

const SRC_DIR = fileURLToPath(new URL('..', import.meta.url))

/** 递归收集 src 下所有 .vue 文件 */
function collectVueFiles(dir: string): string[] {
  return readdirSync(dir).flatMap((name) => {
    const full = join(dir, name)
    if (statSync(full).isDirectory()) {
      return name === 'node_modules' ? [] : collectVueFiles(full)
    }
    return name.endsWith('.vue') ? [full] : []
  })
}

describe('resolveFormLabelWidth', () => {
  it('中文取窄口径、英文取宽口径', () => {
    expect(resolveFormLabelWidth('zh-CN')).toBe(`${FORM_LABEL_WIDTH['zh-CN']}px`)
    expect(resolveFormLabelWidth('en-US')).toBe(`${FORM_LABEL_WIDTH['en-US']}px`)
    // 中文标签更短，宽度必须更小，否则又回到「一大块空白」
    expect(FORM_LABEL_WIDTH['zh-CN']).toBeLessThan(FORM_LABEL_WIDTH['en-US'])
  })

  it('未登记的语言按英文口径兜底', () => {
    expect(resolveFormLabelWidth('ja-JP')).toBe(`${FORM_LABEL_WIDTH['en-US']}px`)
  })
})

describe('label 宽度约定', () => {
  it('src 下 el-form 不得硬编码 label-width 像素值（统一走 useFormLabelWidth）', () => {
    // <el-form ... label-width="180px"> 允许跨行，故按整个标签体匹配；el-descriptions 不受此约束
    const hardcoded = /<el-form\b[^>]*\slabel-width\s*=\s*"\s*\d+px"/g
    const offenders = collectVueFiles(SRC_DIR).flatMap((file) => {
      const matched = readFileSync(file, 'utf-8').match(hardcoded) ?? []
      return matched.map(hit => `${file.replace(SRC_DIR, 'src')} → ${hit.replace(/\s+/g, ' ')}`)
    })

    expect(offenders).toEqual([])
  })
})
