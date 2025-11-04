using AutoMapper;

namespace Application.MainModule.Features.AutoFeatures.UpdateAuto;

public sealed class UpdateAutoMapper : Profile
{
    public UpdateAutoMapper()
    {
        CreateMap<UpdateAutoRequest, Domain.MainModule.Entities.Auto>()
            .ForMember(x => x.Id, opt => opt.Ignore())
            .ForMember(x => x.CreatedAt, opt => opt.Ignore())
            .ForMember(x => x.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));
    }
}

