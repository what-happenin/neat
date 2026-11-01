using AutoMapper;
using Domain.Entities.Identity;
using Domain.Dtos.Identity;

namespace Domain.Profiles
{
    /// <summary>
    /// 岗位表实体 - DTO 映射
    /// </summary>
    public class PositionProfile : Profile
    {
        public PositionProfile()
        {
            // 实体 → 展示 DTO / 编辑 DTO
            CreateMap<Position, PositionDto>();
            CreateMap<Position, PositionReqDto>();
            // 编辑 DTO → 实体
            CreateMap<PositionReqDto, Position>();
        }
    }
}