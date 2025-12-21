# EDUA 项目运维脚本目录

本目录包含 EDUA 在线教育平台的运维部署脚本和工具。

## 📁 目录结构

```
scripts/
├── README.md                    # 本文档
└── convert_to_utf8_lf.py       # 文件编码转换工具
```

## 🛠️ 脚本列表

### 1. convert_to_utf8_lf.py - 文件编码转换工具

**功能**: 将项目中的代码文件统一转换为 UTF-8 编码 + LF 换行符格式

**适用场景**:
- 团队协作时统一代码编码格式
- 解决中文乱码问题
- Git 提交前规范化文件格式
- 跨平台开发环境兼容

**使用方法**:

```bash
# 方法1: 处理 Server 目录（推荐）
cd edua
python scripts/convert_to_utf8_lf.py Server

# 方法2: 处理指定目录
python scripts/convert_to_utf8_lf.py /path/to/directory

# 方法3: 处理整个项目
python scripts/convert_to_utf8_lf.py
```

**环境要求**:

| 项目 | 要求 | 说明 |
|------|------|------|
| Python 版本 | ≥ 3.7 | 推荐 3.13.3 |
| 必需依赖 | chardet | 用于编码检测 |

**安装步骤**:

```bash
# 1. 检查 Python 版本
python --version

# 2. 确保 pip 已安装
python -m ensurepip --default-pip

# 3. 安装 chardet 库
python -m pip install chardet

# 4. 验证安装
python -m pip list | findstr chardet
```

**处理文件类型**:
- `.cs` - C# 源代码
- `.c`, `.h`, `.cpp`, `.hpp` - C/C++ 代码
- `.java` - Java 代码
- `.py` - Python 脚本
- `.js`, `.ts` - JavaScript/TypeScript
- `.json`, `.xml`, `.txt` - 配置文件

**排除目录**:
- `node_modules` - Node.js 依赖
- `.git` - Git 版本控制
- `.vs` - Visual Studio 配置
- `bin`, `obj` - 编译输出
- `__pycache__` - Python 缓存
- `venv` - Python 虚拟环境
- `scripts` - 本脚本目录

**转换内容**:
- `GB2312/GBK → UTF-8` (中文编码转换)
- `UTF-8-SIG → UTF-8` (移除 BOM 标记)
- `CRLF → LF` (Windows 换行符 → Unix 换行符)
- 其他编码 → UTF-8

**执行结果示例**:

```
================================================================================
🔧 EDUA 项目 - 文件编码 UTF-8 + LF 转换工具
================================================================================

📁 开始处理目录: C:\Users\xxx\edua\Server
📋 处理文件类型: .cs, .c, .h, .cpp, .hpp, .java, .py, .js, .ts, .json, .xml, .txt
🚫 排除目录: node_modules, .git, .vs, bin, obj, __pycache__, venv, scripts
================================================================================
✅ 已转换: C:\Users\xxx\edua\Server\API\Program.cs
   转换内容: GB2312 → UTF-8
⏭️  无需转换: C:\Users\xxx\edua\Server\API\appsettings.json (已是 UTF-8 LF)
...
================================================================================

📊 处理完成统计:
   总文件数: 521
   已转换: 75
   无需转换: 446
   失败: 0
```

**注意事项**:

⚠️ **重要提醒**:
1. 转换前请先提交 Git 或备份文件
2. 转换后请检查代码是否正常编译运行
3. 首次运行建议先在测试目录验证
4. 大型项目处理可能需要几分钟时间

✅ **最佳实践**:
1. 在 Git 分支上进行转换测试
2. 转换后运行项目测试用例
3. 团队统一使用此工具保持一致性
4. 配置 `.gitattributes` 文件锁定换行符格式

## 📝 维护日志

| 日期 | 版本 | 说明 |
|------|------|------|
| 2025-12-21 | 1.0.0 | 初始版本，添加编码转换工具 |

## 👥 联系方式

如有问题或建议，请联系项目维护团队。

---

**EDUA 在线教育平台** © 2025

