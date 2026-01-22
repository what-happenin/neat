---
title: 01-requirements描述
---

一、requirements复述

1) 内容筛选与编辑需具备“课程 + 章节”双筛选
   - 列表筛选：必须先选课程，再按该课程下的章节树筛选内容。
   - 编辑表单：顶部提供“所属课程”选择；父章节使用“树选择器”，且与所选课程联动。

2) 章节筛选必须是“章节树”，不能是普通扁平下拉
   - 列表与编辑均统一使用树形选择器；使用后端 /learning/chapter/options 返回的 OptionTree 数据源。

3) 内容类型仅保留“文档、实训任务”两种
   - 前端仅暴露这两项类型以供选择；其它类型先隐藏（但保留字段以兼容旧数据和后端）。

4) 实训任务相关字段需要完整展示，仅在“实训任务”类型时可编辑
   - 包括评分配置（TotalScore、PassScore、ScorePoints）与任务配置（TaskType、ContentId、CompletionCriteria），随类型=Task 时显示/可编辑。

5) 暂时移除/隐藏以下字段（前端）
   - 难度级别（difficultyLevel）、资源链接（resourceUrl）、描述（description）、是否可选（isOptional）。
   - 仅隐藏前端展示与校验，后端字段保留不变。

二、原因分析（现状与问题根源）

1) 课程-章节未联动
   - content/edit.vue 目前只有章节下拉（chapterId），无课程选择（courseId）。
   - 章节选项来源是 /learning/chapter/options?limit=200（或无 courseId 参数），导致与课程无关的扁平数据，无法联动。
   - 应改为：先选课程 -> 用 /learning/chapter/options?courseId=xxx&includeNone=true 拉取专属章节树。

2) 章节筛选不是树
   - 现用 el-select 或扁平 options；不利于理解上下级结构，也不符合“先选课程->选章节树”的体验。
   - 应统一使用树选择组件（如 dt-dropdown-select 绑定 OptionTreeDto）来呈现树结构。

3) 类型太多，超出当前业务requirements
   - data.js 为内容类型定义了视频/音频/图片/测验/作业/讨论/实训任务等；当前阶段“文档、实训任务”即可满足（文档可在富文本里上传图片/视频链接）。
   - 需要在前端选项中仅保留两类，以降低复杂度并避免误选。

4) 实训任务字段展示不全或显隐不精准
   - 评分与任务字段需要在类型=Task 时展示与校验；现在存在“部分字段未显/显隐不全”的情况（或放在不同 Tab 但逻辑未联动类型）。

5) 多余字段影响表单体验
   - 难度级别/资源链接/描述/是否可选：当前阶段不使用，保留会增加表单噪音，需要前端先隐藏并移除校验。

三、改造建议（不改代码，明确方向）

1) 列表页（内容）
   - 新增“课程 + 章节树”双筛选，强制先选课程；章节树数据源：/learning/chapter/options?courseId=...&includeNone=true。
   - 课程变化 -> 清空章节选择 -> 重新拉取该课程的章节树 -> 列表刷新。
   - 若后续数据量大，再优化课程选择的 options 懒加载或分页。

2) 编辑页（内容）
   - 顶部新增“所属课程”选择；选择课程后加载该课程的章节树；父章节允许清空（顶级）。
   - 章节树仍用 options 接口；GET 参数用查询字符串传参（避免 GET body 无效）。
   - 类型下拉只展示“文档、实训任务”；类型联动控制评分/任务字段显隐与校验。

3) 类型枚举（前端 data.js）
   - 保留完整 Map（兼容旧数据显示），但生成下拉选项时仅输出 Document、Task 两项。
   - 对旧数据若是其它类型：展示为只读标签或回退为“文档”，避免破坏性更改。

4) 字段显隐与校验
   - 隐藏 difficultyLevel、resourceUrl、description、isOptional 的表单项与校验规则。
   - 评分/任务字段仅在类型=Task 时渲染与校验（如 required/范围校验仅对 Task 生效）。

5) 接口与交互细节
   - GET 统一使用 querystring 传参（如 ?courseId=..&includeNone=true&limit=..）。
   - includeNone=true 返回虚拟“无父级”节点，便于清空并保存为顶级章节。
   - limit 可适当限制 200/500；若章节数较多可考虑“同层分页/加载更多”（后续再议）。

一、requirements复述（调整后的细节）

1) 弹框滚动条样式统一

- 诉求：编辑弹框内容超出时，默认浏览器竖向滚动条粗糙；希望统一用 Element Plus 的 el-scrollbar，并全局/局部美化滚动条（::-webkit-scrollbar）。
- 额外要求：优先考虑“直接改通用组件”落地（更通用）；若不合适，再按对话框局部包裹方式处理。

2) 内容与课程的直接关联

- 诉求：当前 Content 仅有 ChapterId，编辑时无法直观看到课程归属。
- 明确方向：后端增加 Content.CourseId 冗余字段；服务层在新增/修改时依据 ChapterId 自动同步；后续查询/编辑可直接感知课程。

3) 合并“评分配置”和“实训配置”

- 诉求：两个Tab切换频繁；希望合并为“基本信息 + 任务配置（含评分）”两页；当类型=实训任务时才展示相关字段。

4) 跨标签的表单校验体验

- 诉求：在非“基本信息”页提交，若标题等必填缺失当前页无提示感知弱。
- 明确方向：提交前校验时，定位“第一个errors字段”，自动切换到对应Tab（如info），并滚动到该字段；同时可弹出全局提示。

5) 章节筛选支持父节点

- 诉求：列表按“父章节”筛选目前无结果（只能选到叶子）；希望父节点能筛出“其子树内的内容”。
- 明确方向：后端增强 includeChildren=true；实现方案用 Chapter.Path(like ',x,') 或收集子孙节点Id集合，再以 ChapterId in (...) 过滤；控制器透传参数。

6) 课程与章节选择的强关联

- 诉求：编辑侧，用户不易感知课程与章节强关联；建议“课程必选”，章节在课程未选时禁用并有明显文案/提示；（列表暂不改）。

二、关于“能否直接改通用组件以统一滚动条”的评估

- 现状：DtFormBox.vue 是你全局的表单+Tab 容器（el-form + el-tabs）。弹框滚动主要发生在“表单主体区域”。
- 可行性（推荐优先改组件）：
  1) 在 DtFormBox.vue 内用 `<el-scrollbar>` 包裹 el-tabs（或包裹 slot 内容），并增加以下两个可配置属性：
     - useScrollbar: boolean = true（默认启用），可在极端场景关闭
     - scrollHeight: string = '72vh'（默认可用 70~75vh），也支持传固定px
  2) 样式：在全局或组件内 scoped 样式中统一注入滚动条美化（::-webkit-scrollbar / ::-webkit-scrollbar-thumb / ::-webkit-scrollbar-track），让所有使用 DtFormBox 的表单获得一致的滚动体验。
  3) 风险与规避：
     - 嵌套在非弹框页面时，也会出现内部滚动；因此建议“当容器高度受限（如在弹框中）启用滚动”，或通过传入 scrollHeight 来触发（例如对话框页传 72vh，其它页不传即不滚动）。
     - 避免与外层 el-dialog 的滚动产生双滚动条：可在外层禁用 body 滚动，内部仅使用 el-scrollbar。

- 若不改组件的替代方案（次优）：在各弹框（el-dialog）内部，用 `<el-scrollbar>` 包裹实际表单主体区域，分别设置高度与样式。但通用性与维护性较差。
