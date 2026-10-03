using AutoMapper;
using Domain.Dtos.Config;
using Domain.Dtos.System;
using Domain.Entities.System;
using Domain.Enums.System;

namespace Domain.Profiles
{
    /// <summary>
    /// 系统域映射 - 平台基础配置、支付方式字典等内核对象的投影规则
    /// </summary>
    public class SystemProfile : Profile
    {
        public SystemProfile()
        {
            // 平台基础配置：从系统配置投影出上传相关配置
            CreateMap<SysConfigDto, UploadConfigDto>();

            // 支付方式字典
            CreateMap<Payments, PaymentsDto>();
            CreateMap<Payments, PaymentsEditDto>();
            CreateMap<PaymentsEditDto, Payments>();

            // 站点支付接入配置（站点能力不对外发布，剪裁时整块移除）
            #region (Site)
            CreateMap<SitePayments, SitePaymentsDto>();
            CreateMap<SitePayments, SitePaymentsEditDto>();
            CreateMap<SitePayments, SitePaymentsClientDto>()
                .ForMember(
                    static dest => dest.PaymentType,
                    static opt => opt.MapFrom(static src => src.Payment == null ? PaymentType.Offline : src.Payment.Type))
                .ForMember(
                    static dest => dest.ImgUrl,
                    static opt => opt.MapFrom(static src => src.Payment == null ? null : src.Payment.ImgUrl))
                .ForMember(
                    static dest => dest.Remark,
                    static opt => opt.MapFrom(static src => src.Payment == null ? null : src.Payment.Remark))
                .ForMember(
                    static dest => dest.PayUrl,
                    static opt => opt.MapFrom(static src => src.Payment == null ? null : src.Payment.PayUrl));
            CreateMap<SitePaymentsEditDto, SitePayments>();
            #endregion
        }
    }
}
