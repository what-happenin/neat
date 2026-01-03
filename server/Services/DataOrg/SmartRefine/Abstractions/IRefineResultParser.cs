using System.Collections.Generic;

namespace Services.DataOrg.SmartRefine.Abstractions
{
    public interface IRefineResultParser
    {
        object Parse(string content);
        List<object> ParseBatch(string content, int expectedCount);
    }
}
