using AutoMapper;
using Domain.MainModule.Repositories;
using Infrastructure.CrossCutting.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Application.MainModule.Features.AutoFeatures.GetAutoById;

public sealed class GetAutoByIdHandler(IServiceProvider serviceProvider) : IRequestHandler<GetAutoByIdRequest, GetAutoByIdResponse>
{
    private readonly IMapper _mapper = serviceProvider.GetRequiredService<IMapper>();
    private readonly IAutoRepository _autoRepository = serviceProvider.GetRequiredService<IAutoRepository>();

    public async Task<GetAutoByIdResponse> Handle(GetAutoByIdRequest request, CancellationToken cancellationToken)
    {
        var auto = await _autoRepository.Find(x => x.Id == request.Id).FirstOrDefaultAsync(cancellationToken)
                   ??
                   throw new NotFoundException($"Auto con ID {request.Id} no encontrado");

        return _mapper.Map<GetAutoByIdResponse>(auto);
    }
}

