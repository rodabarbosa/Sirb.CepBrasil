using Sirb.CepBrasil.Models;
using System.Threading;
using System.Threading.Tasks;

namespace Sirb.CepBrasil.Interfaces;

/// <summary>
/// Defines the internal contract implemented by individual CEP providers.
/// </summary>
internal interface ICepServiceControl
{
    /// <summary>
    /// Looks up address information for the given postal code (CEP) using this provider.
    /// </summary>
    /// <param name="cep">Postal code to query, formatted (00000-000) or unformatted (00000000).</param>
    /// <param name="cancellationToken">
    /// Token used to cancel the operation. A 30-second timeout is applied when <see cref="CancellationToken.None"/> is supplied.
    /// </param>
    /// <returns>A <see cref="CepContainer"/> when found, or <see langword="null"/> when the provider has no match.</returns>
    Task<CepContainer> FindAsync(string cep, CancellationToken cancellationToken);
}
