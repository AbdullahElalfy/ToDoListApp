using ToDoListApp.Entites;

namespace ToDoListApp.Authentication
{
    public interface IJwtProvider
    {
        (string token, int expiresIn) GenerateToken(ApplictionUser user);
    }
}
