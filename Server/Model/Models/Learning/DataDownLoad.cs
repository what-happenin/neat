using System;
using System.Collections.Generic;
using System.Text;

namespace Tiger.Module.Train
{
    /// <summary>
    /// 资料下载
    /// </summary>
    public class DataDownLoad
    {
        /// <summary>
        /// 课程Id
        /// </summary>
        public long? CourseId { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string? Content { get; set; }

        /// <summary>
        /// 顺序
        /// </summary>
        public int Sorting { get; set; }
        
        /// <summary>
        /// 启用禁用
        /// </summary>
        public bool Enable { get; set; }
        
        /// <summary>
        /// 文件路径
        /// </summary>
        public string? FileUrl { get; set; }

        /// <summary>
        /// 浏览量
        /// </summary>
        public int PageView { get; set; }


    }
}
