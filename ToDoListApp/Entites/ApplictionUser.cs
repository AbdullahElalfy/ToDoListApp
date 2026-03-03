using Microsoft.AspNetCore.Identity;

namespace ToDoListApp.Entites
{
    public sealed class ApplictionUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
