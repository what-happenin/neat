#!/usr/bin/env python3
# -*- coding: utf-8 -*-

"""
================================================================================
文件编码转换工具 - UTF-8 + LF 统一脚本
================================================================================

功能说明：
    遍历 项目的 Server 目录及其子目录中的所有代码文件，
    将它们统一转换为 UTF-8 编码 + LF 换行符格式。

适用项目：
    后端服务
    项目路径: edua/Server/

使用方法：
    方法1 - 处理 Server 目录（推荐）:
        cd edua
        python scripts/dev/convert_encoding.py server
    
    方法2 - 处理指定目录:
        python scripts/dev/convert_encoding.py /path/to/directory
    
    方法3 - 处理脚本所在目录:
        python scripts/dev/convert_encoding.py

环境要求：
    Python 版本: Python 3.7 及以上（推荐 Python 3.13.3）
    
    必需依赖库: chardet (用于自动检测文件编码)

安装步骤：
    1. 安装 Python (如果未安装):
       - Windows: 访问 https://www.python.org/downloads/ 下载安装
       - 安装时勾选 "Add Python to PATH"
    
    2. 确保 pip 已安装:
       python -m ensurepip --default-pip
    
    3. 安装 chardet 库:
       python -m pip install chardet
    
    4. 验证安装:
       python --version
       python -m pip list | findstr chardet

处理文件类型：
    .cs, .c, .h, .cpp, .hpp, .java, .py, .js, .ts, .json, .xml, .txt

排除目录：
    node_modules, .git, .vs, bin, obj, __pycache__, venv

转换内容：
    - GB2312/GBK → UTF-8 (中文编码)
    - UTF-8-SIG → UTF-8 (移除 BOM)
    - CRLF → LF (Windows 换行符 → Unix 换行符)
    - 其他编码 → UTF-8

注意事项：
    ⚠️  建议在转换前先提交 Git 或备份文件
    ⚠️  转换后请检查代码是否正常编译运行
    ⚠️  首次运行建议先在测试目录验证

作者: AI Assistant
日期: 2025-12-21
版本: 1.0.0
================================================================================
"""

import os
import sys
import chardet
from pathlib import Path

# 设置控制台编码为 UTF-8（Windows 兼容）
if sys.platform == 'win32':
    try:
        sys.stdout.reconfigure(encoding='utf-8')
    except:
        pass

# 配置：需要处理的文件扩展名
FILE_EXTENSIONS = ['.cs', '.c', '.h', '.cpp', '.hpp', '.java', '.py', '.js', '.ts', '.json', '.xml', '.txt', '.md', '.markdown']

# 配置：需要排除的目录
EXCLUDE_DIRS = ['node_modules', '.git', '.vs', 'bin', 'obj', '__pycache__', 'venv', 'scripts', '.nuxt', '.output', 'dist']


def detect_encoding(file_path):
    """检测文件编码"""
    try:
        with open(file_path, 'rb') as file:
            raw_data = file.read()
            if not raw_data:
                return 'utf-8', 1.0  # 空文件默认为 UTF-8
            result = chardet.detect(raw_data)
            return result['encoding'], result['confidence']
    except Exception as e:
        print(f'❌ 检测编码失败 {file_path}: {e}')
        return None, 0


