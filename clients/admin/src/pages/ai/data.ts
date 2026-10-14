export interface AiStatItem {
  label: string
  value: string
  tip: string
}

export type AiModuleKey = 'chat' | 'prompts' | 'knowledge' | 'image'

export interface AiModuleItem {
  key: AiModuleKey
  title: string
  subtitle: string
  status: 'available' | 'prototype' | 'planned'
  nextMenu: string
}

export interface AiPromptTemplateItem {
  id: string
  title: string
  scene: string
  content: string
  tags: string[]
  variables: string[]
}

export interface AiKnowledgeItem {
  id: string
  title: string
  type: string
  status: 'connected' | 'draft' | 'planned'
  updatedAt: string
  summary: string
  tags: string[]
}

export interface AiRoadmapItem {
  phase: string
  title: string
  summary: string
  deliverables: string[]
}

export interface AiStylePresetItem {
  title: string
  prompt: string
}

export const aiStats: AiStatItem[] = [
  { label: '当前已接能力', value: '2', tip: '已具备 AI 对话、AI 生图接口入口' },
  { label: '建议一级菜单', value: '1', tip: '本期建议先保留一个 AI 工作台菜单' },
  { label: '建议二级能力', value: '4', tip: '对话、提示词、知识库、生图四块最实用' },
  { label: '当前实施阶段', value: '0.2.0', tip: '先做前端原型与交互，后端分批接入' },
]

export const aiModules: AiModuleItem[] = [
  {
    key: 'chat',
    title: 'AI 对话',
    subtitle: '当前优先打磨的聊天工作区，用来快速看到主要界面效果。',
    status: 'available',
    nextMenu: '本轮重点完成',
  },
  {
    key: 'prompts',
    title: '提示词库',
    subtitle: '后续可接入的模板能力，本轮先保留扩展入口。',
    status: 'prototype',
    nextMenu: '当前先做轻原型',
  },
  {
    key: 'knowledge',
    title: '知识库',
    subtitle: '后续可接入业务资料与规则文档，本轮先保留扩展入口。',
    status: 'prototype',
    nextMenu: '当前先做轻原型',
  },
  {
    key: 'image',
    title: '生图工坊',
    subtitle: '保留现有生图能力，作为次级功能存在。',
    status: 'available',
    nextMenu: '当前保留能力入口',
  },
]

export const aiPromptTemplates: AiPromptTemplateItem[] = [
  {
    id: 'weekly-report',
    title: '工作日志整理',
    scene: '把零散记录整理成可直接提交的日报',
    content: '请把下面的事项整理成直白、口语化、非技术黑话的工作日志，每条以动词开头，输出 3 到 5 条。',
    tags: ['办公', '日报', '整理'],
    variables: ['原始事项', '输出条数'],
  },
  {
    id: 'prd-review',
    title: '需求评审',
    scene: '快速发现 PRD 的缺口、歧义和边界遗漏',
    content: '请从目标、范围、角色、约束、异常场景和验收标准六个维度审查以下需求，先列问题，再给补充建议。',
    tags: ['产品', '评审', '需求'],
    variables: ['需求正文', '重点风险'],
  },
  {
    id: 'ops-faq',
    title: '运维问答助手',
    scene: '把故障描述整理成排查步骤',
    content: '基于给定现象，输出先做什么、再看什么、最后如何确认恢复的排查步骤，避免只给概念解释。',
    tags: ['运维', '排障', '步骤'],
    variables: ['故障现象', '环境信息'],
  },
]

export const aiKnowledgeItems: AiKnowledgeItem[] = [
  {
    id: 'rule-center',
    title: '项目规则中心',
    type: 'Markdown 目录',
    status: 'draft',
    updatedAt: '待接入',
    summary: '建议优先接入 `.trae/rules`、项目规范和常见实施边界，作为 AI 回答时的第一批业务资料。',
    tags: ['规则', '项目', '优先级高'],
  },
  {
    id: 'ops-guides',
    title: '运维与部署手册',
    type: '知识文档',
    status: 'planned',
    updatedAt: '待规划',
    summary: '适合沉淀服务器部署、备份恢复、任务调度等高频操作文档，用于运维问答和标准动作复用。',
    tags: ['运维', '部署', '手册'],
  },
  {
    id: 'faq-center',
    title: '业务 FAQ',
    type: '结构化问答',
    status: 'planned',
    updatedAt: '待规划',
    summary: '面向客服、运营和实施支持的问答集合，适合后续做引用式回答和标准回复。',
    tags: ['FAQ', '业务', '客服'],
  },
]

export const aiRoadmap: AiRoadmapItem[] = [
  {
    phase: 'P0',
    title: '单菜单工作台',
    summary: '先不动后端菜单与权限树，用一个 AI 工作台把核心能力原型放进来。',
    deliverables: ['工作台总览', 'AI 对话', '提示词库原型', '知识库原型', '生图工坊'],
  },
  {
    phase: 'P1',
    title: '资产化管理',
    summary: '补齐提示词模板与知识库的列表、编辑、版本、状态等后台能力。',
    deliverables: ['提示词管理接口', '知识库接入与索引状态', '会话引用资料'],
  },
  {
    phase: 'P2',
    title: '模型与应用编排',
    summary: '当使用场景稳定后，再考虑模型配置、工具绑定和业务应用编排。',
    deliverables: ['模型配置', '应用模板', '调用日志与额度监控'],
  },
]

export const aiStylePresets: AiStylePresetItem[] = [
  { title: '产品海报', prompt: '现代 SaaS 产品海报，明亮背景，极简排版，品牌蓝主色调' },
  { title: '运营插图', prompt: '企业后台插图风格，扁平化，柔和渐变，科技感但不过度花哨' },
  { title: '封面插画', prompt: '知识库封面插画，简洁构图，专业办公环境，适合文档头图' },
]
