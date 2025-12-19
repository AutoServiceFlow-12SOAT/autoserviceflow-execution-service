namespace AutoServiceFlow.Execution.Api.Services;

public interface ICurrentUserService
{
    string? Cpf { get; }
    string? Username { get; }
    string? Role { get; }
    bool IsClient { get; }
    bool IsAdmin { get; }
    bool IsTechnician { get; }
}

