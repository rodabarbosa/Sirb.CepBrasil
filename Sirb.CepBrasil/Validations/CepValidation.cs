using Sirb.CepBrasil.Exceptions;
using Sirb.CepBrasil.Extensions;
using Sirb.CepBrasil.Messages;
using System;

namespace Sirb.CepBrasil.Validations;

/// <summary>
/// Provides validation methods for Brazilian postal codes (CEP).
/// Responsible for validating CEP format and length according to the Brazilian standard.
/// </summary>
internal static class CepValidation
{
    /// <summary>
    /// Expected length for an unformatted Brazilian CEP (8 digits).
    /// </summary>
    private const int ExpectedCepLength = 8;

    /// <summary>
    /// Standard position of the mask hyphen (after five digits).
    /// </summary>
    private const int HyphenPosition = 5;

    /// <summary>
    /// Validates a Brazilian postal code (CEP) according to the national standard.
    /// </summary>
    /// <remarks>
    /// The CEP is validated after removing any formatting mask (hyphen or spaces).
    /// A valid CEP must contain exactly 8 numeric digits.
    /// </remarks>
    /// <param name="cep">CEP to validate. May be formatted (00000-000) or unformatted (00000000).</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="cep"/> is null or whitespace after trimming.
    /// </exception>
    /// <exception cref="ServiceException">
    /// Thrown when the CEP does not contain exactly 8 digits after removing formatting.
    /// </exception>
    /// <example>
    /// <code>
    /// CepValidation.Validate("01310-100"); // formatted
    /// CepValidation.Validate("01310100");  // unformatted
    /// CepValidation.Validate("123");       // throws ServiceException
    /// </code>
    /// </example>
    public static void Validate(string cep)
    {
        if (string.IsNullOrWhiteSpace(cep))
            throw new ArgumentNullException(
                nameof(cep),
                "CEP cannot be null, empty, or contain only whitespace.");

        var trimmed = cep.Trim();
        var hyphenCount = 0;
        var previousWasHyphen = false;

        for (var index = 0; index < trimmed.Length; index++)
        {
            var character = trimmed[index];

            if (char.IsDigit(character))
            {
                previousWasHyphen = false;
                continue;
            }

            if (character != '-')
                throw new ServiceException(CepMessages.ZipCodeInvalidMessage);

            if (index == 0 || index == trimmed.Length - 1 || previousWasHyphen)
                throw new ServiceException(CepMessages.ZipCodeInvalidMessage);

            previousWasHyphen = true;
            hyphenCount++;
        }

        if (hyphenCount == 1 && (trimmed.Length <= HyphenPosition || trimmed[HyphenPosition] != '-'))
            throw new ServiceException(CepMessages.ZipCodeInvalidMessage);

        var normalizedCep = cep.RemoveMask();

        ServiceException.ThrowIf(
            normalizedCep.Length != ExpectedCepLength,
            CepMessages.ZipCodeInvalidMessage);
    }
}
