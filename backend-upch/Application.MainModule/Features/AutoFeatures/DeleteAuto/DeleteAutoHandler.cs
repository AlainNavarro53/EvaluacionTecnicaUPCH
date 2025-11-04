using Domain.MainModule.Repositories;
using Infrastructure.CrossCutting.Constants;
using Infrastructure.CrossCutting.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Application.MainModule.Features.AutoFeatures.DeleteAuto;

public sealed class DeleteAutoHandler(IServiceProvider serviceProvider) : IRequestHandler<DeleteAutoRequest, string>
{
    private readonly IAutoRepository _autoRepository = serviceProvider.GetRequiredService<IAutoRepository>();
    private readonly IUnitOfWork _unitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();

    public async Task<string> Handle(DeleteAutoRequest request, CancellationToken cancellationToken)
    {
        var auto = await _autoRepository.Find(x => x.Id == request.Id).FirstOrDefaultAsync(cancellationToken)
                   ??
                   throw new BadRequestException(MessageConst.RecordNotFound);

        await _autoRepository.RemoveAsync(auto);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MessageConst.ProcessSuccessfullyCompleted;
    }
}

