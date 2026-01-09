namespace Services.DataOrg.SmartRefine.Constants
{
    public static class RefineConstants
    {
        public static class ProcessorTypes
        {
            public const string LLM = "LLM";
            public const string Rule = "Rule";
        }

        public static class Paths
        {
            public const string OcrTemp = "temp/ocr/";
            public const string JobLog = "job.log";
        }
        
        public static class IssueCodes
        {
             public const string EmptyResponse = "EmptyResponse";
             public const string JsonParseError = "JsonParseError";
             public const string NullResponse = "NullResponse";
             public const string SystemError = "SystemError";
             public const string BatchSystemError = "BatchSystemError";
        }
    }
}
