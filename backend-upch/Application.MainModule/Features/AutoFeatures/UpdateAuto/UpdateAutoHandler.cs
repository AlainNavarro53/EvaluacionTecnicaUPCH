using AutoMapper;
using Domain.MainModule.Repositories;
using Domain.MainModule.Validators.AutoValidators;
using Infrastructure.CrossCutting.Constants;
using Infrastructure.CrossCutting.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Application.MainModule.Features.AutoFeatures.UpdateAuto;

public sealed class UpdateAutoHandler(IServiceProvider serviceProvider) : IRequestHandler<UpdateAutoRequest, string>
{
    private readonly IMapper _mapper = serviceProvider.GetRequiredService<IMapper>();
    private readonly IAutoRepository _autoRepository = serviceProvider.GetRequiredService<IAutoRepository>();
    private readonly IUnitOfWork _unitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();

    public async Task<string> Handle(UpdateAutoRequest request, CancellationToken cancellationToken)
    {
        var auto = await _autoRepository.Find(x => x.Id == request.Id).FirstOrDefaultAsync(cancellationToken)
                   ??
                   throw new BadRequestException(MessageConst.RecordNotFound);
        
        _mapper.Map(request, auto);
        await _autoRepository.UpdateAsync(auto, 
            new UpdateAutoValidator(_autoRepository));
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return MessageConst.ProcessSuccessfullyCompleted;
    }
}

