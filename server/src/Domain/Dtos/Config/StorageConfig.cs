namespace Domain.Dtos.Config
{
    /// <summary>
    /// 存储服务配置 (SysConfig表 Type='Storage')
    /// </summary>
    public class StorageConfig
    {
        // 存储介质（本地/OSS）与 OSS Bucket/Bucket 域名等由服务器静态配置（FileServer + Aliyun:Oss）决定，
        // 不属于后台动态配置，故不在此 DTO 声明（避免"改了没用"的误导）。

        #region 附件上传设置
        /// <summary>
        /// 附件上传目录
        /// </summary>
        public string FilePath { get; set; } = "upload";

        /// <summary>
        /// 附件保存方式
        /// </summary>
        public int FileSave { get; set; } = 2;

        /// <summary>
        /// 编辑器远程图片上传
        /// </summary>
        public int FileRemote { get; set; }

        /// <summary>
        /// 附件上传类型
        /// </summary>
        public string FileExtension { get; set; } = "gif,jpg,jpeg,png,bmp,webp,rar,zip,doc,xls,txt,docx,xls,xlsx,pdf";

        /// <summary>
        /// 视频上传类型（mp4/webm 默认纳入；已有环境若在后台存过 Storage 配置，需同步在后台保存一次使新白名单生效）
        /// </summary>
        public string VideoExtension { get; set; } = "flv,mp3,mp4,avi,webm,mov";

        /// <summary>
        /// 文件上传大小
        /// </summary>
        public int AttachSize { get; set; } = 51200;

        /// <summary>
        /// 视频上传大小
        /// </summary>
        public int VideoSize { get; set; } = 102400;

        /// <summary>
        /// 图片上传大小
        /// </summary>
        public int ImgSize { get; set; } = 10240;

        /// <summary>
        /// 图片最大高度(像素)
        /// </summary>
        public int ImgMaxHeight { get; set; } = 1600;

        /// <summary>
        /// 图片最大宽度(像素)
        /// </summary>
        public int ImgMaxWidth { get; set; } = 1600;

        /// <summary>
        /// 生成缩略图高度(像素)
        /// </summary>
        public int ThumbnailHeight { get; set; } = 300;

        /// <summary>
        /// 生成缩略图宽度(像素)
        /// </summary>
        public int ThumbnailWidth { get; set; } = 300;

        /// <summary>
        /// 缩略图生成方式
        /// </summary>
        public string ThumbnailMode { get; set; } = "Cut";
        #endregion

        #region 水印设置
        /// <summary>
        /// 图片水印类型
        /// </summary>
        public int WatermarkType { get; set; }

        /// <summary>
        /// 图片水印位置
        /// </summary>
        public int WatermarkPosition { get; set; } = 9;

        /// <summary>
        /// 图片生成质量
        /// </summary>
        public int WatermarkImgQuality { get; set; } = 80;

        /// <summary>
        /// 图片水印文件
        /// </summary>
        public string WatermarkPic { get; set; } = "watermark.png";

        /// <summary>
        /// 水印透明度
        /// </summary>
        public int WatermarkTransparency { get; set; } = 5;

        /// <summary>
        /// 水印文字
        /// </summary>
        public string WatermarkText { get; set; } = "Neat";

        /// <summary>
        /// 文字字体
        /// </summary>
        public string WatermarkFont { get; set; } = "Tahoma";

        /// <summary>
        /// 文字大小(像素)
        /// </summary>
        public int WatermarkFontSize { get; set; } = 12;
        #endregion
    }
}
