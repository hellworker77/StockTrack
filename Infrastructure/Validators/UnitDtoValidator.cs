using Application.Contracts.Data.Unit;
using Application.Repositories;
using Application.Repositories.Contracts;
using Domain.Entities;
using FluentValidation;

namespace Infrastructure.Validators;

public class UnitDtoValidator: AbstractValidator<UnitDto>
{
    public UnitDtoValidator(INameExceptRepository<Unit> repository)
    {
        RuleFor(x => x.Name)
            .NotNull()
            .NotEmpty()
            .WithMessage("Наименование должно быть указано");
    }
}