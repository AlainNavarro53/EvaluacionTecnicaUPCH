using AutoMapper;
using Domain.MainModule.Entities;

namespace Application.MainModule.Features.AutoFeatures.CreateAuto;

public sealed class CreateAutoMapper : Profile
{
    public CreateAutoMapper()
    {
        CreateMap<CreateAutoRequest, Auto>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));
    }
}

