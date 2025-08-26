using Application.Contracts.Data.Client;
using Application.Repositories;
using Application.Repositories.Contracts;
using Domain.Entities;
using FluentValidation;

namespace Infrastructure.Validators;

public class ClientDtoValidator : AbstractValidator<ClientDto>
{
    public ClientDtoValidator(INameExceptRepository<Client> repository)
    {
        RuleFor(x => x.Name)
            .NotNull()
            .NotEmpty()
            .WithMessage("Наименование должно быть указано");
        
        RuleFor(x => x.Address)
            .NotNull()
            .NotEmpty()
            .WithMessage("Адресс должен быть указан");
    }
}