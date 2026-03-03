using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ToDoListApp.Authentication;
using ToDoListApp.Entites;


public class JwtProvider : IJwtProvider
{
    public (string token, int expiresIn) GenerateToken(ApplictionUser user)
    {
        Claim[] claims = [
            new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Email, user.Email!),
                new(JwtRegisteredClaimNames.GivenName, user.FirstName),
                new(JwtRegisteredClaimNames.FamilyName, user.LastName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ];

        var symmetricSecurityKey = new SymmetricSecurityKey(
           Encoding.UTF8.GetBytes("ZKiD0XVVnKJlNZSyHvVXWNtk9G0hXEku")
            );

        var signingCredentials = new SigningCredentials(
            symmetricSecurityKey,
            SecurityAlgorithms.HmacSha256
        );

        var expireIn = 30;

        var token = new JwtSecurityToken(
              issuer: "ToDoListApp",
              audience: "ToDoListApp",
              claims: claims,
              expires: DateTime.UtcNow.AddMinutes(expireIn),
              signingCredentials: signingCredentials
          );

        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenString = tokenHandler.WriteToken(token);

        return (token: tokenString, expiresIn: expireIn * 60);
    }
}
