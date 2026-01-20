using AutoMapper;
using Domain.Entities;
using Domain.Dtos;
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
                    dest => dest.UserName,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.UserName : null);
                    }
                ).ForMember(
                    dest => dest.Email,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.Email : null);
                    }
                ).ForMember(
                    dest => dest.Phone,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.PhoneNumber : null);
                    }
                ).ForMember(
                    dest => dest.RoleId,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User!.UserRoles!.FirstOrDefault()!.RoleId : 0);
                    }
                ).ForMember(
                    dest => dest.OrgId,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.OrgId : null);
                    }
                ).ForMember(
                    dest => dest.OrgName,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null && src.User.Org != null ? src.User.Org.Name : null);
                    }
                ).ForMember(
                    dest => dest.Status,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.Status : (byte)0);
                    }
                ).ForMember(
                    dest => dest.LastLoginIp,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.LastLoginIp : null);
                    }
                ).ForMember(
                    dest => dest.LastLoginTime,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.LastLoginTime : null);
                    }
                ).ForMember(
                    dest => dest.RoleTitle,
                    opt =>
                    {
                        opt.MapFrom(src => (src.User != null && src.User.UserRoles != null && src.User.UserRoles.Any()) 
                            ? src.User.UserRoles.First().Role!.Title 
                            : string.Empty);
                    }
                ).ForMember(
                    dest => dest.LockoutEnd,
                    opt =>
                    {
                        // 转换为本地时间
                        opt.MapFrom(src => src.User != null && src.User.LockoutEnd.HasValue ? src.User.LockoutEnd.Value.ToLocalTime() : (DateTimeOffset?)null);
                    }
                ).ForMember(
                    dest => dest.LockoutEnabled,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.LockoutEnabled : false);
                    }
                ).ForMember(
                    dest => dest.AccessFailedCount,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.AccessFailedCount : 0);
                    }
                ).ForMember(
                    dest => dest.PhoneNumberConfirmed,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.PhoneNumberConfirmed : false);
                    }
                ).ForMember(
                    dest => dest.EmailConfirmed,
                    opt =>
                    {
                        opt.MapFrom(src => src.User != null ? src.User.EmailConfirmed : false);
                    }
                ).ForMember(
                    dest => dest.ModifiedTime,
                    opt =>
                    {
                        opt.MapFrom(src => src.ModifiedTime);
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
                .ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => src.CreatedTime));
            //管理日志,将DTO映射到源数据
            CreateMap<ManagerLogsDto, ManagerLogs>()
                .ForMember(dest => dest.CreatedTime, opt => opt.Ignore());

            //管理菜单,将源数据映射到DTO
            CreateMap<ManagerMenus, ManagerMenusDto>();
            
            CreateMap<ManagerMenus, ManagerMenusEditDto>();

            //管理菜单,将DTO映射到源数据
            CreateMap<ManagerMenusEditDto, ManagerMenus>();

            //管理菜单,将源数据映射到客户端DTO
            CreateMap<ManagerMenus, ManagerMenusClientDto>()
                .ForMember(dest => dest.Href, opt => opt.MapFrom(src => src.LinkUrl));
        }
    }
}