def convert_to_utf8_lf(file_path):
    """将文件转换为 UTF-8 编码 + LF 换行符"""
    try:
        # 检测原始编码
        encoding, confidence = detect_encoding(file_path)
        
        if encoding is None:
            return False
        
        # 读取文件内容
        try:
            # 使用 newline='' 防止 Python 自动将 CRLF 转换为 LF，从而无法检测到原始换行符
            with open(file_path, 'r', encoding=encoding, errors='ignore', newline='') as file:
                content = file.read()
        except Exception as e:
            print(f'❌ 读取文件失败 {file_path} (编码: {encoding}): {e}')
            return False
        
        # 检查是否需要转换
        needs_conversion = False
        conversion_info = []
        
        # 检查编码
        if encoding and encoding.lower() not in ['utf-8', 'utf8', 'ascii']:
            needs_conversion = True
            conversion_info.append(f'{encoding} → UTF-8')
        
        # 检查换行符
        has_crlf = '\r\n' in content
        has_cr = '\r' in content.replace('\r\n', '')
        
        if has_crlf or has_cr:
            needs_conversion = True
            if has_crlf:
                conversion_info.append('CRLF → LF')
            if has_cr:
                conversion_info.append('CR → LF')
            # 统一换行符为 LF
            content = content.replace('\r\n', '\n').replace('\r', '\n')
        
        # 如果需要转换，则写入文件
        if needs_conversion:
            with open(file_path, 'w', encoding='utf-8', newline='\n') as file:
                file.write(content)
            
            print(f'✅ 已转换: {file_path}')
            print(f'   转换内容: {", ".join(conversion_info)}')
            return True
        else:
            print(f'⏭️  无需转换: {file_path} (已是 UTF-8 LF)')
            return False
            
    except Exception as e:
        print(f'❌ 转换失败 {file_path}: {e}')
        return False


def should_process_file(file_path):
    """判断是否应该处理该文件"""
    # 检查文件扩展名
    ext = os.path.splitext(file_path)[1].lower()
    return ext in FILE_EXTENSIONS


def should_skip_directory(dir_name):
    """判断是否应该跳过该目录"""
    return dir_name in EXCLUDE_DIRS


def process_directory(directory):
    """遍历目录并处理文件"""
    directory = os.path.abspath(directory)
    print(f'\n📁 开始处理目录: {directory}')
    print(f'📋 处理文件类型: {", ".join(FILE_EXTENSIONS)}')
    print(f'🚫 排除目录: {", ".join(EXCLUDE_DIRS)}')
    print('=' * 80)
    
    total_files = 0
    converted_files = 0
    skipped_files = 0
    
    for root, dirs, files in os.walk(directory):
        # 过滤掉需要排除的目录
        dirs[:] = [d for d in dirs if not should_skip_directory(d)]
        
        for file in files:
            if should_process_file(file):
                file_path = os.path.join(root, file)
                total_files += 1
                
                if convert_to_utf8_lf(file_path):
                    converted_files += 1
                else:
                    skipped_files += 1
    
    print('=' * 80)
    print(f'\n📊 处理完成统计:')
    print(f'   总文件数: {total_files}')
    print(f'   已转换: {converted_files}')
    print(f'   无需转换: {skipped_files}')
    print(f'   失败: {total_files - converted_files - skipped_files}')


def main():
    """主函数"""
    print('=' * 80)
    print('🔧 EDUA 项目 - 文件编码 UTF-8 + LF 转换工具')
    print('=' * 80)
    
    # 确定要处理的目录
    if len(sys.argv) > 1:
        target_dir = sys.argv[1]
    else:
        # 默认使用脚本所在目录的父目录
        script_dir = os.path.dirname(os.path.abspath(__file__))
        target_dir = os.path.dirname(script_dir)
        print(f'💡 提示: 未指定目录，将处理项目根目录: {target_dir}')
        print(f'💡 推荐用法: python scripts/convert_to_utf8_lf.py Server')
    
    # 检查目录是否存在
    if not os.path.exists(target_dir):
        print(f'❌ 错误: 目录不存在 - {target_dir}')
        sys.exit(1)
    
    if not os.path.isdir(target_dir):
        print(f'❌ 错误: 不是有效的目录 - {target_dir}')
        sys.exit(1)
    
    # 处理目录
    try:
        process_directory(target_dir)
    except KeyboardInterrupt:
        print('\n\n⚠️  用户中断操作')
        sys.exit(0)
    except Exception as e:
        print(f'\n\n❌ 发生错误: {e}')
        sys.exit(1)


if __name__ == '__main__':
    main()

