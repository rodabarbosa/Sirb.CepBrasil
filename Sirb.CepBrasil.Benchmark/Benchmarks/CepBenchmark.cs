using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Sirb.CepBrasil.Extensions;

namespace Sirb.CepBrasil.Benchmark.Benchmarks;

/// <summary>
/// Benchmarks for the hot-path CEP extension methods used by the library.
/// </summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class CepBenchmark
{
    private const string FormattedCep = "01310-100";
    private const string UnformattedCep = "01310100";

    /// <summary>
    /// Removes the mask from a formatted CEP.
    /// </summary>
    [Benchmark]
    public string RemoveMaskFormatted() => FormattedCep.RemoveMask();

    /// <summary>
    /// Removes the mask from an already unformatted CEP.
    /// </summary>
    [Benchmark]
    public string RemoveMaskUnformatted() => UnformattedCep.RemoveMask();

    /// <summary>
    /// Applies the standard mask to an unformatted CEP.
    /// </summary>
    [Benchmark]
    public string ApplyMask() => UnformattedCep.CepMask();

    /// <summary>
    /// Validates a formatted CEP.
    /// </summary>
    [Benchmark]
    public bool ValidateFormatted() => FormattedCep.IsValidCep();

    /// <summary>
    /// Validates an unformatted CEP.
    /// </summary>
    [Benchmark]
    public bool ValidateUnformatted() => UnformattedCep.IsValidCep();

    /// <summary>
    /// Formats an unformatted CEP using the Brazilian pattern.
    /// </summary>
    [Benchmark]
    public string Format() => UnformattedCep.Format();

    /// <summary>
    /// Normalizes a formatted CEP to digits only.
    /// </summary>
    [Benchmark]
    public string Normalize() => FormattedCep.Normalize();
}
