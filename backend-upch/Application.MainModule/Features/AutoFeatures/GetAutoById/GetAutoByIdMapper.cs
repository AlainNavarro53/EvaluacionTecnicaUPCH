using AutoMapper;
using Domain.MainModule.Entities;

namespace Application.MainModule.Features.AutoFeatures.GetAutoById;

public sealed class GetAutoByIdMapper : Profile
{
    public GetAutoByIdMapper()
    {
        CreateMap<Auto, GetAutoByIdResponse>();
    }
}

