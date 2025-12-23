using AutoServiceFlow.Execution.Tests.BDD.Hooks;
using FluentAssertions;
using Reqnroll;

namespace AutoServiceFlow.Execution.Tests.BDD.StepDefinitions;

[Binding]
public class ExecucaoSteps
{
    private readonly ScenarioContext _scenarioContext;

    public ExecucaoSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private HttpClient GetClient() => _scenarioContext.Get<HttpClient>("HttpClient");

    [When(@"eu tento listar todas as execuções")]
    public async Task QuandoEuTentoListarTodasAsExecucoes()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/executions?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu listo as execuções com paginação")]
    public async Task QuandoEuListoAsExecucoesComPaginacao()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/executions?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }
}
