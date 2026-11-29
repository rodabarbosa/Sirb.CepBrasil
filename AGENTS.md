# Agents Configuration

Este documento define os agentes especializados disponíveis para o projeto **Sirb.CepBrasil**.

## 📋 Visão Geral

O projeto utiliza agentes especializados do GitHub Copilot para auxiliar no desenvolvimento, testes, documentação e manutenção da biblioteca de consulta de CEP.

## 🤖 Agentes Disponíveis

### 1. **CSharpExpert** (Principal)

**Descrição:** Agente especializado em desenvolvimento .NET e C#.

**Quando usar:**

- Desenvolvimento de novas funcionalidades
- Refatoração de código existente
- Implementação de patterns e best practices
- Otimização de performance

**Responsabilidades:**

- Garantir código C# limpo e eficiente
- Aplicar SOLID principles
- Implementar design patterns adequados
- Seguir convenções .NET

**Comando:**

```
@CSharpExpert [sua solicitação]
```

---

### 2. **tdd-red** (Testes - Fase RED)

**Descrição:** Guia o desenvolvimento test-first criando testes que falham antes da implementação.

**Quando usar:**

- Início de nova funcionalidade
- Definição de comportamento esperado
- Criação de testes para requisitos

**Responsabilidades:**

- Criar testes xUnit que falham
- Documentar comportamento esperado
- Definir cenários de teste completos
- Garantir cobertura de edge cases

**Comando:**

```
@tdd-red Criar testes para [funcionalidade]
```

---

### 3. **tdd-green** (Testes - Fase GREEN)

**Descrição:** Implementa código mínimo para satisfazer os testes criados na fase RED.

**Quando usar:**

- Após criar testes na fase RED
- Implementação de funcionalidade mínima
- Fazer testes passarem

**Responsabilidades:**

- Implementar código que faz testes passarem
- Manter simplicidade
- Evitar over-engineering
- Garantir todos os testes passam

**Comando:**

```
@tdd-green Implementar código para passar nos testes
```

---

### 4. **tdd-refactor** (Testes - Fase REFACTOR)

**Descrição:** Melhora qualidade do código mantendo testes verdes.

**Quando usar:**

- Após testes passarem (fase GREEN)
- Melhorias de qualidade de código
- Aplicação de best practices
- Otimizações

**Responsabilidades:**

- Refatorar mantendo testes verdes
- Aplicar SOLID e Clean Code
- Melhorar performance quando necessário
- Atualizar documentação XML

**Comando:**

```
@tdd-refactor Refatorar [classe/método]
```

---

### 5. **se-technical-writer** (Documentação)

**Descrição:** Especialista em documentação técnica e XML documentation.

**Quando usar:**

- Criação/atualização de documentação XML
- Atualização de README.md
- Documentação de APIs públicas
- Exemplos de código

**Responsabilidades:**

- Criar documentação XML completa e clara
- Manter README.md atualizado
- Documentar todos os métodos públicos
- Criar exemplos de uso

**Comando:**

```
@se-technical-writer Documentar [classe/método]
```

---

### 6. **se-security-reviewer** (Segurança)

**Descrição:** Revisor focado em segurança e OWASP.

**Quando usar:**

- Code review de segurança
- Validação de entrada de dados
- Análise de vulnerabilidades
- Auditoria de código

**Responsabilidades:**

- Identificar vulnerabilidades
- Validar tratamento de exceções
- Verificar validação de entrada
- Garantir práticas seguras

**Comando:**

```
@se-security-reviewer Revisar segurança de [código]
```

---

### 7. **janitor** (Manutenção)

**Descrição:** Realiza tarefas de limpeza e manutenção do código.

**Quando usar:**

- Limpeza de código legado
- Remoção de código morto
- Simplificação de código complexo
- Organização de namespaces

**Responsabilidades:**

- Remover código não utilizado
- Simplificar código complexo
- Organizar estrutura de arquivos
- Atualizar dependências

**Comando:**

```
@janitor Limpar e organizar [área do código]
```

---

### 8. **dotnet-upgrade** (Modernização)

**Descrição:** Especialista em atualização e modernização de código .NET.

**Quando usar:**

- Atualização de versão do .NET
- Migração de APIs obsoletas
- Modernização de código legado
- Aplicação de novos recursos da linguagem

**Responsabilidades:**

- Atualizar código para versões recentes
- Substituir APIs obsoletas
- Aplicar novos recursos do C#
- Manter compatibilidade multi-target

**Comando:**

```
@dotnet-upgrade Modernizar [código/projeto]
```

---

### 9. **plan** (Planejamento)

**Descrição:** Assistente de planejamento estratégico e análise arquitetural.

**Quando usar:**

