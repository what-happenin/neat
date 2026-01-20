using AutoMapper;
using Domain.Dtos.System;
using Domain.Entities.System;

namespace Domain.Profiles.System
{
    public class FileAssetProfile : Profile
    {
        public FileAssetProfile()
        {
            CreateMap<FileAsset, FileAssetDto>();
            CreateMap<CreateFileAssetDto, FileAsset>();
        }
    }
}
