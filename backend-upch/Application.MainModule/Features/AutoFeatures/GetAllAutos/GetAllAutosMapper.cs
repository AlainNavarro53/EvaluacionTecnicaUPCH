using AutoMapper;
using Domain.MainModule.Entities;

namespace Application.MainModule.Features.AutoFeatures.GetAllAutos;

public sealed class GetAllAutosMapper : Profile
{
    public GetAllAutosMapper()
    {
        CreateMap<Auto, GetAllAutosResponse>();
    }
}

