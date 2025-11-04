using AutoMapper;
using Domain.MainModule.Entities;
using Domain.MainModule.Repositories;
using Domain.MainModule.Validators.AutoValidators;
using Infrastructure.CrossCutting.Constants;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Application.MainModule.Features.AutoFeatures.CreateAuto;

public sealed class CreateAutoHandler(IServiceProvider serviceProvider) : IRequestHandler<CreateAutoRequest, string>
{
    private readonly IMapper _mapper = serviceProvider.GetRequiredService<IMapper>();
    private readonly IAutoRepository _autoRepository = serviceProvider.GetRequiredService<IAutoRepository>();
    private readonly IUnitOfWork _unitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();

    public async Task<string> Handle(CreateAutoRequest request, CancellationToken cancellationToken)
    {
        var auto = _mapper.Map<Auto>(request);
        await _autoRepository.AddAsync(auto, cancellationToken, 
            new CreateAutoValidator(_autoRepository));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MessageConst.ProcessSuccessfullyCompleted;
    }
}

