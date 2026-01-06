using AutoMapper;
using Model.Dtos.DataOrg.SmartRefine;
using Model.Entities.DataOrg;
using Newtonsoft.Json.Linq;

namespace Model.Profiles.DataOrg
{
    public class SmartRefineProfile : Profile
    {
        public SmartRefineProfile()
        {
            // TemplateGroup
            CreateMap<RefineTemplateGroup, TemplateGroupDto>();
            CreateMap<TemplateGroupReqDto, RefineTemplateGroup>();
            CreateMap<RefineTemplateGroup, TemplateGroupReqDto>();

            // Template
            CreateMap<RefineTemplate, TemplateDto>()
                .ForMember(d => d.GroupName, opt => opt.MapFrom(s => s.Group != null ? s.Group.Name : null))
                .ForMember(d => d.FileName, opt => opt.MapFrom(s => GetFileName(s)))
                .ForMember(d => d.Path, opt => opt.MapFrom(s => s.TemplateFile != null ? s.TemplateFile.Path : null));
                //.ForMember(d => d.UpdatedTime, opt => opt.MapFrom(s => s.ModifiedTime));

            CreateMap<TemplateReqDto, RefineTemplate>();
            CreateMap<RefineTemplate, TemplateReqDto>();
        }

        private static string? GetFileName(RefineTemplate s)
        {
            if (s.TemplateFile == null) return null;
            if (!string.IsNullOrEmpty(s.TemplateFile.MetaJson))
            {
                try
                {
                    var obj = JObject.Parse(s.TemplateFile.MetaJson);
                    var name = obj.Value<string>("OriginalName");
                    if (!string.IsNullOrEmpty(name)) return name;
                }
                catch { }
            }
            return !string.IsNullOrEmpty(s.TemplateFile.Path) ? System.IO.Path.GetFileName(s.TemplateFile.Path) : null;
        }
    }
}
