using AutoMapper;
using Model.Entities;
using Model.Dtos;
using Model.Entities.Order;
using Model.Dtos.Order;

namespace Model.Profiles
{
    /// <summary>
    /// 订单实体映射
    /// </summary>
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            //支付收款，将源数据映射到DTO
            CreateMap<OrderPayments, OrderPaymentsDto>();
            CreateMap<OrderPayments, OrderPaymentsListDto>();
            //支付收款，将DTO映射到源数据
            CreateMap<OrderPaymentsAddDto, OrderPayments>();
            CreateMap<OrderPaymentsEditDto, OrderPayments>();
        }
    }
}
