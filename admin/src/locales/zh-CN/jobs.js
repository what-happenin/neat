export default {
  system: '系统管理',
  title: '任务中心',
  list: '任务列表',
  detail: '任务详情',
  id: 'ID',
  category: '类别',
  status: '状态',
  total: '总数',
  succeeded: '成功',
  failed: '失败',
  progress: '进度',
  startedAt: '开始时间',
  finishedAt: '完成时间',
  startTime: '开始时间',
  endTime: '结束时间',
  createdTime: '创建时间',
  operation: '操作',
  viewDetail: '任务明细',
  refresh: '刷新',
  search: '搜索',
  keywords: '关键字（类别/元数据）',
  categoryPlaceholder: '任务类别',
  statusPlaceholder: '任务状态',
  
  statusLabel: {
    pending: '待处理',
    running: '运行中',
    succeeded: '已成功',
    failed: '已失败',
    partiallySucceeded: '部分成功',
    canceled: '已取消'
  },

  item: {
    id: 'ID',
    status: '状态',
    statusPlaceholder: '明细状态',
    type: '题型',
    payload: '原始数据',
    result: '结果数据',
    stem: '题干',
    options: '选项',
    answer: '答案',
    difficulty: '难度',
    score: '分值',
    issues: '问题(Issues)',
    finishedTime: '完成时间',
    operation: '操作',
    edit: '修正',
    delete: '删除',
    import: '导入题库',
    back: '返回',
    save: '保存',
    cancel: '取消',
    
    editTitle: '编辑明细',
    importTitle: '导入题库',
    
    form: {
      type: '题型',
      stem: '题干',
      options: '选项',
      answer: '答案',
      difficulty: '难度',
      score: '分值',
      knowledgePoints: '知识点',
      analysis: '解析',
      issues: '问题提示',
      addOption: '添加选项',
      delete: '删除',
      moveUp: '上移',
      moveDown: '下移',
      add: '添加',
      inputPlaceholder: '请输入',
      selectPlaceholder: '请选择',
      jsonError: 'JSON 格式错误',
      enterStem: '请输入题目内容',
      enterOption: '请输入选项内容',
      enterAnswer: '请输入答案',
      selectType: '请选择题型',
      selectDifficulty: '请选择难度',
      enterToAdd: '输入后回车添加',
      enterAnalysis: '请输入解析（可选）'
    },

    validation: {
        selectType: '请选择题型',
        enterStem: '请输入题干',
        selectCorrectAnswer: '请选择正确答案',
        selectAtLeastOne: '请至少选择一个正确答案',
        selectDifficulty: '请选择难度',
        enterScore: '请输入分值',
        scoreGt0: '分值需大于0',
        completeForm: '请完善必填项',
        atLeastTwoOptions: '至少需要两个选项',
        optionNotEmpty: '选项内容不能为空',
        optionNotRepeat: '选项内容不能重复',
        setAnswer: '请设置答案',
        answerMismatch: '答案与选项不一致'
    },
    
    importTip: '说明：将当前任务中“状态为【已成功】”的明细，批量导入到所选题库的指定分类。重复题目会自动跳过，完成后会提示新增/跳过/失败数量。',
    importBank: '题库',
    importCategory: '题目分类',
    selectBank: '请选择题库',
    
    messages: {
        completeForm: '请完善表单',
        saved: '已保存',
        deleteConfirm: '确认要删除该明细吗？此为模拟删除，后续将接入真实接口。',
        deletedMock: '已删除（模拟）',
        selectBankAndCategory: '请先选择题库与分类',
        importConfirm: '确认将任务 #{id} 的通过项批量入库到 题库ID={bankId}，分类ID={categoryId} 吗？',
        importResult: '导入完成：新增 {imported}，跳过 {skipped}，失败 {failed}',
        jobCompleted: '任务处理完成'
    }
  },
  
  difficulty: {
    easy: '简单',
    medium: '中等',
    hard: '困难'
  },
  
  questionType: {
    single: '单选',
    multi: '多选',
    judge: '判断',
    fill: '填空',
    qa: '问答'
  },
  
  judge: {
    right: '对',
    wrong: '错'
  }
}
