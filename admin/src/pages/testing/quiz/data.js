// 测验模块：枚举与选项封装（与后端 QuizEnums.cs 对齐）
// QuizType: 1=考试, 2=练习, 3=比赛
export const quizTypeMeta = {
  1: { label: '考试', tag: 'warning' },
  2: { label: '练习', tag: 'success' },
  3: { label: '比赛', tag: 'danger' },
}
export const quizTypeOptions = Object.entries(quizTypeMeta).map(([value, meta]) => ({
  value: Number(value),
  label: meta.label,
}))

// PracticeType: 1=通用练习, 2=任务考试, 3=强化训练, 4=模拟考试
export const practiceTypeMeta = {
  1: { label: '通用练习' },
  2: { label: '任务考试' },
  3: { label: '强化训练' },
  4: { label: '模拟考试' },
}
export const practiceTypeOptions = Object.entries(practiceTypeMeta).map(([value, meta]) => ({
  value: Number(value),
  label: meta.label,
}))

// QuizContentType: 1=理论, 2=实操, 3=混合
export const quizContentTypeMeta = {
  1: { label: '理论', tag: 'info' },
  2: { label: '实操', tag: 'success' },
  3: { label: '混合', tag: 'warning' },
}
export const quizContentTypeOptions = Object.entries(quizContentTypeMeta).map(([value, meta]) => ({
  value: Number(value),
  label: meta.label,
}))

// QuizStatus: 1=草稿, 2=已发布, 3=进行中, 4=已结束, 5=已暂停, 6=已取消
export const quizStatusMeta = {
  1: { label: '草稿', tag: 'info' },
  2: { label: '已发布', tag: 'success' },
  3: { label: '进行中', tag: 'warning' },
  4: { label: '已结束', tag: '' },
  5: { label: '已暂停', tag: 'danger' },
  6: { label: '已取消', tag: 'info' },
}
export const quizStatusOptions = Object.entries(quizStatusMeta).map(([value, meta]) => ({
  value: Number(value),
  label: meta.label,
}))

// helpers
export const getQuizTypeMeta = v => quizTypeMeta[v] || { label: '-' }
export const getPracticeTypeMeta = v => practiceTypeMeta[v] || { label: '-' }
export const getQuizContentTypeMeta = v => quizContentTypeMeta[v] || { label: '-' }
export const getQuizStatusMeta = v => quizStatusMeta[v] || { label: '-', tag: '' }
