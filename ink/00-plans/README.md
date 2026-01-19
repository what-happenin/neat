# 📅 计划管理指南 (Planning Guide)

本目录 (`docs/00-plans`) 是项目的核心指挥塔，用于管理所有工作、学习与生活计划。

## 📂 目录结构

```text
00-plans/
├── monthly-plan.md       # 🗓️ 当前月度计划 (OKR & 里程碑)
├── weekly-plan.md        # 📅 当前周计划 (执行层)
├── archive/              # 🏛️ 归档区 (Git 追踪)
│   └── 2026/
│       ├── monthly/      # 月报归档
│       └── weekly/       # 周报归档
├── private/              # 🔒 私人/生活计划 (Git 忽略)
│   ├── personal-plan.md  # 个人当前计划
│   └── archive/          # 个人历史归档
└── README.md             # 本说明文档
```

## 🚀 使用流程

### 1. 每周一早晨 (Weekly Routine)
1. **归档上周**:
   - 将 `weekly-plan.md` 复制到 `archive/2026/weekly/`。
   - 重命名为 `week-XX-YYYYMMDD.md` (例如: `week-02-20260111.md`)。
   - 清空文文档中未完成的任务。只保留已经完成的任务。
   - 这份归档文件即为您的 **“周报”**。
2. **制定本周**:
   - 清空根目录下的 `weekly-plan.md` 中已完成的任务。
   - 将未完成的任务保留，并重新评估优先级。
   - 填写新的周次信息 (如: `第 03 周`)。

### 2. 每月月初 (Monthly Routine)
1. **归档上月**:
   - 将 `monthly-plan.md` 复制到 `archive/2026/monthly/`。
   - 重命名为 `month-XX.md` (例如: `month-01.md`)。
   - 这份归档文件即为您的 **“月报”**。
2. **制定本月**:
   - 更新 `monthly-plan.md` 的月份信息。
   - 设定新的 OKR 和里程碑。

### 3. 个人计划 (Private)
- 文件位置: `private/personal-plan.md`
- 该目录已被 `.gitignore` 忽略，不会上传到 Git 仓库。
- 适合记录：家庭琐事、财务规划、私人学习笔记等。
- 归档方式：建议在 `private/archive/` 下手动备份，同样安全隐蔽。

## 💡 最佳实践
- **单一任务源**: 尽量将所有待办事项放入 `weekly-plan.md` (工作) 或 `personal-plan.md` (生活)，不要散落在便利贴或聊天记录中。
- **P0 原则**: 每天优先处理 P0 任务，P1/P2 仅在 P0 完成后进行。
- **定期回顾**: 每周五下午回顾 `weekly-plan.md`，检查完成度，为下周做准备。
