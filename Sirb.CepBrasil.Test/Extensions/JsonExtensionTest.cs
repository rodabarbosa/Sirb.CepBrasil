#nullable enable

namespace Sirb.CepBrasil.Test.Extensions;

/// <summary>
/// Testes unitários para os métodos de serialização JSON.
/// </summary>
public sealed class JsonExtensionTest
{
    /// <summary>
    /// Testa a serialização com as opções padrão do projeto (camelCase e nulos ignorados).
    /// </summary>
    [Fact(DisplayName = "Deve serializar objeto em camelCase ignorando propriedades nulas")]
    public void ToJson_QuandoObjetoValido_DeveSerializarEmCamelCaseSemNulos()
    {
        // Arrange
        var value = new { Nome = "Avenida Paulista", Complemento = (string?)null };

        // Act
        var result = value.ToJson();

        // Assert
        Assert.Equal("{\"nome\":\"Avenida Paulista\"}", result);
    }

    /// <summary>
    /// Testa a rejeição de valor nulo na serialização.
    /// </summary>
    [Fact(DisplayName = "Deve lançar ArgumentNullException quando objeto é nulo")]
    public void ToJson_QuandoObjetoNulo_DeveLancarArgumentNullException()
    {
        // Arrange
        object value = null!;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => value.ToJson());
    }

    /// <summary>
    /// Testa a conversão de erro de serialização em InvalidOperationException.
    /// </summary>
    [Fact(DisplayName = "Deve lançar InvalidOperationException quando a serialização falha")]
    public void ToJson_QuandoSerializacaoFalha_DeveLancarInvalidOperationException()
    {
        // Arrange
        var recursive = new RecursiveObject();
        recursive.Self = recursive;

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => recursive.ToJson());
        Assert.Contains("RecursiveObject", exception.Message);
    }

    /// <summary>
    /// Testa a desserialização com as opções padrão do projeto (case-insensitive).
    /// </summary>
    [Fact(DisplayName = "Deve desserializar JSON válido ignorando a caixa das propriedades")]
    public void FromJson_QuandoJsonValido_DeveDesserializarIgnorandoCaixa()
    {
        // Arrange
        var json = "{\"UF\":\"SP\",\"LOCALIDADE\":\"São Paulo\"}";

        // Act
        var result = json.FromJson<CepContainer>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal("SP", result.Uf);
        Assert.Equal("São Paulo", result.Cidade);
    }

    /// <summary>
    /// Testa o retorno nulo para o JSON literal "null".
    /// </summary>
    [Fact(DisplayName = "Deve retornar nulo quando JSON representa null")]
    public void FromJson_QuandoJsonNull_DeveRetornarNull()
    {
        // Act
        var result = "null".FromJson<CepContainer>();

        // Assert
        Assert.Null(result);
    }

    /// <summary>
    /// Testa a rejeição de string nula na desserialização.
    /// </summary>
    [Fact(DisplayName = "Deve lançar ArgumentNullException quando JSON é nulo")]
    public void FromJson_QuandoJsonNulo_DeveLancarArgumentNullException()
    {
        // Arrange
        string json = null!;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => json.FromJson<CepContainer>());
    }

    /// <summary>
    /// Testa a rejeição de strings vazias ou com apenas espaços.
    /// </summary>
    [Theory(DisplayName = "Deve lançar ArgumentException quando JSON está vazio")]
    [InlineData("")]
    [InlineData("   ")]
    public void FromJson_QuandoJsonVazio_DeveLancarArgumentException(string json)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => json.FromJson<CepContainer>());
    }

    /// <summary>
    /// Testa a conversão de erro de desserialização em InvalidOperationException.
    /// </summary>
    [Fact(DisplayName = "Deve lançar InvalidOperationException quando JSON é inválido")]
    public void FromJson_QuandoJsonInvalido_DeveLancarInvalidOperationException()
    {
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => "{ invalid json".FromJson<CepContainer>());
        Assert.Contains("CepContainer", exception.Message);
    }

    /// <summary>
    /// Objeto com referência circular usado para forçar uma falha de serialização.
    /// </summary>
    private sealed class RecursiveObject
    {
        /// <summary>
        /// Obtém ou define a referência circular.
        /// </summary>
        public RecursiveObject? Self { get; set; }
    }
}
