using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using ToDoListApp.Services;

namespace ToDoListApp.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController(IAuthService _authService) : ControllerBase
    {
        private readonly IAuthService authService = _authService;

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest loginRequest, CancellationToken cancellationToken)
        {

            var authResult = await _authService.GenerateTokenAsync(loginRequest.Email, loginRequest.Password, cancellationToken);

            return authResult is null ? Unauthorized(new
            {
                message = "بيانات الاعتماد غير صحيحة."
            })
                            : Ok(new
                            {
                                message = "تم تسجيل الدخول بنجاح.",
                                data = authResult
                            });

        }
    }
}
