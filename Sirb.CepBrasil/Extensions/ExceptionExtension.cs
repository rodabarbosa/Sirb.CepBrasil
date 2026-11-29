using System;
using System.Collections.Generic;
using System.Text;

namespace Sirb.CepBrasil.Extensions;

/// <summary>
/// Extensions to assist with exception handling and formatting.
/// </summary>
public static class ExceptionExtension
{
    /// <summary>
    /// Returns all error messages from the exception and its inner exceptions concatenated.
    /// </summary>
    /// <param name="exception">The exception to process.</param>
    /// <returns>String with all error messages separated by " → ", or empty string if there are no messages.</returns>
    /// <exception cref="ArgumentNullException">When <paramref name="exception"/> is null.</exception>
    /// <example>
    /// <code>
    /// try
    /// {
    ///     // some code that may throw
    /// }
    /// catch (Exception ex)
    /// {
    ///     var messages = ex.AllMessages();
    ///     // Result: "Main error → Inner error → Deepest error"
    /// }
    /// </code>
    /// </example>
    public static string AllMessages(this Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        var messages = new StringBuilder();

        foreach (var current in GetExceptionChain(exception))
        {
            var message = current.Message;
            if (string.IsNullOrWhiteSpace(message))
                continue;

            if (messages.Length > 0)
                messages.Append(" → ");

            messages.Append(message);
        }

        return messages.ToString();
    }

    /// <summary>
    /// Returns the full exception hierarchy (the root exception plus all inner exceptions).
    /// </summary>
    /// <param name="exception">The exception to process.</param>
    /// <returns>An enumeration of all exceptions in the chain.</returns>
    /// <example>
    /// <code>
    /// var chain = ex.GetExceptionChain();
    /// foreach (var exc in chain)
    /// {
    ///     Console.WriteLine($"Tipo: {exc.GetType().Name}, Mensagem: {exc.Message}");
    /// }
    /// </code>
    /// </example>
    private static IEnumerable<Exception> GetExceptionChain(Exception exception)
    {
        var current = exception;
        while (current != null)
        {
            yield return current;

            current = current.InnerException;
        }
    }

    /// <summary>
    /// Returns all error messages with the option to include additional information such as type and stack trace.
    /// </summary>
    /// <param name="exception">The exception to process.</param>
    /// <param name="includeStackTrace">If true, includes the stack trace for each exception.</param>
    /// <returns>Formatted string with detailed exception information.</returns>
    /// <example>
    /// <code>
    /// var detailedInfo = ex.GetDetailedMessage(includeStackTrace: true);
    /// Console.WriteLine(detailedInfo);
    /// </code>
    /// </example>
    public static string GetDetailedMessage(this Exception exception, bool includeStackTrace = false)
    {
        ArgumentNullException.ThrowIfNull(exception);

        var result = new StringBuilder();
        var index = 0;

        foreach (var current in GetExceptionChain(exception))
        {
            if (index > 0)
                result.AppendLine();

            result.Append('[').Append(current.GetType().Name).Append("] ").Append(current.Message);

            if (includeStackTrace && !string.IsNullOrEmpty(current.StackTrace))
                result.AppendLine().Append("StackTrace: ").Append(current.StackTrace);

            index++;
        }

        return result.ToString();
    }
}
