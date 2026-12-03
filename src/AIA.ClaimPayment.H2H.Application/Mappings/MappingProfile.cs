using AIA.ClaimPayment.H2H.Domain.DTOs;
using AIA.ClaimPayment.H2H.Domain.Entities;
using AutoMapper;

namespace AIA.ClaimPayment.H2H.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ClaimFile, ClaimFileDto>().ReverseMap();
        CreateMap<MatchedReportTransfer, MatchedReportDto>().ReverseMap();
        CreateMap<FailedReportAlert, FailedAlertDto>().ReverseMap();
    }
}