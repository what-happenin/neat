// 首页原型数据（写死，不对接后端）
// note/15 去重：快捷入口/示例能力/最新动态已并入工作台，首页仅保留公告头条
import type { IAnnouncement } from '@/pages/message/data'
import { announcements } from '@/pages/message/data'

/** 首页公告头条（取最新 2 条） */
export const noticeList: IAnnouncement[] = announcements.slice(0, 2)
