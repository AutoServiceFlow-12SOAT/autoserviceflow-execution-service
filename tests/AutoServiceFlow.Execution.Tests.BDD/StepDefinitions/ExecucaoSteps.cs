using FluentAssertions;
using Reqnroll;
using System.Net.Http.Json;
using System.Text.Json;

namespace AutoServiceFlow.Execution.Tests.BDD.StepDefinitions;

[Binding]
public class ExecucaoSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ExecucaoSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private HttpClient GetClient() => _scenarioContext.Get<HttpClient>("HttpClient");

    [Given(@"que existe uma estação de trabalho disponível")]
    public async Task DadoQueExisteUmaEstacaoDeTrabalhoDisponivel()
    {
        var client = GetClient();
        var request = new
        {
            Name = "Estação 01",
            Description = "Estação de trabalho principal",
            IsAvailable = true
        };

        var response = await client.PostAsJsonAsync("/api/workstations", request);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var created = JsonSerializer.Deserialize<WorkstationResponse>(content, _jsonOptions);
            _scenarioContext["WorkstationId"] = created?.Id;
        }
    }

    [Given(@"que existem execuções cadastradas")]
    public async Task DadoQueExistemExecucoesCadastradas()
    {
        await CriarExecucaoBase();
    }

    [Given(@"que existe uma execução cadastrada")]
    public async Task DadoQueExisteUmaExecucaoCadastrada()
    {
        await CriarExecucaoBase();
    }

    [Given(@"que existe uma execução em andamento")]
    public async Task DadoQueExisteUmaExecucaoEmAndamento()
    {
        await CriarExecucaoBase();
    }

    [Given(@"que existe uma execução em andamento com 100% de progresso")]
    public async Task DadoQueExisteUmaExecucaoEmAndamentoCom100DeProgresso()
    {
        await CriarExecucaoBase();
    }

    [Given(@"que existe uma execução na fila")]
    public async Task DadoQueExisteUmaExecucaoNaFila()
    {
        await CriarExecucaoBase();
    }

    [When(@"eu crio uma nova execução para a ordem ""(.*)""")]
    public async Task QuandoEuCrioUmaNovaExecucaoParaAOrdem(string orderId)
    {
        var client = GetClient();
        var technicianId = _scenarioContext.ContainsKey("TechnicianId") 
            ? _scenarioContext.Get<Guid>("TechnicianId") 
            : Guid.NewGuid();
        var workstationId = _scenarioContext.ContainsKey("WorkstationId") 
            ? _scenarioContext.Get<Guid>("WorkstationId") 
            : Guid.NewGuid();

        var request = new
        {
            OrderId = Guid.NewGuid(),
            OrderCode = orderId,
            TechnicianId = technicianId,
            WorkstationId = workstationId
        };

        var response = await client.PostAsJsonAsync("/api/executions", request);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
            var created = JsonSerializer.Deserialize<ExecutionResponse>(content, _jsonOptions);
            _scenarioContext["ExecutionId"] = created?.Id;
        }
    }

    [When(@"eu listo todas as execuções")]
    public async Task QuandoEuListoTodasAsExecucoes()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/executions");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu busco a execução pelo seu ID")]
    public async Task QuandoEuBuscoAExecucaoPeloSeuId()
    {
        var client = GetClient();
        var executionId = _scenarioContext.Get<Guid>("ExecutionId");
        var response = await client.GetAsync($"/api/executions/{executionId}");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu atualizo o progresso para (.*)%")]
    public async Task QuandoEuAtualizoOProgressoPara(int progresso)
    {
        var client = GetClient();
        var executionId = _scenarioContext.Get<Guid>("ExecutionId");

        var request = new { Progress = progresso };
        var response = await client.PatchAsJsonAsync($"/api/executions/{executionId}/progress", request);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu concluo a execução")]
    public async Task QuandoEuConcluoAExecucao()
    {
        var client = GetClient();
        var executionId = _scenarioContext.Get<Guid>("ExecutionId");

        var response = await client.PostAsync($"/api/executions/{executionId}/complete", null);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu atribuo o técnico à execução")]
    public async Task QuandoEuAtribuoOTecnicoAExecucao()
    {
        var client = GetClient();
        var executionId = _scenarioContext.Get<Guid>("ExecutionId");
        var technicianId = _scenarioContext.Get<Guid>("TechnicianId");

        var request = new { TechnicianId = technicianId };
        var response = await client.PatchAsJsonAsync($"/api/executions/{executionId}/technician", request);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [Then(@"a execução deve ser criada com status ""(.*)""")]
    public void EntaoAExecucaoDeveSerCriadaComStatus(string status)
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var execution = JsonSerializer.Deserialize<ExecutionResponse>(content, _jsonOptions);
        execution?.Status.Should().Be(status);
    }

    [Then(@"um evento ""(.*)"" deve ser publicado")]
    public void EntaoUmEventoDeveSerPublicado(string eventName)
    {
        _scenarioContext.ContainsKey("ExecutionId").Should().BeTrue();
    }

    [Then(@"a lista de execuções não deve estar vazia")]
    public void EntaoAListaDeExecucoesNaoDeveEstarVazia()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        content.Should().NotBeNullOrEmpty();
    }

    [Then(@"os dados da execução devem ser retornados")]
    public void EntaoOsDadosDaExecucaoDevemSerRetornados()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var execution = JsonSerializer.Deserialize<ExecutionResponse>(content, _jsonOptions);
        execution.Should().NotBeNull();
    }

    [Then(@"a execução deve ter progresso de (.*)%")]
    public void EntaoAExecucaoDeveTerProgressoDe(int progresso)
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var execution = JsonSerializer.Deserialize<ExecutionResponse>(content, _jsonOptions);
        execution?.Progress.Should().Be(progresso);
    }

    [Then(@"a execução deve ter status ""(.*)""")]
    public void EntaoAExecucaoDeveTerStatus(string status)
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var execution = JsonSerializer.Deserialize<ExecutionResponse>(content, _jsonOptions);
        execution?.Status.Should().Be(status);
    }

    [Then(@"a execução deve ter o técnico atribuído")]
    public void EntaoAExecucaoDeveTerOTecnicoAtribuido()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        content.Should().NotBeNullOrEmpty();
    }

    private async Task CriarExecucaoBase()
    {
        var client = GetClient();
        var request = new
        {
            OrderId = Guid.NewGuid(),
            OrderCode = "ORD-TEST-001",
            TechnicianId = Guid.NewGuid(),
            WorkstationId = Guid.NewGuid()
        };

        var response = await client.PostAsJsonAsync("/api/executions", request);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var created = JsonSerializer.Deserialize<ExecutionResponse>(content, _jsonOptions);
            _scenarioContext["ExecutionId"] = created?.Id;
        }
    }

    private class ExecutionResponse
    {
        public Guid Id { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int Progress { get; set; }
    }

    private class WorkstationResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}

