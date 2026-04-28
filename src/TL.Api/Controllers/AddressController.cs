using TL.Application.Common.Interfaces;
using TL.Application.Common.Models;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace TL.Api.Controllers;

/// <summary>
/// Consulta de endereços via CEP (integração com ViaCEP usando Refit)
/// </summary>
[ApiVersion("1.0")]
public class AddressController(IAddressService addressService) : ApiControllerBase
{
    /// <summary>
    /// Busca endereço pelo CEP utilizando a API ViaCEP via Refit
    /// </summary>
    [HttpGet("{cep}")]
    [ProducesResponseType(typeof(ApiResponse<AddressResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByCep(string cep, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(cep) || cep.Replace("-", "").Length != 8)
            return BadRequestResult("CEP inválido. O CEP deve conter 8 dígitos.");

        var address = await addressService.GetAddressByCepAsync(cep, cancellationToken);

        if (address is null)
            return NotFoundResult($"Endereço não encontrado para o CEP '{cep}'.");

        return OkResult(address);
    }
}
