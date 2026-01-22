---
title: 枚举开发使用指南
---

# 枚举开发使用指南

本文档旨在指导后端和前端开发人员如何正确定义、使用和维护系统中的枚举类型，以确保数据的一致性和前后端交互的高效性。

## 一、 后端开发指南

### 1. 枚举定义原则

*   **目录结构**：枚举文件应遵循 "One Business Table One Enum" 原则，放置在 `Model/Enums/{Module}/` 目录下。例如 `Model/Enums/Testing/QuestionEnums.cs` 包含 `QuestionType` 和 `QuestionDifficulty`。
*   **基础枚举**：通用/系统级枚举放置在 `Common/Enums/` 目录下。
*   **命名规范**：使用 PascalCase 命名，尽量与数据库字段或业务概念保持一致。

### 2. 添加新枚举

在定义枚举时，必须添加 `[Description]` 和 `[EnumMeta]` 特性，以便前端能自动获取文本和样式。

```csharp
using System.ComponentModel;
using Common.Attributes;

public enum QuestionStatus
{
    [Description("草稿")]
    [EnumMeta(TagType = "info")]
    Draft = 0,

    [Description("已发布")]
    [EnumMeta(TagType = "success")]
    Published = 1,

    [Description("已下架")]
    [EnumMeta(TagType = "danger")]
    Offline = 2
}
```

*   `[Description]`: 用于显示枚举的中文名称（Label）。
*   `[EnumMeta(TagType = "...")]`: 用于前端 UI 显示的样式，对应 Element Plus 的 `type` (success, warning, danger, info, primary)。

### 3. 在 DTO 中使用

在返回给前端的 DTO 中，建议同时返回枚举值（int）和枚举文本（string）。
使用 AutoMapper 时，利用 `EnumExtensions.DisplayName()` 扩展方法。

```csharp
// Entity
public QuestionType Type { get; set; }

// DTO
public int Type { get; set; }
public string TypeStr { get; set; } // "单选题"

// Mapping Profile
CreateMap<Question, QuestionDto>()
    .ForMember(dest => dest.TypeStr, opt => opt.MapFrom(src => src.Type.DisplayName()));
```

## 二、 前端开发指南

### 1. 获取枚举数据

前端统一使用 `src/stores/enums.js` (Pinia Store) 来获取枚举数据。

#### 获取单个枚举

```javascript
import { useEnumStore } from '@/stores/enums'

const enumStore = useEnumStore()
const statusOptions = ref([])

// 在 onMounted 或 setup 中加载
const loadData = async () => {
    statusOptions.value = await enumStore.getEnum('QuestionStatus')
}
```

#### 批量获取枚举

```javascript
await enumStore.getEnums(['QuestionType', 'QuestionDifficulty'])
```

### 2. 在列表页中使用 (自动样式)

后端已配置 `tag` 属性，前端可以直接使用。

```html
<el-table-column label="状态" align="center">
  <template #default="scope">
    <el-tag :type="getMeta(scope.row.status).tag">
      {{ getMeta(scope.row.status).label }}
    </el-tag>
  </template>
</el-table-column>
```

```javascript
// 辅助函数
const getMeta = (value) => {
    const item = statusOptions.value.find(x => x.value === value)
    return item ? { label: item.label, tag: item.tag } : { label: '-', tag: '' }
}
```

### 3. 覆盖后端样式 (可选)

如果特定页面需要不同的样式，可以在前端定义映射覆盖后端配置。

```javascript
const customTags = {
    1: 'warning' // 强制将 value=1 显示为 warning 样式
}

const getMetaWithOverride = (value) => {
    const item = statusOptions.value.find(x => x.value === value)
    // 优先使用前端映射
    const tag = customTags[value] || (item ? item.tag : '')
    return { label: item ? item.label : '-', tag }
}
```

## 三、 API 接口说明

*   **GET /api/common/enums/{enumName}**: 获取指定枚举的列表。
*   **GET /api/common/enums/batch?names=A,B**: 批量获取。

**返回结构**:

```json
[
  {
    "value": 1,
    "label": "已发布",
    "name": "Published",
    "tag": "success"
  }
]
```
