using AutoMapper;
using Domain.Entities.System;
using Domain.Dtos.System;
using Domain.Enums.System;

namespace Domain.Profiles
{
    /// <summary>
    /// 支付方式实体映射
    /// </summary>
    public class PaymentProfile : Profile
    {
        public PaymentProfile()
        {
            //支付方式，将源数据映射到DTO
            CreateMap<Payments, PaymentsDto>();
            CreateMap<Payments, PaymentsEditDto>();
            //支付方式，将DTO映射到源数据
            CreateMap<PaymentsEditDto, Payments>();

            #region (Site)
            //站点支付方式，将源数据映射到DTO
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
                    static opt => opt.MapFrom(static src => src.Payment == null ? null : src.Payment.PayUrl)
                );
            //站点支付方式，将DTO映射到源数据
            CreateMap<SitePaymentsEditDto, SitePayments>();
            #endregion
        }
    }
}
