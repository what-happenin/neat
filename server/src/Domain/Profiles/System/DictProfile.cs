using AutoMapper;
using Domain.Dtos.System;
using Domain.Entities.System;

namespace Domain.Profiles.System
{
    /// <summary>
    /// 字典模块 AutoMapper 映射配置（DictType/DictData 实体 ↔ DTO）
    /// </summary>
    public class DictProfile : Profile
    {
        public DictProfile()
        {
            // 字典类型
            CreateMap<DictType, DictTypeDto>();
            CreateMap<DictTypeReqDto, DictType>();
            // 字典数据
            CreateMap<DictData, DictDataDto>();
            CreateMap<DictDataReqDto, DictData>();
            // 公共选项（实体 → 选项 DTO，字段一一对应，无需手写）
        }
    }
}