using Application.Contracts.Data.Receipt;
using Application.Repositories;
using Application.Repositories.Contracts;
using Domain.Entities;
using FluentValidation;

namespace Infrastructure.Validators;

public class ReceiptCreateUpdateDtoValidator: AbstractValidator<ReceiptCreateUpdateDto>
{
    public ReceiptCreateUpdateDtoValidator()
    {
        RuleFor(x => x.Date)
            .NotNull()
            .WithMessage("Дата не указана");

        RuleFor(x => x.Name)
            .NotEmpty()
            .NotNull()
            .WithMessage("Номер накладной должен быть указан");
    }
}