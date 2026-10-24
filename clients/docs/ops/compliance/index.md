---
title: 合规与上线准备
order: 90
lastUpdated: 2026-10-22
---

# 合规与上线准备

本节沉淀 NEAT 0.3.0 开源上线前的合规审计与部署准备材料：

- [许可证台账](./许可证台账) —— NuGet + npm 全量依赖的风险分级台账（由 `scripts/compliance/scan-licenses.mjs` 生成）
- [文档站上线方案](./文档站上线方案) —— Vercel / GitHub Pages 托管选型与上线清单
- [优雅降级配置矩阵](./优雅降级配置矩阵) —— 第三方服务（OSS/AI/邮件/短信）缺失配置时的降级行为验证
- [性能基线](./性能基线) —— 核心接口 p95 基线（由 `scripts/compliance/bench-baseline.mjs` 生成，供回归对照）

> 重新扫描台账：`node scripts/compliance/scan-licenses.mjs -o clients/docs/ops/compliance/许可证台账.md`
> 重建性能基线：`node scripts/compliance/bench-baseline.mjs -o clients/docs/ops/compliance/性能基线.md`
