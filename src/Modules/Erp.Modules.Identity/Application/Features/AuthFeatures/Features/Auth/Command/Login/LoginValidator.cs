using FluentValidation;

namespace Erp.Modules.Identity.Application.Features.AuthFeatures.Features.Auth.Command.Login;

public sealed class LoginValidator:AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        
    }
}