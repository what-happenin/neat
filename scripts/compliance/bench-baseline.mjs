#!/usr/bin/env node
/**
 * NEAT 核心接口性能基线（可重复执行的基准工具）
 *
 * 用途：对 登录 / 用户列表 / 角色授权 / 统计仪表盘 4 个核心接口做重复采样，
 *       输出 p50 / p95 / 最大耗时（ms），找异常接口登记待优化（S-10）。
 *
 * 前置条件：后端已在 <baseUrl> 运行，且测试库含基线账号（superadmin / Qwe!23）。
 * 运行位置：本地一次性 / 发版前复测（不进构建镜像）。
 *
 * 用法：
 *   node scripts/compliance/bench-baseline.mjs                    # 默认 http://localhost:5200，每接口 30 次采样
 *   node scripts/compliance/bench-baseline.mjs --url http://localhost:5200 --samples 50 -o 基线.md
 *
 * 退出码：0 = p95 未超过阈值；2 = 存在超阈值接口（仍会输出结果）。
 */

import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const __dirname = path.dirname(fileURLToPath(import.meta.url))

// ---------------------------------------------------------------------------
// 参数解析
// ---------------------------------------------------------------------------
const args = process.argv.slice(2)
function argVal(name, dflt) {
  const i = args.indexOf(name)
  return i >= 0 && args[i + 1] ? args[i + 1] : dflt
}
const baseUrl = (argVal('--url', 'http://localhost:5200') || '').replace(/\/$/, '')
const samples = Number(argVal('--samples', '30'))
const outFile = argVal('-o', null)
// p95 目标阈值（ms），超过即标记待优化
const P95_TARGET = 500

// ---------------------------------------------------------------------------
// 账号与接口定义
// ---------------------------------------------------------------------------
const ACCOUNT = {
  userName: 'superadmin',
  password: 'Qwe!23',
  // Development/Local/Test 环境 CaptchaValidator 跳过校验，但 DTO 必填仍需非空占位
  codeKey: 'bench-baseline',
  codeValue: '0000',
}

/** 采样项：name / 样本数 / 构建请求的方式（依赖已登录 token）。
 * 登录接口受 SmsPolicy 限流（5 次/60s/IP），默认采样 5 次；其余接口 30 次。 */
const TARGETS = [
  { name: '登录', kind: 'login', samples: 5 },
  { name: '用户列表', path: '/api/admin/identity/IdentityUsers?pageSize=10', kind: 'api', samples: 30 },
  { name: '角色授权树', path: '/api/admin/identity/roles', kind: 'api', samples: 30 },
  { name: '统计仪表盘', path: '/api/admin/statistics/dashboard/overview', kind: 'api', samples: 30 },
]

// ---------------------------------------------------------------------------
// 轻量 HTTP 客户端（Node 原生 fetch，无外部依赖）
// ---------------------------------------------------------------------------
async function request(method, url, { body, token } = {}) {
  const headers = { 'Content-Type': 'application/json' }
  if (token)
    headers.Authorization = `Bearer ${token}`
  const startedAt = performance.now()
  const res = await fetch(url, { method, headers, body: body ? JSON.stringify(body) : undefined })
  await res.text() // 读完整响应体（计入耗时）
  return { status: res.status, ms: performance.now() - startedAt }
}

/** 登录一次换取 accessToken（后续接口采样使用） */
async function fetchToken() {
  const res = await fetch(`${baseUrl}/api/auth/v1/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(ACCOUNT),
  })
  const data = await res.json()
  const tok = data?.data?.accessToken ?? data?.accessToken
  if (!tok)
    throw new Error('登录响应中未找到 accessToken')
  return tok
}

/** 对单个目标采样 n 次，返回 [p50, p95, max, list]（仅统计 2xx 成功响应，避免限流 429 污染基线） */
async function measure(target, n, token) {
  const list = []
  let failCount = 0
  let attempt = 0
  while (list.length < n && attempt < n * 3) {
    attempt++
    let r
    if (target.kind === 'login') {
      r = await request('POST', `${baseUrl}/api/auth/v1/auth/login`, { body: ACCOUNT })
    } else {
      r = await request('GET', `${baseUrl}${target.path}`, { token })
    }
    // 仅统计成功响应；429（限流）、5xx 等不计入耗时（但计数提示）
    if (r.status >= 200 && r.status < 300) {
      list.push(r.ms)
    } else {
      failCount++
    }
    // 登录接口限流窗口通常 60s：遇 429 时退避 2s 再试，避免整批拒绝
    if (r.status === 429) {
      await new Promise(resolve => setTimeout(resolve, 2000))
    }
  }
  if (list.length < n) {
    throw new Error(`[${target.name}] 采样不足：成功 ${list.length}/${n}，被限流/失败 ${failCount} 次`)
  }
  list.sort((a, b) => a - b)
  const p50 = list[Math.floor(n * 0.5)]
  const p95 = list[Math.floor(n * 0.95) - 1]
  return { p50, p95, max: list[list.length - 1] }
}

// ---------------------------------------------------------------------------
// 执行
// ---------------------------------------------------------------------------
const token = await fetchToken()
const rows = []
let overCount = 0
for (const target of TARGETS) {
  const r = await measure(target, target.samples, token)
  const over = r.p95 > P95_TARGET
  if (over)
    overCount++
  rows.push({ ...target, ...r, over })
  console.log(`[${target.name}] p50=${r.p50.toFixed(0)}ms p95=${r.p95.toFixed(0)}ms max=${r.max.toFixed(0)}ms${over ? '  ⚠️ 超阈值' : ''}`)
}

const now = new Date().toISOString().slice(0, 16).replace('T', ' ')
const report = [
  `# NEAT 核心接口性能基线`,
  ``,
  `> 采样时间：${now}｜环境：本机后端 ${baseUrl}（Development + 本机 SQL Server）｜采样样本见各接口行｜p95 目标 < ${P95_TARGET}ms`,
  ``,
  `| 接口 | 样本数 | p50 (ms) | p95 (ms) | 最大 (ms) | 是否达标 |`,
  `| :-- | --: | --: | --: | --: | :-- |`,
  ...rows.map(r => `| ${r.name} | ${r.samples} | ${r.p50.toFixed(0)} | ${r.p95.toFixed(0)} | ${r.max.toFixed(0)} | ${r.over ? '🔴 待优化' : '✅'}`),
  ``,
  `> ⚠️ 基线受本机资源影响大，跨环境对比无意义；后续回归请在同环境重新执行本脚本对照。`,
].join('\n')

if (outFile) {
  const abs = path.resolve(outFile)
  fs.mkdirSync(path.dirname(abs), { recursive: true })
  fs.writeFileSync(abs, report, 'utf8')
  console.log(`\n已写入基线：${abs}`)
}

process.exit(overCount ? 2 : 0)
