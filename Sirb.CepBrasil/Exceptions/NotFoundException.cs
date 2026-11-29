using System;

namespace Sirb.CepBrasil.Exceptions;

/// <summary>
/// Not found exception
/// </summary>
[Serializable]
public sealed class NotFoundException(string message, Exception exception)
    : Exception(DefineMessage(message, DefaultMessage), exception)
{
    private const string DefaultMessage = "Not found";

    /// <inheritdoc />
    public NotFoundException() : this(DefaultMessage)
    {
    }

    /// <inheritdoc/>
    public NotFoundException(string message) : this(message, null)
    {
    }

    /// <inheritdoc />
    public NotFoundException(Exception innerException) : this(DefaultMessage, innerException)
    {
    }

    /// <summary>
    /// Selects the supplied message or the fallback when the message is empty.
    /// </summary>
    /// <param name="message">Message supplied by the caller.</param>
    /// <param name="fallbackMessage">Message used when <paramref name="message"/> is empty.</param>
    /// <returns>The effective exception message.</returns>
    private static string DefineMessage(string message, string fallbackMessage)
    {
        return string.IsNullOrEmpty(message?.Trim()) ? fallbackMessage : message;
    }

    /// <summary>
    /// Throws a NotFoundException if condition is met
    /// </summary>
    /// <param name="condition">Condition that triggers the exception.</param>
    /// <param name="message">Exception message.</param>
    /// <param name="innerException">Optional inner exception.</param>
    /// <exception cref="NotFoundException">Thrown when <paramref name="condition"/> is <see langword="true"/>.</exception>
    public static void ThrowIf(bool condition, string message, Exception innerException = null)
    {
        if (condition)
            throw new NotFoundException(message, innerException);
    }
}
