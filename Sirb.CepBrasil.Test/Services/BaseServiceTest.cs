using System.Net;
using System.Threading;

namespace Sirb.CepBrasil.Test.Services;

/// <summary>
/// Testes unitários para os caminhos de erro compartilhados pelos provedores.
/// </summary>
public sealed class BaseServiceTest
{
    /// <summary>
    /// Testa o erro quando o provedor responde com o JSON literal "null".
    /// </summary>
    [Fact(DisplayName = "Deve lançar ServiceException quando o provedor retorna JSON null")]
    public async Task FindAsync_QuandoProvedorRetornaJsonNull_DeveLancarServiceException()
    {
        // Arrange
        using var httpClient = new HttpClient(new StubHandler("null"));
        var service = new BrasilApiService(httpClient);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ServiceException>(
            () => service.FindAsync("01310100", CancellationToken.None));
        Assert.Equal("Failed to deserialize response: null", exception.Message);
    }

    /// <summary>
    /// Testa a mensagem usada quando a resposta está vazia.
    /// </summary>
    [Theory(DisplayName = "Deve usar mensagem específica quando a resposta está vazia")]
    [InlineData("")]
    [InlineData("   ")]
    public void GetDeserializationErrorMessage_QuandoRespostaVazia_DeveUsarMensagemPadrao(string response)
    {
        // Act
        var message = BaseService.GetDeserializationErrorMessage(response);

        // Assert
        Assert.Equal("The service returned an empty or null response.", message);
    }

    /// <summary>
    /// Testa a mensagem usada quando a resposta contém conteúdo inválido.
    /// </summary>
    [Fact(DisplayName = "Deve incluir o conteúdo da resposta na mensagem de erro")]
    public void GetDeserializationErrorMessage_QuandoRespostaTemConteudo_DeveIncluirConteudo()
    {
        // Act
        var message = BaseService.GetDeserializationErrorMessage("conteudo invalido");

        // Assert
        Assert.Equal("Failed to deserialize response: conteudo invalido", message);
    }

    /// <summary>
    /// Handler que devolve uma resposta HTTP fixa, sem acessar a rede.
    /// </summary>
    private sealed class StubHandler(string content) : HttpMessageHandler
    {
        /// <inheritdoc />
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(content)
            });
        }
    }
}
