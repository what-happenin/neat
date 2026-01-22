---
title: 01-重名名清单
---

```

EDUA edua  教学助手  面向教师的教学,出题与测评的全流程辅助工具。
	www.edua.com www.edua.top

决策摘要 - EDUA 教学助手品牌落地与重命名范围清单

目标：将现有系统逐步统一为“EDUA 教学助手（EDUA, edua.com/edua.top）”，先罗列与分批落地，保证平滑迁移与可回滚。

策略：按层次分四类改造（前端/UI、后端/API、DevOps/部署、数据/法务），先做“低风险高收益”的可视化改名（标题、文案、Swagger 标题、默认配置），再推进深层命名（命名空间/程序集/仓库与DB），全程配套回滚方案与验证清单。

注意：不一次性全改；每一类改动附最小变更集与验证点，必要时先在 develop 分支灰度。
```

下面按模块给出“需要重命名/调整”的完整清单，并标出“可以立即改”的最小变更建议（供你核对后我再逐步提交改动）。

一、前端/UI（Admin 与 Client）
- 产品名称与页面标题
  - index.html 标题：改为“EDUA 教学助手”
  - 全局 APP_TITLE/站点名称配置（如 .env、src/settings.ts、全局常量）统一为 EDUA
  - 浏览器标签与登录页标题、侧边栏 Logo 标题
- 视觉资产
  - favicon、app logo、登录页/页头处品牌图
  - manifest.json（PWA 如有）name/short_name
- 面包屑/页脚与站点文案
  - 页脚版权与品牌名替换（“EDUA 教学助手 © 年份”）
  - 关于/帮助页中的产品名描述
- 国际化（如已启用 i18n）
  - 默认语言包中的 app.name、app.desc 词条更新
- 域名与外链
  - 前端环境变量中的 BASE_URL、API_URL、PUBLIC_PATH 对应 edua.com/edua.top
  - 替换静态文案中的旧域名
- 可立即改（最小变更建议）
  - 修改 index.html 的 `<title>` 与 favicon
  - 修改全局 APP_TITLE 常量（或 .env 中的 VITE_APP_TITLE/APP_TITLE）
  - 登录页/顶栏组件中的站点名/Logo 文案
  - 若存在 i18n，更新 zh-CN 的 app.name 词条

二、后端/API（.NET 服务器）
- Swagger 分组与标题
  - 每个分组的 OpenApiInfo.Title 改为“EDUA 教学助手 - {分组名} API”
  - OpenApiInfo.Description 中添加产品简介（教学/出题/测评全流程助手）
- CORS 与 Cookie/认证配置
  - 允许来源：增加 https://www.edua.com、https://www.edua.top（以及子域）
  - Cookie 的 Domain/回调地址（如有三方登录）替换为新域名
- 配置项默认值（SysConfig）
  - webName: “EDUA 教学助手”
  - webUrl: “https://www.edua.com”
  - emailFrom/emailNickname：发信展示名“EDUA 教学助手”
- 日志/异常与对外标识（非强制）
  - 异常/审计日志中新增 AppName/TraceId 字段（后续配合筛选）
- 命名空间/程序集名（可推迟）
  - 若要彻底改造为“EDUA”命名，可在最后阶段统一重命名 Solution/AssemblyName/RootNamespace（风险高，依赖清单需全量更新）
- 可立即改（最小变更建议）
  - Program.cs/Startup.cs 中 AddSwaggerGen 的分组标题与描述
  - CORS 允许域名追加 edua.com/edua.top
  - 系统配置种子（SysConfig）中的 webName/webUrl 默认值

三、DevOps/部署
- 仓库与分支
  - Git 仓库重命名或新仓库初始化：edua/edua-platform（可新建，再迁移历史或保留旧仓库 archive）
  - CI/CD 徽标、流水线变量中的项目名更新
- 镜像与制品
  - Docker 镜像名与 labels：edua/edua-api、edua/admin-web
  - Helm/Compose/K8s 清单中的 app labels/name
- 监控/日志
  - 监控告警的服务名（EDUA-API、EDUA-Admin），便于检索
- 可立即改（最小变更建议）
  - CI 变量中的 APP_NAME/IMAGE_NAME 改为 edua*
  - Dockerfile/Compose/Helm 的名称与标签

四、数据/法务与外围
- 数据库
  - 站点/配置表（sites、sysconfig）域名与站点名更新
  - 如需更换数据库名（非必须）：从 cms8db => edua_db（高风险，必须有迁移与连接字符串同步方案）
- 邮件/短信模板
  - 发信签名、模板中的品牌名与链接域名
- 法务
  - 隐私政策、用户协议中品牌名与域名
  - 证书（SSL）申请/替换为 edua.com/edua.top

五、建议的落地顺序（可滚动推进）
- Phase 0（可视化快赢，低风险）
  - 前端标题与 Logo 文案、i18n 词条、favicon
  - Swagger 分组标题与描述
  - SysConfig 默认 webName/webUrl
- Phase 1（对外域名）
  - CORS 与前端 BASE_URL 切换到 edua.com/edua.top
  - 邮件模板/短信签名替换
- Phase 2（运维与仓库）
  - Git 仓库与镜像名/部署清单变更
  - 监控告警名称
- Phase 3（深层命名）
  - 命名空间/程序集/解决方案名统一（可新分支+迁移脚本+全量编译验证）
  - 数据库名（如确需；建议保留旧名减少风险）

六、可给你的对勾核对清单
- 前端
  - [ ] index.html 标题/图标
  - [ ] APP_TITLE/.env
  - [ ] 登录页/页头 Logo 文案
  - [ ] i18n 词条 app.name
- 后端
  - [ ] Swagger OpenApiInfo 标题/描述
  - [ ] CORS 新域名
  - [ ] SysConfig 默认 webName/webUrl
  - [ ] 邮件/短信签名
- DevOps
  - [ ] 仓库/镜像/部署清单名
  - [ ] 监控告警服务名
- 数据/法务
  - [ ] 站点/配置表域名与标题
  - [ ] 协议/隐私/证书

七、你决定后我可立即提交的具体改动（示例）
- 修改前端站点标题与 Logo 文案（index.html + 全局常量）
- Swagger 各分组标题改为“EDUA 教学助手 - {分组名}API”
- 后端 CORS 追加 edua.com/edua.top
- 默认 SysConfig 的 webName/webUrl（种子或初始化返回）

是否进行第一批（Phase 0）的实际代码提交？
- 如果你确认使用“EDUA 教学助手 / EDUA / edua.com / edua.top”作为统一名与域，我可以直接提交上述“最小变更集”。  
- 命名空间/程序集名与数据库名建议在确认后置于 Phase 3 单独处理（确保影响面评估与回滚方案）。

补充：数据库与 Git 仓库重建
- 若选择新仓库：建议保留旧仓库为 archive，并在新仓库导入初始代码+迁移历史；CI/CD 指向新仓库。
- DB 重建：如仅改名，成本大于收益；推荐保留库名，逻辑层面完成品牌替换。确需改名，应编写连接串联动、迁移脚本与灰度切换方案。

请先勾选你要先改的项目（建议 Phase 0 全选），我就按项逐步提交改动。