using Application.MainModule.Common.DTOs.Pagination;
using Application.MainModule.Features.AutoFeatures.CreateAuto;
using Application.MainModule.Features.AutoFeatures.DeleteAuto;
using Application.MainModule.Features.AutoFeatures.GetAllAutos;
using Application.MainModule.Features.AutoFeatures.GetAutoById;
using Application.MainModule.Features.AutoFeatures.UpdateAuto;
using Infrastructure.CrossCutting.Wrapper;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Distributed.Services.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AutoController : BaseController
{
    [HttpPost]
    [SwaggerOperation(Summary = "Crear auto",
        Description = "Permite registrar un nuevo auto en el sistema.")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAuto([FromBody] CreateAutoRequest request,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(request, cancellationToken);
        return Ok(new JsonSuccessResult<string>(response));
    }

    [HttpGet]
    [SwaggerOperation(Summary = "Obtener todos los autos",
        Description = "Obtiene la lista de autos con paginación y filtros opcionales. " +
                      "Si no se proporcionan parámetros de paginación, se retornan todos los autos.")]
    [ProducesResponseType(typeof(PaginationResultDto<GetAllAutosResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllAutos(
        [FromQuery] GetAllAutosRequest request,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(request, cancellationToken);
        return Ok(new JsonSuccessResult<PaginationResultDto<GetAllAutosResponse>>(response));
    }

    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Obtener auto por ID",
        Description = "Obtiene los detalles de un auto específico por su identificador.")]
    [ProducesResponseType(typeof(GetAutoByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAutoById([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(new GetAutoByIdRequest(id), cancellationToken);
        return Ok(new JsonSuccessResult<GetAutoByIdResponse>(response));
    }

    [HttpPut]
    [SwaggerOperation(Summary = "Actualizar auto",
        Description = "Permite actualizar la información de un auto existente.")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAuto([FromBody] UpdateAutoRequest request,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(request, cancellationToken);
        return Ok(new JsonSuccessResult<string>(response));
    }

    [HttpDelete("{id}")]
    [SwaggerOperation(Summary = "Eliminar auto",
        Description = "Permite eliminar un auto del sistema por su identificador.")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(JsonExceptionResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAuto([FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(new DeleteAutoRequest(id), cancellationToken);
        return Ok(new JsonSuccessResult<string>(response));
    }
}

