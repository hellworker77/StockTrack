using Application.Contracts.Data.Shipment;
using Application.Repositories;
using Application.Repositories.Contracts;
using Domain.Entities;
using FluentValidation;

namespace Infrastructure.Validators;

public class ShipmentCreateUpdateDtoValidator: AbstractValidator<ShipmentCreateUpdateDto>
{
    public ShipmentCreateUpdateDtoValidator()
    {
        RuleFor(x => x.Date)
            .NotNull()
            .WithMessage("Дата не указана");

        RuleFor(x => x.Name)
            .NotEmpty()
            .NotNull()
            .WithMessage("Номер документа отгрузки должен быть указан");
        
        RuleFor(x => x.Resources)
            .NotNull()
            .Must(x => x.Any())
            .WithMessage("Ресурсы должы быть указаны");
    }
}