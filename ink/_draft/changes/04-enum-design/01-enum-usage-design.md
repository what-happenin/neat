---
title: 01-枚举使用方案设计
---


一、方案目标
	1.	枚举集中管理，避免零散、重复定义
	2.	前后端数据源统一，表单和列表共用
	3.	保留未来可扩展能力（全局控制、国际化）
	4.	避免动态数据字典复杂化，第一版不引入数据库存储枚举

⸻

二、后端设计

1. 枚举定义位置

/Model/Enums
    ExamType.cs
    CourseStatus.cs
    UserRole.cs

	•	枚举只定义业务值，不要写中文或 DisplayName
	•	Display/文本由统一接口提供

⸻

2. 枚举接口统一输出

```csharp
public record EnumItemDto
{
    public int Value { get; init; }
    public string Name { get; init; } = "";
    public string Text { get; init; } = ""; // 后续国际化可改
}

public static class EnumHelper
{
    public static List<EnumItemDto> ToList<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T))
            .Cast<T>()
            .Select(e => new EnumItemDto
            {
                Value = Convert.ToInt32(e),
                Name = e.ToString(),
                Text = e.ToString() // 初版直接同Name
            }).ToList();
    }
}
```

	•	使用方式：列表/表单/前端接口统一调用 `EnumHelper.ToList<T>()`
	•	规则：后端只维护枚举值和业务含义，展示文本由接口提供

⸻

3. 后端接口示例

```csharp
[HttpGet("exam-types")]
public IActionResult GetExamTypes()
{
    return Ok(EnumHelper.ToList<ExamType>());
}
```

	•	前端无需硬编码中文
	•	可扩展支持国际化或全局控制

⸻

三、前端设计
	1.	只保留 Value 使用业务判断
	2.	显示文本从后端接口获取

const enums = await fetch('/api/enums/exam-types').then(res => res.json());
// 表单/列表共用 enums

	•	规则：前端不要自己写枚举文本，统一使用接口返回
	•	列表筛选、表单下拉共用一套数据源

⸻

四、零散处理与扩展策略
	1.	零散 switch / AutoMapper 显示处理
	•	可逐步替换成统一 EnumHelper 输出
	2.	未来扩展
	•	国际化：修改 EnumHelper 的 Text 输出即可
	•	全局控制/动态修改：可以后续引入数据库字典，但接口形态不变

⸻

五、总结方案（直接执行）
	1.	第一版：
	•	枚举定义在 /Model/Enums
	•	列表/表单共用 `EnumHelper.ToList<T>()` 接口输出
	•	前端使用接口，不重复定义中文
	2.	不需要：
	•	动态字典表
	•	前端重复枚举定义
	3.	可扩展：
	•	国际化
	•	全局控制/数据库字典

