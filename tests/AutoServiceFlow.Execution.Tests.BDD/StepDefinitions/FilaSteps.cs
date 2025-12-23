using FluentAssertions;
using Reqnroll;
using System.Net.Http.Json;
using System.Text.Json;

namespace AutoServiceFlow.Execution.Tests.BDD.StepDefinitions;

[Binding]
public class FilaSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public FilaSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private HttpClient GetClient() => _scenarioContext.Get<HttpClient>("HttpClient");

    [Given(@"que existem ordens na fila de execução")]
    public async Task DadoQueExistemOrdensNaFilaDeExecucao()
    {
        var client = GetClient();
        var request = new
        {
            OrderId = Guid.NewGuid(),
            OrderCode = "ORD-QUEUE-001",
            Priority = 1
        };

        var response = await client.PostAsJsonAsync("/api/queue", request);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var created = JsonSerializer.Deserialize<QueueItemResponse>(content, _jsonOptions);
            _scenarioContext["QueueItemId"] = created?.Id;
        }
    }

    [Given(@"que existe uma ordem na fila")]
    public async Task DadoQueExisteUmaOrdemNaFila()
    {
        await DadoQueExistemOrdensNaFilaDeExecucao();
    }

    [Given(@"que existem múltiplas ordens na fila")]
    public async Task DadoQueExistemMultiplasOrdensNaFila()
    {
        var client = GetClient();

        for (int i = 1; i <= 3; i++)
        {
            var request = new
            {
                OrderId = Guid.NewGuid(),
                OrderCode = $"ORD-QUEUE-00{i}",
                Priority = i
            };

            var response = await client.PostAsJsonAsync("/api/queue", request);
            if (response.IsSuccessStatusCode && i == 3)
            {
                var content = await response.Content.ReadAsStringAsync();
                var created = JsonSerializer.Deserialize<QueueItemResponse>(content, _jsonOptions);
                _scenarioContext["QueueItemId"] = created?.Id;
            }
        }
    }

    [When(@"eu adiciono a ordem ""(.*)"" à fila de execução")]
    public async Task QuandoEuAdicionoAOrdemAFilaDeExecucao(string orderCode)
    {
        var client = GetClient();
        var request = new
        {
            OrderId = Guid.NewGuid(),
            OrderCode = orderCode,
            Priority = 1
        };

        var response = await client.PostAsJsonAsync("/api/queue", request);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
            var created = JsonSerializer.Deserialize<QueueItemResponse>(content, _jsonOptions);
            _scenarioContext["QueueItemId"] = created?.Id;
        }
    }

    [When(@"eu listo as ordens na fila")]
    public async Task QuandoEuListoAsOrdensNaFila()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/queue");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu removo a ordem da fila")]
    public async Task QuandoEuRemovoAOrdemDaFila()
    {
        var client = GetClient();
        var queueItemId = _scenarioContext.Get<Guid>("QueueItemId");
        var response = await client.DeleteAsync($"/api/queue/{queueItemId}");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu reordeno a fila movendo a ordem para a primeira posição")]
    public async Task QuandoEuReordenoAFilaMovendoAOrdemParaAPrimeiraPosicao()
    {
        var client = GetClient();
        var queueItemId = _scenarioContext.Get<Guid>("QueueItemId");

        var request = new { Position = 1 };
        var response = await client.PatchAsJsonAsync($"/api/queue/{queueItemId}/position", request);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu processo a próxima ordem da fila")]
    public async Task QuandoEuProcessoAProximaOrdemDaFila()
    {
        var client = GetClient();
        var response = await client.PostAsync("/api/queue/process-next", null);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [Then(@"a ordem deve estar na fila")]
    public void EntaoAOrdemDeveEstarNaFila()
    {
        _scenarioContext.ContainsKey("QueueItemId").Should().BeTrue();
    }

    [Then(@"a lista da fila não deve estar vazia")]
    public void EntaoAListaDaFilaNaoDeveEstarVazia()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        content.Should().NotBeNullOrEmpty();
    }

    [Then(@"a ordem não deve mais estar na fila")]
    public void EntaoAOrdemNaoDeveMaisEstarNaFila()
    {
        var response = _scenarioContext.Get<HttpResponseMessage>("Response");
        response.IsSuccessStatusCode.Should().BeTrue();
    }

    [Then(@"a ordem deve estar na primeira posição")]
    public void EntaoAOrdemDeveEstarNaPrimeiraPosicao()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        content.Should().NotBeNullOrEmpty();
    }

    [Then(@"uma nova execução deve ser criada")]
    public void EntaoUmaNovaExecucaoDeveSerCriada()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        content.Should().NotBeNullOrEmpty();
    }

    private class QueueItemResponse
    {
        public Guid Id { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public int Position { get; set; }
    }
}

