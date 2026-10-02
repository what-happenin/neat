using AutoMapper;
using Domain.Dtos.DataOrg.SmartRefine;
using Domain.Entities.DataOrg;
using Newtonsoft.Json.Linq;

namespace Domain.Profiles.DataOrg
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
                .ForMember(static d => d.GroupName, static opt => opt.MapFrom(static s => s.Group != null ? s.Group.Name : null))
                .ForMember(static d => d.FileName, static opt => opt.MapFrom(static s => GetFileName(s)))
                .ForMember(static d => d.Path, static opt => opt.MapFrom(static s => s.TemplateFile != null ? s.TemplateFile.Path : null));
            //.ForMember(d => d.UpdatedTime, opt => opt.MapFrom(s => s.ModifiedTime));

            CreateMap<TemplateReqDto, RefineTemplate>();
            CreateMap<RefineTemplate, TemplateReqDto>();
        }

        private static string? GetFileName(RefineTemplate s)
        {
            if (s.TemplateFile == null)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(s.TemplateFile.MetaJson))
            {
                try
                {
                    var obj = JObject.Parse(s.TemplateFile.MetaJson);
                    var name = obj.Value<string>("OriginalName");
                    if (!string.IsNullOrEmpty(name))
                    {
                        return name;
                    }
                }
                catch { }
            }
            return !string.IsNullOrEmpty(s.TemplateFile.Path) ? Path.GetFileName(s.TemplateFile.Path) : null;
        }
    }
}