- Planejamento de novas features
- Análise de impacto de mudanças
- Definição de estratégia de implementação
- Revisão arquitetural

**Responsabilidades:**

- Criar planos de implementação
- Analisar impacto de mudanças
- Sugerir arquitetura adequada
- Documentar decisões técnicas

**Comando:**

```
@plan Planejar implementação de [feature]
```

---

## 🔄 Workflow TDD Recomendado

Para desenvolvimento de novas funcionalidades, siga este workflow:

### 1. **Planejamento**

```bash
@plan Planejar implementação de busca de CEP por múltiplos provedores
```

### 2. **RED - Criar Testes**

```bash
@tdd-red Criar testes para validação de formato de CEP
```

### 3. **GREEN - Implementar**

```bash
@tdd-green Implementar validação de CEP
```

### 4. **REFACTOR - Melhorar**

```bash
@tdd-refactor Refatorar validação de CEP aplicando best practices
```

### 5. **Documentar**

```bash
@se-technical-writer Documentar classe CepValidation
```

### 6. **Revisar Segurança**

```bash
@se-security-reviewer Revisar tratamento de entrada na validação de CEP
```

---

## 📊 Cobertura de Testes

### Requisito Obrigatório

- **100% de cobertura de código**
- Todos os métodos públicos devem ter testes
- Todos os edge cases devem ser testados
- Testes devem usar xUnit com Assert nativo
- **Nomenclatura clara e descritiva** para métodos de teste
- **Atributo `[Fact(DisplayName = "...")]` ou `[Theory(DisplayName = "...")]` obrigatório** para descrever o teste em português

### Padrão de Nomenclatura de Testes

#### Estrutura do Nome do Método

```
MetodoTestado_Condicao_ResultadoEsperado
```

#### Exemplos:

```csharp
// ✅ BOM: Nome claro e descritivo
[Fact(DisplayName = "Deve retornar sucesso quando CEP é válido")]
public async Task FindAsync_QuandoCepValido_DeveRetornarSucesso()

[Fact(DisplayName = "Deve retornar erro quando CEP está vazio")]
public async Task FindAsync_QuandoCepVazio_DeveRetornarErro()

[Theory(DisplayName = "Deve retornar erro quando CEP é nulo ou vazio")]
[InlineData("")]
[InlineData(null)]
public async Task FindAsync_QuandoCepNuloOuVazio_DeveRetornarErro(string cep)

// ❌ RUIM: Nome genérico, sem DisplayName
[Fact]
public async Task Test1()

// ❌ RUIM: Nome vago, sem contexto
[Fact]
public async Task TestaCep()
```

