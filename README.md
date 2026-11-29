# Sirb.CepBrasil

[![NuGet](https://img.shields.io/nuget/v/Sirb.CepBrasil.svg)](https://www.nuget.org/packages/Sirb.CepBrasil/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=rodabarbosa_Sirb.CepBrasil&metric=alert_status)](https://sonarcloud.io/project/overview?id=rodabarbosa_Sirb.CepBrasil)

Biblioteca .NET para consulta de endereços brasileiros através do CEP (Código de Endereçamento Postal), com fallback entre BrasilAPI, ViaCEP, AwesomeAPI e OpenCEP.

.NET library for Brazilian address lookup by postal code (CEP), with automatic fallback across BrasilAPI, ViaCEP, AwesomeAPI and OpenCEP.

## 📋 Sobre / About

O **Sirb.CepBrasil** é uma biblioteca simples e eficiente para buscar informações de logradouro através do CEP (Código de Endereçamento Postal) utiliza uma estratégia inteligente de fallback entre múltiplos serviços públicos para garantir máxima disponibilidade.

**Sirb.CepBrasil** is a simple and efficient library for looking up Brazilian addresses by postal code (CEP). It uses a smart fallback strategy across multiple public services to ensure maximum availability.

### ⚠️ Aviso Importante

Esta biblioteca utiliza serviços externos de APIs públicas brasileiras. A disponibilidade e precisão dos dados dependem destes provedores, não sendo responsabilidade deste projeto.

## ✨ Características

- ✅ Busca inteligente com fallback entre múltiplos serviços (BrasilAPI → ViaCEP → AwesomeAPI → OpenCEP)
- ✅ Suporte a `async/await` com `CancellationToken`
- ✅ Validação automática de formato do CEP
- ✅ Gerenciamento flexível de `HttpClient`
- ✅ Tratamento robusto de erros com exceções personalizadas
- ✅ 100% de cobertura de testes unitários
- ✅ Documentação XML completa
- ✅ Multi-target: .NET 8, 9, 10 e 11 / .NET 8, 9, 10 and 11

## 📦 Instalação

```bash
dotnet add package Sirb.CepBrasil
```

Ou via Package Manager:

```powershell
Install-Package Sirb.CepBrasil
```

## 🚀 Como Usar

### Uso Básico

```csharp
using Sirb.CepBrasil.Interfaces;
using Sirb.CepBrasil.Services;

// Instanciar o serviço
ICepService cepService = new CepService();

// Buscar CEP
var result = await cepService.FindAsync("01310100", CancellationToken.None);

if (result.Success)
{
    Console.WriteLine($"CEP: {result.CepContainer.Cep}");
    Console.WriteLine($"Logradouro: {result.CepContainer.Logradouro}");
    Console.WriteLine($"Bairro: {result.CepContainer.Bairro}");
    Console.WriteLine($"Cidade: {result.CepContainer.Cidade}");
    Console.WriteLine($"UF: {result.CepContainer.Uf}");
    Console.WriteLine($"Complemento: {result.CepContainer.Complemento}");
}
else
{
    Console.WriteLine($"Erro: {result.Message}");
}
```

### Uso com HttpClient Customizado

```csharp
using var httpClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(10)
};

ICepService cepService = new CepService(httpClient);
var result = await cepService.FindAsync("01310100", CancellationToken.None);
```

### Uso com Injeção de Dependência

```csharp
// Program.cs ou Startup.cs
services.AddHttpClient<ICepService, CepService>();
```

```csharp
// Controller ou Service
public class MeuService
{
    private readonly ICepService _cepService;

    public MeuService(ICepService cepService)
    {
        _cepService = cepService;
    }

    public async Task<string> ObterEndereco(string cep)
    {
        var result = await _cepService.FindAsync(cep, CancellationToken.None);
        return result.Success 
            ? $"{result.CepContainer.Logradouro}, {result.CepContainer.Cidade}"
            : result.Message;
    }
}
```

## 📊 Estrutura de Dados

### CepResult

| Propriedade    | Tipo              | Descrição                          |
|----------------|-------------------|------------------------------------|
| `Success`      | `bool`            | Indica se a busca foi bem-sucedida |
| `CepContainer` | `CepContainer`    | Objeto com os dados do endereço    |
| `Message`      | `string`          | Mensagem de erro (se houver)       |
| `Exceptions`   | `List<Exception>` | Lista de exceções capturadas       |

### CepContainer

| Propriedade   | Tipo     | Descrição                    |
|---------------|----------|------------------------------|
| `Cep`         | `string` | CEP formatado                |
| `Logradouro`  | `string` | Nome da rua/avenida          |
| `Complemento` | `string` | Informações complementares   |
| `Bairro`      | `string` | Nome do bairro               |
| `Cidade`      | `string` | Nome da cidade               |
| `Uf`          | `string` | Sigla do estado (ex: SP, RJ) |

## 🔄 Fluxo de Funcionamento

```mermaid
graph TD
    A[Usuário solicita CEP] --> B{Validação}
    B -->|Inválido| C[Retorna erro]
    B -->|Válido| D[Tenta BrasilAPI]
    D -->|Sucesso| E[Retorna resultado]
    D -->|Falha/Não encontrado| F[Tenta ViaCEP]
    F -->|Sucesso| E
    F -->|Falha/Não encontrado| G[Tenta AwesomeAPI]
    G -->|Sucesso| E
    G -->|Falha/Não encontrado| H[Tenta OpenCEP]
    H -->|Sucesso| E
    H -->|Falha| I{Erro em todas?}
    I -->|Sim| J[Lança ServiceException]
    I -->|Não encontrado| K[Retorna null]
```

### Estratégia de Fallback

A biblioteca implementa um fluxo robusto de tentativas múltiplas para garantir máxima confiabilidade:

1. **BrasilAPI** - Primeira tentativa
2. **ViaCEP** - Segunda tentativa (se BrasilAPI falhar ou não encontrar)
3. **AwesomeAPI** - Terceira tentativa (se ViaCEP falhar ou não encontrar)
4. **OpenCEP** - Quarta e última tentativa (se AwesomeAPI falhar ou não encontrar)

#### Comportamento por Resultado

| Cenário                       | Comportamento                                                            |
|-------------------------------|--------------------------------------------------------------------------|
| **Sucesso**                   | Retorna o resultado encontrado imediatamente (não tenta próximo serviço) |
| **CEP não encontrado**        | Tenta o próximo serviço na fila                                          |
| **Falha/Erro**                | Tenta o próximo serviço na fila                                          |
| **Erro em todos os serviços** | Lança `ServiceException` com detalhes dos erros                          |
| **Não encontrado em nenhum**  | Retorna `null`                                                           |

### Validação

O CEP deve conter **8 caracteres numéricos**. A biblioteca aceita CEPs com ou sem formatação:

- ✅ `01310100`
- ✅ `01310-100`

### Tratamento de Erros

- Erros de validação retornam `Success = false` com mensagem descritiva
- Falhas em todas as tentativas lançam `ServiceException`
- CEP não encontrado em nenhum serviço retorna `null`
- Timeout padrão de 30 segundos (personalizável via `CancellationToken`)

## 🔧 Compatibilidade / Compatibility

- .NET 8.0
- .NET 9.0
- .NET 10.0
- .NET 11.0

## 📝 Licença

Este projeto está licenciado sob a [Licença MIT](https://opensource.org/licenses/MIT).

## 🔗 Links Úteis

- [BrasilAPI - Documentação](https://brasilapi.com.br/)
- [ViaCEP - Documentação](https://viacep.com.br/)
- [AwesomeAPI - Documentação](https://awesomeapi.com.br/)
- [OpenCEP - Documentação](https://github.com/filipedeschamps/cep-promise)
- [Repositório GitHub](https://github.com/rodabarbosa/CepBrasil)
- [NuGet Package](https://www.nuget.org/packages/Sirb.CepBrasil/)
- [SonarCloud - Quality Gate, Issues e Saúde do Projeto](https://sonarcloud.io/project/overview?id=rodabarbosa_Sirb.CepBrasil)

## 📋 Changelog

### Versão 1.5.0 (Atual)

- 🚀 Compatibilidade com .NET 11 (multi-target .NET 8, 9, 10 e 11)
- 📝 Descrição do pacote e README em português e inglês
- ⚡ Refatoração para maior performance e legibilidade, com sintaxe C# 12 fixa em todos os alvos
- 🧹 Correção de avisos de compilação e limpeza de código morto
- 📚 Documentação sincronizada e pendências resolvidas
- ✅ 100% de cobertura de linha, branch e método (419 testes)

### Versão 1.4.0

- 🚀 Nova estratégia de fallback entre múltiplos serviços (BrasilAPI → ViaCEP → AwesomeAPI → OpenCEP)
- 🎯 Melhorada confiabilidade e disponibilidade do serviço
- 🚀 Atualização para .NET 8, 9 e 10
- ⚠️ Remoção de suporte para .NET 5, 6 e 7
- ⚠️ Remoção do serviço dos Correios
- ✨ 100% de cobertura de testes unitários
- ✨ Documentação XML completa (padronizada em inglês na v1.5.0)
- ✨ Modernização da biblioteca

### Versão 1.3.1

- 🐛 Ajuste de dependência faltante
- ✨ Compatibilidade com .NET 8
- ⚠️ Remoção de suporte para .NET Core 3.0 e 3.1

### Versão 1.3.0

- ✨ Inclusão de compatibilidade com .NET 8
- 🚨 Remoção temporária do serviço dos Correios (em estudo)
- ✨ Adição de chamadas assíncronas com `CancellationToken`
- ⚡ Melhorias de performance

### Versão 1.2.0

- 🐛 Correções de bugs
- ⚡ Melhorias de performance

### Versão 1.1.0

- 🐛 Correções de bugs

### Versão 1.0.3

- ✨ Inclusão de compatibilidade com .NET 6 e 7

### Versão 1.0.2

- 🧹 Limpeza de caracteres indesejados no retorno

### Versão 1.0.1

- ✨ Compatibilidade com .NET Core 3 e 3.1

### Versão 1.0.0

- 🎉 Lançamento inicial para .NET 5

## 🤝 Contribuindo

Contribuições são bem-vindas! Sinta-se à vontade para abrir issues ou pull requests no [repositório GitHub](https://github.com/rodabarbosa/CepBrasil).

## 👤 Autor

**Rodrigo Araujo Barbosa**

---

**Nota:** Esta biblioteca utiliza serviços externos públicos (BrasilAPI, ViaCEP, AwesomeAPI e OpenCEP). A disponibilidade e precisão dos dados dependem destes provedores.

**Note:** This library relies on public external services (BrasilAPI, ViaCEP, AwesomeAPI and OpenCEP). Data availability and accuracy depend on these providers.
