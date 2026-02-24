using DotNet_23010101289.Dtos;
using FluentValidation;

namespace DotNet_23010101289.Validators
{
    public class CreateTicketDTOValidator: AbstractValidator<CreateTicketDTO>
    {
        public CreateTicketDTOValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.")
                .MinimumLength(5).WithMessage("Title must be at least 5 charators long.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required.")
                .MinimumLength(10).WithMessage("Description must be at least 10 charators long.");
        }
    }
}