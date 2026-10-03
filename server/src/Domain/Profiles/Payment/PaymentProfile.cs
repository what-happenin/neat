using AutoMapper;
using Domain.Dtos.Payment;
using Domain.Enums.System;
using Domain.Payment;

namespace Domain.Profiles.Payment
{
    /// <summary>
    /// 支付域映射 - 支付方式字典与站点支付接入的投影规则
    /// </summary>
    public class PaymentProfile : Profile
    {
        public PaymentProfile()
        {
            // 支付方式字典
            CreateMap<Payments, PaymentsDto>();
            CreateMap<Payments, PaymentsEditDto>();
            CreateMap<PaymentsEditDto, Payments>();

            // 站点支付接入配置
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
        }
    }
}
