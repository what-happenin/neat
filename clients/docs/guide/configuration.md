---
title: 配置说明
order: 999
lastUpdated: true
---

# 配置说明

本项目的所有配置均采用“约定大于配置”的原则。

## 环境变量

### 前端 (.env)

位于 `admin/.env`：

```properties
VITE_API_URL=http://localhost:5000  # 后端 API 地址
VITE_APP_TITLE=Neat Admin           # 站点标题
```

### 后端 (appsettings.json)

位于 `server/API/appsettings.json`：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=NeatDB;Trusted_Connection=True;"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyHere...",
    "Issuer": "Neat",
    "Audience": "NeatUser"
  }
}
```
