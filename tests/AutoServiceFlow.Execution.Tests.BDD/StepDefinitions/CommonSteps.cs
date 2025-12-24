using AutoServiceFlow.Execution.Tests.BDD.Hooks;
using FluentAssertions;
using Reqnroll;
using System.Net;

namespace AutoServiceFlow.Execution.Tests.BDD.StepDefinitions;

[Binding]
public class CommonSteps
{
    private readonly ScenarioContext _scenarioContext;

    public CommonSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [Given(@"que eu sou um usuário autenticado com role ""(.*)""")]
    public void DadoQueEuSouUmUsuarioAutenticadoComRole(string role)
    {
        BddTestAuthHandler.Reset();
        BddTestAuthHandler.IsAuthenticated = true;
        BddTestAuthHandler.CurrentRole = role;
    }

    [Given(@"que eu não estou autenticado")]
    public void DadoQueEuNaoEstouAutenticado()
    {
        BddTestAuthHandler.Reset();
        BddTestAuthHandler.IsAuthenticated = false;
        BddTestAuthHandler.CurrentRole = null;
    }

    [Then(@"a resposta deve ter status code (\d+)")]
    public void EntaoARespostaDeveTerStatusCode(int statusCode)
    {
        var response = _scenarioContext.Get<HttpResponseMessage>("Response");
        ((int)response.StatusCode).Should().Be(statusCode);
    }

    protected HttpClient GetClient()
    {
        return _scenarioContext.Get<HttpClient>("HttpClient");
    }
}

