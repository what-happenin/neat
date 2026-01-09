# 用户登录功能设计

## 1. 需求背景
支持用户通过手机号+验证码登录。

## 2. 接口设计
- POST /api/auth/login
- POST /api/auth/send-code

## 3. 数据库设计
- User 表新增 LastLoginTime 字段
