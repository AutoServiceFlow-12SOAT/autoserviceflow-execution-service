using System.Net;
using System.Net.Http.Json;
using AutoServiceFlow.Execution.Application.Contracts.Dtos.Technicians;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Integration;

public class TechnicianEndpointTests : IntegrationTestBase
{
    [Fact]
    public async Task GetTechnicians_ShouldReturnOk()
    {
        var response = await Client.GetAsync("/api/technicians?page=1&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetTechnicians_ShouldReturnPaginatedList()
    {
        var response = await Client.GetAsync("/api/technicians?page=1&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<TechnicianListResponseDto>();
        result.Should().NotBeNull();
        result!.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
    }

    [Fact]
    public async Task CreateTechnician_WithValidData_ShouldReturnCreated()
    {
        var request = new CreateTechnicianDto("Ricardo Mendes", "Mechanic");

        var response = await Client.PostAsJsonAsync("/api/technicians", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<TechnicianResponseDto>();
        result.Should().NotBeNull();
        result!.Name.Should().Be("Ricardo Mendes");
        result.Specialization.Should().Be("Mechanic");
    }

    [Fact]
    public async Task CreateTechnician_WithInvalidData_ShouldReturnBadRequest()
    {
        var request = new CreateTechnicianDto("", "");

        var response = await Client.PostAsJsonAsync("/api/technicians", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateAndGetTechnicians_ShouldContainCreatedTechnician()
    {
        var request = new CreateTechnicianDto("Maria Santos", "Electrician");
        await Client.PostAsJsonAsync("/api/technicians", request);

        var response = await Client.GetAsync("/api/technicians?page=1&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<TechnicianListResponseDto>();
        result.Should().NotBeNull();
        result!.TotalCount.Should().BeGreaterThan(0);
    }
}

