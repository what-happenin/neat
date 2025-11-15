using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models.Train
{
    // 章节内容基类
    public class ChapterContent
    {
        /// <summary>
        /// 章节Id
        /// </summary>
        public long ChapterId { get; set; }
        /// <summary>
        /// 内容类型
        /// </summary>
        public int ContentType { get; set; } // Task, Assignment, Knowledge, Resource
        /// <summary>
        /// 指向具体内容的ID
        /// </summary>
        public long ContentId { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string? Title { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int SortOrder { get; set; }
        /// <summary>
        /// 是否可选
        /// </summary>
        public bool IsOptional { get; set; }

    }
}