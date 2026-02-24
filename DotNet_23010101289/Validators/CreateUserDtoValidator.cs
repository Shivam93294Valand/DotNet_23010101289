using DotNet_23010101289.Dtos;
using FluentValidation;

namespace DotNet_23010101289.Validators
{
    public class CreateUserDtoValidator: AbstractValidator<CreateUserDTO>
    {
        public CreateUserDtoValidator(){ 
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
        }
    }
}