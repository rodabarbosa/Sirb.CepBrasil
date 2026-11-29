using System.Text.Json.Serialization;

namespace Sirb.CepBrasil.Models;

/// <summary>
/// Represents the AwesomeAPI response for a CEP lookup.
/// </summary>
/// <remarks>
/// Used internally to deserialize AwesomeAPI JSON and map it to the unified <see cref="CepContainer"/> format.
/// API endpoint: https://cep.awesomeapi.com.br/json/{cep}
/// </remarks>
internal sealed class AwesomeApiResponse
{
    /// <summary>
    /// Gets or sets the Brazilian postal code.
    /// </summary>
    /// <value>Postal code in the 00000-000 format returned by AwesomeAPI.</value>
    [JsonPropertyName("cep")]
    public string Cep { get; set; }

    /// <summary>
    /// Gets or sets the federative unit abbreviation.
    /// </summary>
    /// <value>State abbreviation returned by AwesomeAPI in the "state" property.</value>
    [JsonPropertyName("state")]
    public string Uf { get; set; }

    /// <summary>
    /// Gets or sets the city name.
    /// </summary>
    /// <value>City name returned by AwesomeAPI in the "city" property.</value>
    [JsonPropertyName("city")]
    public string Cidade { get; set; }

    /// <summary>
    /// Gets or sets the neighborhood name.
    /// </summary>
    /// <value>Neighborhood name returned by AwesomeAPI in the "district" property.</value>
    [JsonPropertyName("district")]
    public string Bairro { get; set; }

    /// <summary>
    /// Gets or sets the street name.
    /// </summary>
    /// <value>Street or avenue name returned by AwesomeAPI in the "address" property.</value>
    [JsonPropertyName("address")]
    public string Logradouro { get; set; }

    /// <summary>
    /// Gets or sets the name of the service that provided the data.
    /// </summary>
    /// <value>Identifier of the data provider used by AwesomeAPI.</value>
    /// <remarks>This field identifies the original source of the CEP data.</remarks>
    [JsonPropertyName("service")]
    public string Service { get; set; }
}
