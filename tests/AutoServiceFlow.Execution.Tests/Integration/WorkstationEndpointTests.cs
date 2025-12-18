using System.Net;
using System.Net.Http.Json;
using AutoServiceFlow.Execution.Application.Contracts.DTOs.Workstations;
using FluentAssertions;

namespace AutoServiceFlow.Execution.Tests.Integration;

public class WorkstationEndpointTests : IntegrationTestBase
{
    [Fact]
    public async Task GetWorkstations_ShouldReturnOk()
    {
        var response = await Client.GetAsync("/api/workstations?page=1&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetWorkstations_ShouldReturnPaginatedList()
    {
        var response = await Client.GetAsync("/api/workstations?page=1&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<WorkstationListResponseDTO>();
        result.Should().NotBeNull();
        result!.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
    }

    [Fact]
    public async Task CreateWorkstation_WithValidData_ShouldReturnCreated()
    {
        var request = new CreateWorkstationDTO("Workstation A", "Main workstation for engine repairs");

        var response = await Client.PostAsJsonAsync("/api/workstations", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<WorkstationResponseDTO>();
        result.Should().NotBeNull();
        result!.Name.Should().Be("Workstation A");
        result.Description.Should().Be("Main workstation for engine repairs");
    }

    [Fact]
    public async Task CreateWorkstation_WithInvalidData_ShouldReturnBadRequest()
    {
        var request = new CreateWorkstationDTO("", "");

        var response = await Client.PostAsJsonAsync("/api/workstations", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateAndGetWorkstations_ShouldContainCreatedWorkstation()
    {
        var request = new CreateWorkstationDTO("Workstation B", "Secondary workstation");
        await Client.PostAsJsonAsync("/api/workstations", request);

        var response = await Client.GetAsync("/api/workstations?page=1&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<WorkstationListResponseDTO>();
        result.Should().NotBeNull();
        result!.TotalCount.Should().BeGreaterThan(0);
    }
}

