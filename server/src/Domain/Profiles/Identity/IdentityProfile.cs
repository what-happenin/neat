using AutoMapper;
using Domain.Entities.Identity;
using Domain.Dtos.Identity;
using Domain.Dtos.System;
using Domain.Entities.System;

namespace Domain.Profiles
{
    /// <summary>
    /// 管理员实体映射
    /// </summary>
    public class IdentityProfile : Profile
    {
        public IdentityProfile()
        {
            //用户,将源数据映射到DTO (表合并后直接映射 ApplicationUser 单表)
            CreateMap<ApplicationUser, IdentityUsersDto>()
                .ForMember(static dest => dest.UserId, static opt => opt.MapFrom(static src => src.Id))
                // 实体为 IdentityUser 基类标准属性 PhoneNumber，DTO 为 Phone，需显式映射（否则号码永不为 null 读取）
                .ForMember(static dest => dest.Phone, static opt => opt.MapFrom(static src => src.PhoneNumber))
                .ForMember(static dest => dest.RoleId, static opt => opt.MapFrom(static src => src.UserRoles != null && src.UserRoles.Any() ? src.UserRoles.First().RoleId : 0))
                .ForMember(static dest => dest.RoleTitle, static opt => opt.MapFrom(static src => (src.UserRoles != null && src.UserRoles.Any() && src.UserRoles.First().Role != null) ? src.UserRoles.First().Role.Title : string.Empty))
                .ForMember(static dest => dest.OrgName, static opt => opt.MapFrom(static src => src.Org != null ? src.Org.Name : null))
                .ForMember(static dest => dest.PositionTitle, static opt => opt.MapFrom(static src => src.Position != null ? src.Position.Name : null));
            CreateMap<ApplicationUser, IdentityUsersEditDto>();
            //用户,将DTO映射到源数据
            CreateMap<IdentityUsersDto, ApplicationUser>();
            CreateMap<IdentityUsersEditDto, ApplicationUser>()
                .ForMember(static dest => dest.Id, static opt => opt.Ignore())
                .ForMember(static dest => dest.ConcurrencyStamp, static opt => opt.Ignore())
                .ForMember(static dest => dest.SecurityStamp, static opt => opt.Ignore())
                .ForMember(static dest => dest.PasswordHash, static opt => opt.Ignore())
                .ForMember(static dest => dest.NormalizedUserName, static opt => opt.Ignore())
                .ForMember(static dest => dest.NormalizedEmail, static opt => opt.Ignore())
                .ForMember(static dest => dest.EmailConfirmed, static opt => opt.Ignore())
                .ForMember(static dest => dest.PhoneNumberConfirmed, static opt => opt.Ignore())
                .ForMember(static dest => dest.TwoFactorEnabled, static opt => opt.Ignore())
                .ForMember(static dest => dest.LockoutEnabled, static opt => opt.Ignore())
                .ForMember(static dest => dest.LockoutEnd, static opt => opt.Ignore())
                .ForMember(static dest => dest.AccessFailedCount, static opt => opt.Ignore());

            //管理角色,将源数据映射到DTO
            CreateMap<ApplicationRole, RolesDto>();
            CreateMap<ApplicationRole, RolesEditDto>();
            //管理角色,将DTO映射到源数据
            CreateMap<RolesDto, ApplicationRole>();
            CreateMap<RolesEditDto, ApplicationRole>();

            //管理日志,将源数据映射到DTO
            CreateMap<AuditLogs, AuditLogsDto>()
                .ForMember(static dest => dest.CreatedTime, static opt => opt.MapFrom(static src => src.CreatedTime));
            //管理日志,将DTO映射到源数据
            CreateMap<AuditLogsDto, AuditLogs>()
                .ForMember(static dest => dest.CreatedTime, static opt => opt.Ignore());

            //管理菜单,将源数据映射到DTO
            CreateMap<Menus, MenusDto>();

            CreateMap<Menus, MenusEditDto>();

            //管理菜单,将DTO映射到源数据
            CreateMap<MenusEditDto, Menus>();

            //管理菜单,将源数据映射到客户端DTO
            CreateMap<Menus, MenusClientDto>()
                .ForMember(static dest => dest.Href, static opt => opt.MapFrom(static src => src.LinkUrl));
        }
    }
}
