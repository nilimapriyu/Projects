using AutoMapper;
using FinDavos.Reporting.Application.DTOs;
using FinDavos.Reporting.Domain.Models;

namespace FinDavos.Reporting.Application.Mappings;

public class ReportingMappingProfile : Profile
{
    public ReportingMappingProfile()
    {
        CreateMap<Folder, FolderDto>()
            .ForCtorParam(nameof(FolderDto.ReportCount), opt => opt.MapFrom(src => src.Reports.Count));

        CreateMap<Report, ReportDto>();
        CreateMap<ReportConfiguration, ReportConfigurationDto>();

        CreateMap<ReportExecutionHistory, RecentExecutionDto>()
            .ForCtorParam(nameof(RecentExecutionDto.ReportTitle), opt => opt.MapFrom(src => src.Report != null ? src.Report.Title : string.Empty))
            .ForCtorParam(nameof(RecentExecutionDto.Status), opt => opt.MapFrom(src => src.Status.ToString()));
    }
}
