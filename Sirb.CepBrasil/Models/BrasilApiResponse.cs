using System.Text.Json.Serialization;

namespace Sirb.CepBrasil.Models;

/// <summary>
/// Represents the BrasilAPI response for a CEP lookup.
/// </summary>
/// <remarks>
/// Used internally to deserialize BrasilAPI JSON and map it to the unified <see cref="CepContainer"/> format.
/// API endpoint: https://brasilapi.com.br/api/cep/v2/{cep}
/// </remarks>
internal sealed class BrasilApiResponse
{
    /// <summary>
    /// Gets or sets the Brazilian postal code.
    /// </summary>
    /// <value>Postal code in the 00000-000 format returned by BrasilAPI.</value>
    [JsonPropertyName("cep")]
    public string Cep { get; set; }

    /// <summary>
    /// Gets or sets the federative unit abbreviation.
    /// </summary>
    /// <value>State abbreviation (for example, SP or RJ).</value>
    [JsonPropertyName("state")]
    public string Uf { get; set; }

    /// <summary>
    /// Gets or sets the city name.
    /// </summary>
    /// <value>City name returned by BrasilAPI in the "city" property.</value>
    [JsonPropertyName("city")]
    public string Cidade { get; set; }

    /// <summary>
    /// Gets or sets the neighborhood name.
    /// </summary>
    /// <value>Neighborhood name returned by BrasilAPI in the "neighborhood" property.</value>
    [JsonPropertyName("neighborhood")]
    public string Bairro { get; set; }

    /// <summary>
    /// Gets or sets the street name.
    /// </summary>
    /// <value>Street or avenue name returned by BrasilAPI in the "street" property.</value>
    [JsonPropertyName("street")]
    public string Logradouro { get; set; }

    /// <summary>
    /// Gets or sets the name of the service that provided the data.
    /// </summary>
    /// <value>Identifier of the data provider used by BrasilAPI.</value>
    /// <remarks>BrasilAPI may use different providers as the data source.</remarks>
    [JsonPropertyName("service")]
    public string Service { get; set; }
}
