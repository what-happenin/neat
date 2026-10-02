using AutoMapper;
using Domain.Entities.Member;
using Domain.Dtos.Member;
using Domain.Dtos.Login;

namespace Domain.Profiles.Member
{
    /// <summary>
    /// 会员实体映射
    /// </summary>
    public class MemberProfile : Profile
    {
        public MemberProfile()
        {
            //会员信息，将源数据映射到DTO
            CreateMap<Members, MembersDto>()
                .ForMember(
                    static dest => dest.GroupTitle,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.Group != null ? src.Group.Title : null);
                    }
                ).ForMember(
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
                );
            CreateMap<Members, MembersClientDto>()
                .ForMember(
                    static dest => dest.UserName,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.UserName : null);
                    }
                );
            CreateMap<Members, MembersEditDto>();
            //会员信息，将源数据映射到DTO
            CreateMap<MembersEditDto, Members>();
            CreateMap<MembersModifyDto, Members>();
            CreateMap<RegisterDto, MembersEditDto>();

            //会员组，将源数据映射到DTO
            CreateMap<MemberGroups, MemberGroupsDto>();
            CreateMap<MemberGroups, MemberGroupsEditDto>();
            //会员组，将DTO映射到源数据
            CreateMap<MemberGroupsEditDto, MemberGroups>();

            //会员充值，将源数据映射到DTO
            CreateMap<MemberRecharges, MemberRechargesDto>()
                .ForMember(
                    static dest => dest.TradeNo,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.OrderPayments != null ? src.OrderPayments.First().TradeNo : null);
                    }
                ).ForMember(
                    static dest => dest.PaymentId,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.OrderPayments != null ? src.OrderPayments.First().PaymentId : null);
                    }
                ).ForMember(
                    static dest => dest.PaymentTitle,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.OrderPayments != null ? src.OrderPayments.First().PaymentTitle : null);
                    }
                );
            CreateMap<MemberRecharges, MemberRechargesEditDto>();
            //会员充值，将DTO映射到源数据
            CreateMap<MemberRechargesEditDto, MemberRecharges>();



            //余额记录，将源数据映射到DTO
            CreateMap<MemberBalanceRecords, MemberBalanceRecordsDto>();
            CreateMap<MemberBalanceRecords, MemberBalanceRecordsEditDto>();
            //余额记录，将DTO映射到源数据
            CreateMap<MemberBalanceRecordsEditDto, MemberBalanceRecords>();

            //积分记录，将源数据映射到DTO
            CreateMap<MemberPointRecords, MemberPointRecordsDto>();
            CreateMap<MemberPointRecords, MemberPointRecordsEditDto>();
            //积分记录，将DTO映射到源数据
            CreateMap<MemberPointRecordsEditDto, MemberPointRecords>();

            //附件下载记录，将源数据映射到DTO
            CreateMap<MemberAttachRecords, MemberAttachRecordsDto>()
                .ForMember(
                    static dest => dest.UserName,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.UserName : null);
                    }
                );
            CreateMap<MemberAttachRecords, MemberAttachRecordsEditDto>();
            //附件下载记录，将DTO映射到源数据
            CreateMap<MemberAttachRecordsEditDto, MemberAttachRecords>();

            //站内消息，将源数据映射到DTO
            CreateMap<MemberMessages, MemberMessagesDto>()
                .ForMember(
                    static dest => dest.UserName,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null ? src.User.UserName : null);
                    }
                );
            CreateMap<MemberMessages, MemberMessagesEditDto>();
            //站内消息，将DTO映射到源数据
            CreateMap<MemberMessagesEditDto, MemberMessages>();
        }
    }
}
