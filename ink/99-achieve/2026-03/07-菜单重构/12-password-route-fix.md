# 修改密码 404 错误修复与路由配置重构

## 1. 问题描述
所有用户（包括超级管理员和校管账号）点击右上角下拉菜单中的“修改密码”时，页面提示 404 错误。

## 2. 问题分析
- **前端链接**: `admin/src/pages/home/index.vue` 中，修改密码链接指向 `/manager/password`。
- **路由配置**: 检查 `admin/src/router/config.js`，发现该文件中缺少 `/manager/password` 的路由定义。
- **组件存在**: `admin/src/pages/manager/password.vue` 组件文件存在且功能正常。

## 3. 解决方案
在 `admin/src/router/config.js` 中添加缺失的路由配置。由于修改密码页面需要显示在主框架内（包含侧边栏和顶部导航），该路由应作为 `Home` 路由的子路由。

### 3.1 路由添加
```javascript
{
    path: 'manager/password',
    name: 'ManagerPassword',
    component: () => import('../pages/manager/password.vue'),
    meta: {
        title: '修改密码',
        requiresAuth: true,
    }
}
```

### 3.2 代码重构
借此机会对 `admin/src/router/config.js` 进行了重构，以提高代码可读性：
- 将账户相关路由（登录、注册、找回密码等）提取为 `accountRoutes` 数组。
- 将重定向路由提取为 `redirectRoutes` 数组。
- 将错误页面路由提取为 `errorRoutes` 数组。
- 在 `export default` 中使用扩展运算符 (`...`) 组合这些路由数组。

## 4. 验证结果
- 点击“修改密码”链接，页面能正确跳转至 `/manager/password`。
- 修改密码界面正常显示，且位于系统主框架内。
- 其他路由（登录、注册、404等）功能保持不变。
