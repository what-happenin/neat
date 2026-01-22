---
title: 日志系统
order: 70
lastUpdated: true
---

# 日志系统

本章节介绍 Neat 项目的日志记录规范与架构。我们采用了现代化的 **结构化日志 (Structured Logging)** 体系，结合 **Serilog** 和 **Seq**，提供强大的日志检索与分析能力。

## 📚 文档列表

*   **[结构化日志架构](./structured-logging-architecture.md)**
    *   介绍 Serilog + Seq 的架构设计、核心优势及环境配置策略 (Dev vs Prod)。
*   **[结构化日志开发指南](./structured-logging-guide.md)**
    *   面向开发者的实操手册：如何正确打日志、最佳实践及 Seq 查询语法。

---

## 🗑️ 已废弃文档 (归档)

以下文档描述的旧版日志方案 (NLog) 已被取代，仅作历史参考：

*   [[已废弃] 日志规范开发文档 (NLog)](./nlog-guidelines.md)
*   [[已废弃] 日志架构升级方案 (V2.0)](./logging-architecture-legacy.md)
*   [[已废弃] 全栈系统日志开发指南 (MVP)](./system-logging-legacy.md)
