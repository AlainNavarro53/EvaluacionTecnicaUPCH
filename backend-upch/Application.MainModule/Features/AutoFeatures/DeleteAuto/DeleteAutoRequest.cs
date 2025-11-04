using MediatR;

namespace Application.MainModule.Features.AutoFeatures.DeleteAuto;

public sealed record DeleteAutoRequest(int Id) : IRequest<string>;

