namespace ToDoListApp.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> GenerateTokenAsync(string email, string password, CancellationToken cancellationToken = default);
    }
}
