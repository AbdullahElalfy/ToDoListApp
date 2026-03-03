
using FluentValidation;
using Microsoft.AspNetCore.Identity.Data;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{

    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("البريد الإلكتروني مطلوب.")
            .EmailAddress().WithMessage("البريد الإلكتروني غير صالح.");
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("كلمة المرور مطلوبة.")
            .MinimumLength(6).WithMessage("كلمة المرور يجب أن تكون على الأقل 6 أحرف.");
    }
}
