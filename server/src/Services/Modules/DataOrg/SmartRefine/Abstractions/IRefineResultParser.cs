namespace Services.Modules.DataOrg.SmartRefine.Abstractions
{
    public interface IRefineResultParser
    {
        object Parse(string content);
        List<object> ParseBatch(string content, int expectedCount);
    }
}
