namespace Common.Options
{
    public class TencentOptions
    {
        public const string SectionName = "Tencent";
        /// <summary>
        /// Secret ID
        /// </summary>
        public string SecretId { get; set; }
        /// <summary>
        /// Secret Key
        /// </summary>
        public string SecretKey { get; set; }
        /// <summary>
        /// App ID (SDK AppID)
        /// </summary>
        public string AppId { get; set; }
    }
}
