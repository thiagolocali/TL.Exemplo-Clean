using Refit;

namespace TL.Infrastructure.ExternalServices;

// ─── ViaCEP Integration via Refit ──────────────────────────────────────────────

public interface IViaCepClient
{
    [Get("/ws/{cep}/json/")]
    Task<ViaCepResponse> GetAddressByCepAsync(string cep, CancellationToken cancellationToken = default);
}

public record ViaCepResponse(
    string? Cep,
    string? Logradouro,
    string? Complemento,
    string? Bairro,
    string? Localidade,
    string? Uf,
    string? Ibge,
    string? Gia,
    string? Ddd,
    string? Siafi,
    bool? Erro
);

// ─── Exchange Rate Integration via Refit ───────────────────────────────────────

public interface IExchangeRateClient
{
    [Get("/v6/{apiKey}/latest/{baseCurrency}")]
    Task<ExchangeRateResponse> GetLatestRatesAsync(string apiKey, string baseCurrency, CancellationToken cancellationToken = default);
}

public record ExchangeRateResponse(
    string Result,
    string BaseCode,
    Dictionary<string, decimal>? ConversionRates
);
