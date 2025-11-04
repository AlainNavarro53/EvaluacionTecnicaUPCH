using MediatR;

namespace Application.MainModule.Features.AutoFeatures.GetAutoById;

public sealed record GetAutoByIdRequest(int Id) : IRequest<GetAutoByIdResponse>;

