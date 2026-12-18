using FluentValidation;
using TransitSystem.Core.Constants;
using TransitSystem.Core.Dtos;

namespace TransitSystem.Api.Validators;

public class CreateRouteRequestValidator : AbstractValidator<CreateRouteRequest>
{
    public CreateRouteRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(FieldLengths.RouteCode).WithName("Hat kodu");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLengths.Name).WithName("Hat adı");
        RuleFor(x => x.Color).Matches(ValidationRules.HexColor).When(x => x.Color is not null)
            .WithMessage("Renk #1976d2 biçiminde olmalı.");
        RuleFor(x => x.OutboundName).NotEmpty().MaximumLength(FieldLengths.Name).WithName("Gidiş yönü adı");
        RuleFor(x => x.ReturnName).NotEmpty().MaximumLength(FieldLengths.Name).WithName("Dönüş yönü adı");
    }
}

public class UpdateRouteRequestValidator : AbstractValidator<UpdateRouteRequest>
{
    public UpdateRouteRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(FieldLengths.RouteCode).WithName("Hat kodu");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLengths.Name).WithName("Hat adı");
        RuleFor(x => x.Color).Matches(ValidationRules.HexColor).When(x => x.Color is not null)
            .WithMessage("Renk #1976d2 biçiminde olmalı.");
    }
}
