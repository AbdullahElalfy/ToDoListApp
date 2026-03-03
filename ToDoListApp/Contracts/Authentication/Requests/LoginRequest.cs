namespace ToDoListApp.Contracts.Authentication.Requests
{
    public record LoginRequest
   (
        string Email,
        string Password
    );
}
