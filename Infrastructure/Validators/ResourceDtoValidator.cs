using Application.Contracts.Data.Resource;
using Application.Repositories;
using Application.Repositories.Contracts;
using Domain.Entities;
using FluentValidation;

namespace Infrastructure.Validators;

public class ResourceDtoValidator: AbstractValidator<ResourceDto>
{
    public ResourceDtoValidator(INameExceptRepository<Resource> repository)
    {
        RuleFor(x => x.Name)
            .NotNull()
            .NotEmpty()
            .WithMessage("Наименование должно быть указано");
    }
}