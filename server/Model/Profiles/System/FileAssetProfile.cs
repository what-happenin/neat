using AutoMapper;
using Model.Dtos.System;
using Model.Entities.System;

namespace Model.Profiles.System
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
