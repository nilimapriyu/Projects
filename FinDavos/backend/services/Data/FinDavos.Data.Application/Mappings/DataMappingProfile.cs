using AutoMapper;
using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Domain.Models;

namespace FinDavos.Data.Application.Mappings;

public class DataMappingProfile : Profile
{
    public DataMappingProfile()
    {
        CreateMap<DatasetColumn, DatasetColumnDto>();
        CreateMap<Dataset, DatasetDto>();
    }
}
