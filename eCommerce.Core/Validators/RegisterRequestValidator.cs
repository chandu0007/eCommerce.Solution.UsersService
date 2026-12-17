using eCommerce.Core.DTO;
using FluentValidation;
using System.Data;

namespace eCommerce.Core.Validators;
public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
	public RegisterRequestValidator()
	{
		RuleFor(temp => temp.Email).NotEmpty();
        RuleFor(temp => temp.Password).NotEmpty();
        RuleFor(temp => temp.PersonName).NotEmpty();
        RuleFor(temp => temp.Gender).NotEmpty();
    }
}
