using Sirb.CepBrasil.Models;
using System.Threading;
using System.Threading.Tasks;

namespace Sirb.CepBrasil.Interfaces;

/// <summary>
/// Defines the public contract for Brazilian postal code (CEP) lookup services.
/// </summary>
public interface ICepService
{
    /// <summary>
    /// Looks up address information for the given postal code (CEP).
    /// </summary>
    /// <param name="cep">Postal code to query, formatted (00000-000) or unformatted (00000000).</param>
    /// <param name="cancellationToken">
    /// Token used to cancel the operation. A 30-second timeout is applied when <see cref="CancellationToken.None"/> is supplied.
    /// </param>
    /// <returns>A <see cref="CepResult"/> containing the address and the outcome of the lookup.</returns>
    Task<CepResult> FindAsync(string cep, CancellationToken cancellationToken);
}
