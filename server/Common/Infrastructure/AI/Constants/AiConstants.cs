namespace Common.Infrastructure.AI.Constants
{
    public static class AiConstants
    {
        public static class ChatRoles
        {
            public const string System = "system";
            public const string User = "user";
            public const string Assistant = "assistant";
        }

        public static class BailianModels
        {
            /// <summary>
            /// 通义千问-Max (默认，能力最强)
            /// </summary>
            public const string QwenMax = "qwen-max";

            /// <summary>
            /// 通义千问-Plus (均衡)
            /// </summary>
            public const string QwenPlus = "qwen-plus";

            /// <summary>
            /// 通义千问-Turbo (速度快)
            /// </summary>
            public const string QwenTurbo = "qwen-turbo";

            /// <summary>
            /// 通义千问-Flash (极速，免费额度多)
            /// </summary>
            public const string QwenFlash = "qwen-flash";

            /// <summary>
            /// 通义千问-VL-Flash (多模态)
            /// </summary>
            public const string Qwen3VlFlash = "qwen3-vl-flash";

            /// <summary>
            /// 通义千问-VL-Plus (多模态)
            /// </summary>
            public const string Qwen3VlPlus = "qwen3-vl-plus";
        }
    }
}
