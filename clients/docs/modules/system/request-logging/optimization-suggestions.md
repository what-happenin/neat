---
title: 01-optimization-suggestions
---

参考版本 后续优化。

观点标题：异常与请求日志现状评估 + 优化方向（分析版）

起点与脉络：

- 现状解读 -> 存在问题 -> 取舍思路 -> 优化建议（字段/策略/实现）-> 风险与注意事项

现状解读（基于代码）

- 全局异常(GlobalExceptionFilter)
    - 捕获所有未处理异常；对业务类 ResponseException 以 Warning 级别记录，其它以 Error 级别记录。
    - 记录媒介取决于 ASP.NET Core 日志提供器配置（Console/File/Seq/Elasticsearch 等）。若已配置文件提供器，则会落地到文件；否则仅在控制台或指定后端。
    - Development 环境：返回详细errors（包含堆栈）；非开发环境：统一“服务器正忙”。
- 管理日志(GlobalRequestFilter)
    - 触发点：所有请求资源过滤；在 next() 后执行，拿到响应码等信息。
    - 当前策略：仅记录 /admin/ 前缀 + 非 GET（POST/PUT/PATCH/DELETE），且要求存在已登录的 userName。
    - 归因：更像“操作日志”（写操作）而非“通用请求访问日志”。

存在问题与隐患

- ManagerLogs 字段偏少：缺少 UserId/Role、ClientIp/UserAgent、TraceId、耗时、是否成功、操作对象标识等关键维度，不利于审计与问题回溯。
- 请求日志 vs 操作日志边界不清：当前过滤器既可作为“请求访问日志”，又只记录写操作，语义混杂。
- 是否记录 GET：
    - 全量记录 GET：量大，对数据库压力大；但利于审计与排障。
    - 全量不记录 GET：可能丢失关键访问链路，不利于还原问题。
    - 折中策略更可取（见下）。

优化思路与建议

- 日志分层与归类
    - 异常日志：沿用 GlobalExceptionFilter（Error/Warning 到统一日志管道；落地位置由 provider 决定；建议保留）。
    - 请求访问日志（Access Log，大量）：建议走常规日志系统（文件/集中式日志），字段相对精简，避免进数据库。
    - 操作日志（Operation Log，少量关键）：只记录“有状态改变风险”的接口（POST/PUT/PATCH/DELETE 及少量关键 GET），入库 ManagerLogs，支持检索/审计。
- GET 请求的处理建议（两案）
    - 案A（推荐）：GET 默认不入库，仅写入访问日志（文件）；但对“敏感 GET”白名单（如导出、敏感报表）入库操作日志。
    - 案B：GET 也入库，但需过滤/采样/黑名单（排除 swagger/静态资源/健康检查/心跳等），并对高频 GET 采样（例如 1%）。
- 请求/响应过滤与脱敏
    - 排除静态资源/健康检查/Swagger：如 /swagger、/favicon.ico、/static、/health 等。
    - Header/Body 脱敏：Authorization、Cookie、Token、密码类字段；可考虑仅存 Body 的 hash/长度而非内容。
- 性能与可靠性
    - 入库操作日志异步落盘（队列/通道），避免请求线程阻塞。
    - 增加耗时统计（开始时间/结束时间/ElapsedMs），便于定位慢请求。
    - 引入 TraceId/CorrelationId（HttpContext.TraceIdentifier）贯穿异常/请求/操作三类日志，便于串联。

建议新增的 ManagerLogs 字段（最小闭环）

- 与用户/身份：
    - UserId（int?）、UserName（已有）、Role（string?）
- 与请求：
    - ClientIp（string?）、UserAgent（string?）、Referer（string?）
    - Method（已有）、Path（已有）、Query（已有）、RequestContentType（string?）
    - TraceId/RequestId（string?，使用 HttpContext.TraceIdentifier）
- 与响应：
    - StatusCode（已有）、ElapsedMs（int/long）、ResponseLength（long?）
- 与业务：
    - IsSuccess（bit）、OperationType（enum：Create/Update/Delete/Read/Export/Login…）
    - ResourceName/ResourceId（string?，如“SysConfig”/主键）
    - Message（string?，用于附加说明）
- 与多租户/站点（如有）：
    - SiteId/TenantId（int?）

策略建议（落地规则示例）

- 入库（操作日志）：
    - /admin/ + 写操作（POST/PUT/PATCH/DELETE）必记；
    - /admin/ + 敏感 GET（白名单）可记；
    - 记录全字段（见上），含耗时、是否成功、TraceId。
- 文件访问日志：
    - 全部请求（含 GET）记录到文件（统一 provider），字段精简（时间/TraceId/Method/Path/Status/ElapsedMs/User/ClientIp）。
    - 排除静态与健康检查路径。
- 容量与保留：
    - DB 操作日志：保留 90/180 天 + 归档任务；
    - 文件访问日志：按天滚动 + 压缩 + 7/14/30 天保留。

风险与注意事项

- 隐私合规：禁止记录敏感凭据（密码/Authorization/Token）；Body 脱敏或不落库。
- 性能：高频接口避免同步入库；批量/异步处理。
- 可靠性：异常路径也需尽量不中断主流程；日志写入失败应吞掉但告警。

下一步（不改代码前的共识点）

- 明确你选择的 GET 策略（A：仅敏感 GET 入库；B：GET 入库但采样/黑名单）。
- 确认 ManagerLogs 要新增的字段清单（以上“最小闭环”建议）。
- 确认是否引入 TraceId 贯穿三类日志，并统一写入。
- 确认是否需要记录请求体（推荐默认不存，仅记录大小/hash；特例白名单接口可存脱敏后的关键信息）。

终点：

- 保持异常日志通道不变；
- 构建“文件访问日志 + 数据库存操作日志”的双通道；
- 以字段与策略的清晰边界，兼顾审计、排障、性能与合规。
结束
