using System.Threading;

namespace Sirb.CepBrasil.Helpers;

/// <summary>
/// Centralizes the default timeout applied to CEP lookup requests.
/// </summary>
internal static class CepTimeout
{
    /// <summary>
    /// Default timeout, in milliseconds, used when the caller supplies no deadline.
    /// </summary>
    internal const int DefaultMilliseconds = 30_000;

    /// <summary>
    /// Creates a cancellation token source with the default timeout when the caller supplies <see cref="CancellationToken.None"/>.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token supplied by the caller.</param>
    /// <returns>
    /// A <see cref="CancellationTokenSource"/> with the default timeout, or <see langword="null"/> when the caller's token must be used.
    /// </returns>
    public static CancellationTokenSource CreateSource(CancellationToken cancellationToken)
    {
        return cancellationToken == CancellationToken.None
            ? new CancellationTokenSource(DefaultMilliseconds)
            : null;
    }
}
