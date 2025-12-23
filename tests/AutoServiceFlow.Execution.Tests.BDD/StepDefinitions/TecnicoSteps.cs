using AutoServiceFlow.Execution.Tests.BDD.Hooks;
using FluentAssertions;
using Reqnroll;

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

    [When(@"eu tento listar todos os técnicos")]
    public async Task QuandoEuTentoListarTodosOsTecnicos()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/technicians?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu listo os técnicos com paginação")]
    public async Task QuandoEuListoOsTecnicosComPaginacao()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/technicians?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }
}
