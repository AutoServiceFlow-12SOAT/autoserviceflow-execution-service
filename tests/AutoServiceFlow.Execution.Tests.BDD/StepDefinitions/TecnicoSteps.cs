using AutoServiceFlow.Execution.Tests.BDD.Hooks;
using FluentAssertions;
using Reqnroll;
using System.Net.Http.Json;

namespace AutoServiceFlow.Execution.Tests.BDD.StepDefinitions;

[Binding]
public class TecnicoSteps
{
    private readonly ScenarioContext _scenarioContext;

    public TecnicoSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private HttpClient GetClient() => _scenarioContext.Get<HttpClient>("HttpClient");

    [When(@"eu listo os técnicos com paginação")]
    public async Task QuandoEuListoOsTecnicosComPaginacao()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/technicians?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu crio um técnico com os seguintes dados:")]
    public async Task QuandoEuCrioUmTecnicoComOsSeguintesDados(Table table)
    {
        var client = GetClient();
        var row = table.Rows[0];

        var request = new
        {
            Name = row["Name"],
            Specialization = row["Specialization"]
        };

        var response = await client.PostAsJsonAsync("/api/technicians", request);
        _scenarioContext["Response"] = response;
    }

    [When(@"eu tento criar um técnico com nome ""(.*)""")]
    public async Task QuandoEuTentoCriarUmTecnicoComNome(string name)
    {
        var client = GetClient();
        var request = new
        {
            Name = name,
            Specialization = "Geral"
        };

        var response = await client.PostAsJsonAsync("/api/technicians", request);
        _scenarioContext["Response"] = response;
    }
}
