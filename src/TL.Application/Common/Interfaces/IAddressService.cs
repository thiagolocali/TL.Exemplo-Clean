namespace TL.Application.Common.Interfaces;

/// <summary>
/// Contrato para consulta de endereços por CEP.
/// A interface reside em Application (regra de dependência: domínio/application nunca depende de infra).
/// </summary>
public interface IAddressService
{
    Task<AddressResult?> GetAddressByCepAsync(string cep, CancellationToken cancellationToken = default);
}

public record AddressResult(string Cep, string Street, string Neighborhood, string City, string State);
