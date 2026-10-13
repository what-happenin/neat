namespace Domain.Dtos.Config
{
    /// <summary>
    /// 存储服务配置 (SysConfig表 Type='Storage')
    /// </summary>
    public class StorageConfig
    {
        /// <summary>
        /// 文件服务器标识：Local | AliyunOss（仅作记录/展示；实际存储介质由 appsettings 的 FileServer 启动时决定，见 StorageExtensions）
        /// </summary>
        public string Provider { get; set; } = "Local";

        /// <summary>
        /// 阿里云OSS Bucket 名称
        /// </summary>
        public string? BucketName { get; set; }

        /// <summary>
        /// 公网访问域名（CDN或自定义域名）
        /// </summary>
        public string? PublicDomain { get; set; }

        /// <summary>
        /// 是否已配置密钥 (从环境变量检测)
        /// </summary>
        public bool HasSecret { get; set; }

        // AccessKeyId 和 Secret 已移除，改为从环境变量获取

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
        /// 视频上传类型
        /// </summary>
        public string VideoExtension { get; set; } = "flv,mp3,mp4,avi";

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
