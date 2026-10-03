using Domain.Dtos.DataOrg.SmartRefine;

namespace Services.Modules.DataOrg.SmartRefine.Abstractions
{
    public interface IPromptBuilder
    {
        string Build(object data, RefineConfig config);
        string BuildBatch(List<object> data, RefineConfig config);
    }
}
