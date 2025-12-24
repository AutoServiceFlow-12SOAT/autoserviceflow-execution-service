using AutoServiceFlow.Execution.Tests.BDD.Hooks;
using Reqnroll;
using System.Net.Http.Json;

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

    [When(@"eu listo as execuções com paginação")]
    public async Task QuandoEuListoAsExecucoesComPaginacao()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/executions?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu tento listar todas as execuções")]
    public async Task QuandoEuTentoListarTodasAsExecucoes()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/executions?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu crio uma execução com os seguintes dados:")]
    public async Task QuandoEuCrioUmaExecucaoComOsSeguintesDados(Table table)
    {
        var client = GetClient();
        var row = table.Rows[0];

        var request = new
        {
            OrderId = Guid.Parse(row["OrderId"]),
            OrderCode = $"OS-{DateTime.Now:yyyyMMddHHmmss}",
            ClientId = Guid.NewGuid(),
            ClientName = row["ClientName"],
            VehicleId = Guid.NewGuid(),
            VehicleDescription = row["VehicleDescription"],
            BudgetId = Guid.NewGuid(),
            BudgetCode = $"ORC-{DateTime.Now:yyyyMMddHHmmss}",
            Priority = 3
        };

        var response = await client.PostAsJsonAsync("/api/executions", request);
        _scenarioContext["Response"] = response;
    }

    [When(@"eu busco uma execução com ID ""(.*)""")]
    public async Task QuandoEuBuscoUmaExecucaoComId(string id)
    {
        var client = GetClient();
        var response = await client.GetAsync($"/api/executions/{id}");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu listo as execuções com status ""(.*)""")]
    public async Task QuandoEuListoAsExecucoesComStatus(string status)
    {
        var client = GetClient();
        var response = await client.GetAsync($"/api/executions?page=1&pageSize=10&status={status}");
        _scenarioContext["Response"] = response;
    }
}