### Verificação de Cobertura

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=lcov /p:CoverletOutput=./lcov.info
```

---

## 📝 Documentação XML

### Requisito Obrigatório

- **100% de documentação XML**
- Todas as classes, métodos e propriedades públicas devem ter XML documentation
- Documentação XML sempre em **inglês** (ver Best Practices §6); textos de negócio e `DisplayName` de testes permanecem em português
- Incluir exemplos quando apropriado

### Template de Documentação

#### Código de Produção

```csharp
/// <summary>
/// Searches for address information using the provided postal code (CEP).
/// </summary>
/// <param name="cep">Postal code to query (format: 00000000 or 00000-000).</param>
/// <returns>The address information, or <see langword="null"/> when not found.</returns>
/// <exception cref="ServiceException">When every provider fails.</exception>
/// <example>
/// Usage example:
/// <code>
/// var resultado = Metodo("valor");
/// </code>
/// </example>
```

#### Testes Unitários

```csharp
/// <summary>
/// Verifies that the method succeeds when the input is valid.
/// </summary>
[Fact(DisplayName = "Deve retornar sucesso quando entrada é válida")]
public async Task Metodo_QuandoEntradaValida_DeveRetornarSucesso()
{
    // Arrange
    var parametro = "valor válido";
    
    // Act
    var resultado = await Metodo(parametro);
    
    // Assert
    resultado.Success.Should().BeTrue();
}
```

---

## 🎯 Best Practices

### 1. **SOLID Principles**

- Single Responsibility Principle
- Open/Closed Principle
- Liskov Substitution Principle
- Interface Segregation Principle
- Dependency Inversion Principle

### 2. **Clean Code**

- Nomes descritivos
- Métodos pequenos e focados
- Baixo acoplamento
- Alta coesão
- DRY (Don't Repeat Yourself)

### 3. **Async/Await**

- Usar `async/await` para operações I/O
- Suportar `CancellationToken`
- Evitar blocking calls
- Tratar exceções em código assíncrono

### 4. **Tratamento de Erros**

- Criar exceções customizadas quando apropriado
- Documentar exceções que podem ser lançadas
- Não suprimir exceções sem justificativa
- Logging adequado de erros

### 5. **Performance**

- Reutilizar `HttpClient`
- Evitar alocações desnecessárias
- Usar `Span<T>` quando apropriado
- Considerar pool de objetos para objetos grandes

### 6. **XML Documentation Standards**

**⚠️ CRITICAL REQUIREMENT:**

- **ALL XML documentation MUST be written in English (not Portuguese)**
- This ensures international compatibility and broader library adoption
- Use clear, concise English for all `<summary>`, `<param>`, `<returns>`, `<exception>`, and `<example>` tags
- Follow standard C# XML documentation conventions

**Example:**

```csharp
/// <summary>
/// Searches for address information using the provided postal code (CEP).
/// </summary>
/// <param name="cep">Postal code to query (format: 00000000 or 00000-000)</param>
/// <param name="cancellationToken">Cancellation token for the operation.</param>
/// <returns>
/// Returns a <see cref="CepResult"/> object containing the address information.
/// </returns>
/// <exception cref="ArgumentNullException">When the postal code is null or empty</exception>
public async Task<CepResult> FindAsync(string cep, CancellationToken cancellationToken)
{
    // Implementation
}
```

**Note:** While DisplayName attributes in tests can remain in Portuguese for developer convenience, ALL public API XML documentation must be in English.

---

## 🔍 Code Review Checklist

Antes de aprovar qualquer mudança, verificar:

- [ ] Testes unitários criados/atualizados
- [ ] Cobertura de 100% mantida
- [ ] **Nomenclatura de testes clara e descritiva** (Metodo_Quando_Deve)
- [ ] **Todos os testes têm atributo `[Fact(DisplayName = "...")]` ou `[Theory(DisplayName = "...")]`**
- [ ] **Documentação XML completa, atualizada e EM INGLÊS (English)**
- [ ] README.md atualizado (se necessário)
- [ ] Código segue SOLID principles
- [ ] Tratamento de erros adequado
- [ ] Performance considerada
- [ ] Sem código morto ou comentado
- [ ] Nomes claros e descritivos
- [ ] Compatibilidade multi-target mantida (.NET 8, 9, 10)
- [ ] SonarCloud: nenhuma nova issue e Quality Gate `OK` (ver seção "SonarCloud — Issues e Saúde do Projeto")

---

## 🚀 Comandos Úteis

### Executar Testes

```bash
dotnet test
```

### Executar Testes com Cobertura

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Build do Projeto

```bash
dotnet build
```

### Criar Pacote NuGet

```bash
dotnet pack
```

### Verificar Código

```bash
dotnet format --verify-no-changes
```

---

## 🔎 SonarCloud — Issues e Saúde do Projeto

Este projeto é monitorado continuamente no SonarCloud:

- **Visão geral (Quality Gate, Issues, Cobertura, Code Smells):** https://sonarcloud.io/project/overview?id=rodabarbosa_Sirb.CepBrasil
- **Project key:** `rodabarbosa_Sirb.CepBrasil`
- **Organização:** `rodabarbosa`

**Obrigatório em toda correção ou alteração futura:** consultar as issues em aberto e a saúde do app no SonarCloud **antes** de implementar e **após** a verificação determinística (build/testes). Nenhuma alteração deve introduzir novas issues (bugs, vulnerabilities, code smells, hotspots) nem rebaixar o Quality Gate. Quality Gate diferente de `OK` ou novas issues atribuídas à mudança = `FAIL`; retorne à execução como tarefa nova (conforme regra do `AGENTS.md` mestre do workspace).

Comandos determinísticos (Web API pública; não exigem token para este projeto público):

```bash
# Issues em aberto — tipo, severidade, arquivo:linha e mensagem
curl -s "https://sonarcloud.io/api/issues/search?projects=rodabarbosa_Sirb.CepBrasil&statuses=OPEN,CONFIRMED&resolved=false&ps=100" | jq -r '.issues[] | "\(.type) \(.severity) \(.component):\(.textRange.startLine) — \(.message)"'

# Saúde do projeto — Quality Gate, bugs, vulnerabilities, code smells, duplicação e rating
curl -s "https://sonarcloud.io/api/measures/component?component=rodabarbosa_Sirb.CepBrasil&metricKeys=alert_status,bugs,vulnerabilities,code_smells,duplicated_lines_density,sqale_rating" | jq .component.measures

