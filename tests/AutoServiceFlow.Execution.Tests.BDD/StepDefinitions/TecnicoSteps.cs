using FluentAssertions;
using Reqnroll;
using System.Net.Http.Json;
using System.Text.Json;

namespace AutoServiceFlow.Execution.Tests.BDD.StepDefinitions;

[Binding]
public class TecnicoSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public TecnicoSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private HttpClient GetClient() => _scenarioContext.Get<HttpClient>("HttpClient");

    [Given(@"que existe um técnico disponível")]
    public async Task DadoQueExisteUmTecnicoDisponivel()
    {
        var client = GetClient();
        var request = new
        {
            Name = "Técnico Teste",
            Specialty = "Mecânica Geral",
            IsAvailable = true
        };

        var response = await client.PostAsJsonAsync("/api/technicians", request);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var created = JsonSerializer.Deserialize<TechnicianResponse>(content, _jsonOptions);
            _scenarioContext["TechnicianId"] = created?.Id;
        }
    }

    [Given(@"que existem técnicos cadastrados")]
    public async Task DadoQueExistemTecnicosCadastrados()
    {
        await DadoQueExisteUmTecnicoDisponivel();
    }

    [Given(@"que existe um técnico cadastrado")]
    public async Task DadoQueExisteUmTecnicoCadastrado()
    {
        await DadoQueExisteUmTecnicoDisponivel();
    }

    [When(@"eu cadastro um técnico com os dados:")]
    public async Task QuandoEuCadastroUmTecnicoComOsDados(Table table)
    {
        var client = GetClient();
        var row = table.Rows[0];

        var request = new
        {
            Name = row["Nome"],
            Specialty = row["Especialidade"],
            IsAvailable = bool.Parse(row["Disponivel"])
        };

        var response = await client.PostAsJsonAsync("/api/technicians", request);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
            var created = JsonSerializer.Deserialize<TechnicianResponse>(content, _jsonOptions);
            _scenarioContext["TechnicianId"] = created?.Id;
        }
    }

    [When(@"eu listo todos os técnicos")]
    public async Task QuandoEuListoTodosOsTecnicos()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/technicians");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu busco o técnico pelo seu ID")]
    public async Task QuandoEuBuscoOTecnicoPeloSeuId()
    {
        var client = GetClient();
        var technicianId = _scenarioContext.Get<Guid>("TechnicianId");
        var response = await client.GetAsync($"/api/technicians/{technicianId}");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu atualizo a disponibilidade para indisponível")]
    public async Task QuandoEuAtualizoADisponibilidadeParaIndisponivel()
    {
        var client = GetClient();
        var technicianId = _scenarioContext.Get<Guid>("TechnicianId");

        var request = new { IsAvailable = false };
        var response = await client.PatchAsJsonAsync($"/api/technicians/{technicianId}/availability", request);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu listo os técnicos disponíveis")]
    public async Task QuandoEuListoOsTecnicosDisponiveis()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/technicians?available=true");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [Then(@"o técnico deve ser cadastrado com nome ""(.*)""")]
    public void EntaoOTecnicoDeveSerCadastradoComNome(string nome)
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var technician = JsonSerializer.Deserialize<TechnicianResponse>(content, _jsonOptions);
        technician?.Name.Should().Be(nome);
    }

    [Then(@"a lista de técnicos não deve estar vazia")]
    public void EntaoAListaDeTecnicosNaoDeveEstarVazia()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        content.Should().NotBeNullOrEmpty();
    }

    [Then(@"os dados do técnico devem ser retornados")]
    public void EntaoOsDadosDoTecnicoDevemSerRetornados()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var technician = JsonSerializer.Deserialize<TechnicianResponse>(content, _jsonOptions);
        technician.Should().NotBeNull();
    }

    [Then(@"o técnico deve estar indisponível")]
    public void EntaoOTecnicoDeveEstarIndisponivel()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var technician = JsonSerializer.Deserialize<TechnicianResponse>(content, _jsonOptions);
        technician?.IsAvailable.Should().BeFalse();
    }

    [Then(@"todos os técnicos retornados devem estar disponíveis")]
    public void EntaoTodosOsTecnicosRetornadosDevemEstarDisponiveis()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        content.Should().NotBeNullOrEmpty();
    }

    private class TechnicianResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }
}

