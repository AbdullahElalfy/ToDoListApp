using Microsoft.AspNetCore.Identity;
using ToDoListApp.Authentication;
using ToDoListApp.Entites;

namespace ToDoListApp.Services
{
    public class AuthService(UserManager<ApplictionUser> userManager, IJwtProvider jwtProvider) : IAuthService
    {
        private readonly UserManager<ApplictionUser> _userManager = userManager;
        private readonly IJwtProvider _jwtProvider = jwtProvider;

        public async Task<AuthResponse> GenerateTokenAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            // check user ?
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return null;

            // check password ?
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);

            if (!isPasswordValid)
                return null;

            // generate token ?
            var (token, expiresIn) = _jwtProvider.GenerateToken(user);


            // return response
            return new AuthResponse(
                Id: user.Id,
                Email: user.Email,
                FirstName: user.FirstName,
                LastName: user.LastName,
                Token: token,
                ExpiresIn: expiresIn
                );
        }
    }
}