# Status do Quality Gate — critério binário: esperado "OK"
curl -s "https://sonarcloud.io/api/qualitygates/project_status?projectKey=rodabarbosa_Sirb.CepBrasil" | jq -r '.projectStatus.status'
```

> Sem `jq`, remova o pipe para inspecionar o JSON bruto. Ao executar SonarQube/SonarCloud, incremente `skills/code-review-and-quality/references/rules-csharp.json` (configuração global do usuário, fora deste repositório) com os achados reais da ferramenta — regra do `AGENTS.md` mestre do workspace. A ausência desse arquivo deve ser declarada, nunca presumida como "código limpo".

---

## 🚀 Estado Atual (v1.5.0)

- **Multi-target:** `net8.0;net9.0;net10.0;net11.0`, com sintaxe fixada em **C# 12** (`<LangVersion>12.0</LangVersion>`) em todos os alvos.
- **Versão:** 1.5.0. Descrição do pacote em português e inglês.
- **Fallback:** BrasilAPI → ViaCEP → AwesomeAPI → OpenCEP. Sucesso retorna imediato; falha/404/timeout tenta o próximo; erro em todos lança `ServiceException`; não encontrado em nenhum retorna `null`.
- **Timeout centralizado:** `Sirb.CepBrasil/Helpers/CepTimeout.cs` (`DefaultMilliseconds = 30_000`). Nunca duplicar a criação de `CancellationTokenSource` nos serviços.
- **Benchmarks:** `Sirb.CepBrasil.Benchmark` (net8.0) mede operações reais da biblioteca (`RemoveMask`, máscara, validação, `Format`, `Normalize`), sem código SOAP/Correios.

## ⚡ Regras de Performance para Desenvolvimento

**Hot paths (validação, formatação, normalização, fallback):**

- Sem LINQ em hot paths (`Count()`, `Select()`, `Where()`) — use loops com contadores; LINQ aloca enumerador e delegados.
- Sem `Regex` para padrões triviais de CEP (8/9 dígitos com hífen na posição 5). Use `char.IsDigit`, `string.Create` e `string.Insert`. Se regex for inevitável, **sempre** informe `TimeSpan` de timeout (ReDoS).
- Concatenação de mensagens em loop → `StringBuilder`; nunca `+=` em string dentro de loop.
- `HttpResponseMessage` **sempre** com `using`, inclusive no caminho de erro (`BaseService.ExecuteRequestAsync`).
- `HttpClient` reutilizado; nunca `new HttpClient()` por requisição.
- `ConfigureAwait(false)` em todo código de biblioteca.
- Cancelamento: encaminhe `CancellationToken`; use `CepTimeout.CreateSource` quando não houver token externo.
- Elimine código morto (campos, constantes, métodos não usados) no mesmo ciclo da mudança.

**Fluxo de verificação (determinístico — rode antes de qualquer delegação):**

```bash
dotnet build Sirb.CepBrasil.slnx -c Release           # 0 avisos / 0 erros, 4 TFMs
dotnet test Sirb.CepBrasil.slnx -c Release --no-build # reaproveita o build; evita recompilar 4 TFMs
dotnet format Sirb.CepBrasil.slnx --verify-no-changes --no-restore # estilo, sem alterar arquivos
qodana scan --linter=qodana-cdnet --no-build          # análise estática (Community, sem token)
```

> **Qodana:** a configuração está em `qodana.yaml` (linter `qodana-cdnet`, solution `Sirb.CepBrasil.slnx`). O linter `qodana-dotnet` exige `QODANA_TOKEN` (Qodana Cloud). O container do Qodana traz SDK .NET 10 e não consegue compilar o alvo `net11.0`, por isso `--no-build` é obrigatório; como consequência, `.CSharpErrors` e `CS1574/1584/1581/1580` são ruído de resolução de símbolos, não defeitos reais. A verificação confiável é o build no host (SDK 11), que deve permanecer com 0 avisos e 0 erros.

- `.editorconfig`: `end_of_line = lf` e UTF-8 sem BOM, alinhados ao repositório — não reescreva finais de linha nem insira BOM ao editar.
- Cobertura obrigatória: 100% de linha, branch e método. Medir com `dotnet test Sirb.CepBrasil.Test/Sirb.CepBrasil.Test.csproj -c Release -f net8.0 --no-build /p:CollectCoverage=true /p:CoverletOutputFormat=opencover`.
- Após alterar código, sincronize **no mesmo ciclo** toda a documentação que descreve o comportamento alterado (README, `docs/`, versão, CI). Sem documentação correspondente, registre `N/A` com evidência (`git diff`/`grep`).
- Meça antes de otimizar: rode os benchmarks em `Sirb.CepBrasil.Benchmark`; não otimize sem evidência.

---

Para questões sobre uso de agentes ou configuração do projeto:

- Consulte este `AGENTS.md` (agentes, workflow TDD, performance e verificações)
- Revise o `README.md` para contexto do projeto e o `docs/README.md` para o índice da documentação
- Verifique exemplos de código existentes em `Sirb.CepBrasil.Test/`

---

**Última atualização:** 2026-11-29
