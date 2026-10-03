using AutoMapper;
using Domain.Entities.Manager;
using Domain.Dtos.Manager;
using Domain.Entities.System;

namespace Domain.Profiles
{
    /// <summary>
    /// 管理员实体映射
    /// </summary>
    public class ManagerProfile : Profile
    {
        public ManagerProfile()
        {
            //管理员,将源数据映射到DTO
            CreateMap<Managers, ManagersDto>()
                .ForMember(
                    static dest => dest.UserName,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.UserName : null);
                    }
                ).ForMember(
                    static dest => dest.Email,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.Email : null);
                    }
                ).ForMember(
                    static dest => dest.Phone,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.PhoneNumber : null);
                    }
                ).ForMember(
                    static dest => dest.RoleId,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.UserRoles.FirstOrDefault().RoleId : 0);
                    }
                ).ForMember(
                    static dest => dest.OrgId,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.OrgId : null);
                    }
                ).ForMember(
                    static dest => dest.OrgName,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null && src.User.Org != null ? src.User.Org.Name : null);
                    }
                ).ForMember(
                    static dest => dest.Status,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.Status : 0);
                    }
                ).ForMember(
                    static dest => dest.LastLoginIp,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.LastLoginIp : null);
                    }
                ).ForMember(
                    static dest => dest.LastLoginTime,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.LastLoginTime : null);
                    }
                ).ForMember(
                    static dest => dest.RoleTitle,
                    static opt =>
                    {
                        opt.MapFrom(static src => (src.User != null && src.User.UserRoles != null && src.User.UserRoles.Any())
                            ? src.User.UserRoles.First().Role.Title
                            : string.Empty);
                    }
                ).ForMember(
                    static dest => dest.LockoutEnd,
                    static opt =>
                    {
                        // 转换为本地时间
                        opt.MapFrom(static src => src.User != null && src.User.LockoutEnd.HasValue ? src.User.LockoutEnd.Value.ToLocalTime() : (DateTimeOffset?)null);
                    }
                ).ForMember(
                    static dest => dest.LockoutEnabled,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.LockoutEnabled : false);
                    }
                ).ForMember(
                    static dest => dest.AccessFailedCount,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.AccessFailedCount : 0);
                    }
                ).ForMember(
                    static dest => dest.PhoneNumberConfirmed,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.PhoneNumberConfirmed : false);
                    }
                ).ForMember(
                    static dest => dest.EmailConfirmed,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.EmailConfirmed : false);
                    }
                ).ForMember(
                    static dest => dest.ModifiedTime,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.ModifiedTime);
                    }
                );
            CreateMap<Managers, ManagersEditDto>();
            //管理员,将DTO映射到源数据
            CreateMap<ManagersDto, Managers>();
            CreateMap<ManagersEditDto, Managers>();

            //管理角色,将源数据映射到DTO
            CreateMap<ApplicationRole, ManagerRolesDto>();
            CreateMap<ApplicationRole, ManagerRolesEditDto>();
            //管理角色,将DTO映射到源数据
            CreateMap<ManagerRolesDto, ApplicationRole>();
            CreateMap<ManagerRolesEditDto, ApplicationRole>();

            //管理日志,将源数据映射到DTO
            CreateMap<ManagerLogs, ManagerLogsDto>()
                .ForMember(static dest => dest.CreatedTime, static opt => opt.MapFrom(static src => src.CreatedTime));
            //管理日志,将DTO映射到源数据
            CreateMap<ManagerLogsDto, ManagerLogs>()
                .ForMember(static dest => dest.CreatedTime, static opt => opt.Ignore());

            //管理菜单,将源数据映射到DTO
            CreateMap<ManagerMenus, ManagerMenusDto>();

            CreateMap<ManagerMenus, ManagerMenusEditDto>();

            //管理菜单,将DTO映射到源数据
            CreateMap<ManagerMenusEditDto, ManagerMenus>();

            //管理菜单,将源数据映射到客户端DTO
            CreateMap<ManagerMenus, ManagerMenusClientDto>()
                .ForMember(static dest => dest.Href, static opt => opt.MapFrom(static src => src.LinkUrl));
        }
    }
}
