using TL.Application.Common.Interfaces;

namespace TL.Infrastructure.ExternalServices;

/// <summary>
/// Implementação de IAddressService usando a API ViaCEP via Refit.
/// A interface (contrato) está em TL.Application — esta camada apenas implementa.
/// </summary>
public class AddressService(IViaCepClient viaCepClient) : IAddressService
{
    public async Task<AddressResult?> GetAddressByCepAsync(string cep, CancellationToken cancellationToken = default)
    {
        var cleanCep = cep.Replace("-", "").Trim();

        var response = await viaCepClient.GetAddressByCepAsync(cleanCep, cancellationToken);

        if (response.Erro == true || string.IsNullOrEmpty(response.Logradouro))
            return null;

        return new AddressResult(
            response.Cep ?? cleanCep,
            response.Logradouro ?? string.Empty,
            response.Bairro ?? string.Empty,
            response.Localidade ?? string.Empty,
            response.Uf ?? string.Empty
        );
    }
}
