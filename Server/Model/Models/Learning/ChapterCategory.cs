
// 章节分类
    public class ChapterCategory
    {
        public long Id { get; set; }
        public long CourseId { get; set; }
        public long? ParentId { get; set; } // 支持层级分类
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Sorting { get; set; }
        public bool Enable { get; set; }
        
    
    }