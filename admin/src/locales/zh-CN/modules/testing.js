export default {
  bank: {
    title: '题库管理',
    name: '题库名称',
    course: '所属课程',
    cover: '封面',
    isActive: '是否启用',
    sortOrder: '排序',
    createdTime: '创建时间',
    description: '题库描述',
    tags: '标签',
    placeholder: {
      name: '名称/描述/标签',
      course: '所属课程',
      active: '启用状态',
      inputName: '必填，200字符内',
      inputSort: '数字越小越前',
      inputDesc: '1000字符内',
    },
    validate: {
      nameRequired: '请输入题库名称，必填且不超过200字符',
      nameMax: '题库名称长度不能超过200字符',
      sortRequired: '请输入排序值',
      sortPattern: '排序值只允许正整数',
    },
    tips: {
      course: '可选项。关联课程后，该题库可被课程引用；不关联课程则为独立题库。',
      tags: '输入标签后按 Enter 或逗号添加，支持多个标签；点击标签右侧 × 可删除。',
    },
    dialog: {
      add: '新增题库',
      edit: '编辑题库',
    },
  },
}
