import ManagerRoutes from './manager'
import MemberRoutes from './member'
import ArticleRoutes from './article'
import ApplyRoutes from './apply'
import SettingRoutes from './setting'

// Business Modules - 可在裁剪时移除
import DataOrgRoutes from './data-org'
import LearningRoutes from './learning'
import TestingRoutes from './testing'

export const appRoutes = [
    //设置模块
    ...SettingRoutes,
    //管理员
    ...ManagerRoutes,
    //会员
    ...MemberRoutes,
    //文章
    ...ArticleRoutes,
    
    //应用模块
    ...ApplyRoutes,
    
    //数字整理 (DataOrg)
    ...DataOrgRoutes,
    
    // 教学模块 (Learning)
    ...LearningRoutes,
    // 测评模块 (Testing)
    ...TestingRoutes
]
