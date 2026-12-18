using FluentValidation;
using TransitSystem.Core.Constants;
using TransitSystem.Core.Dtos;

namespace TransitSystem.Api.Validators;

public class CreateStopRequestValidator : AbstractValidator<CreateStopRequest>
{
    public CreateStopRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(FieldLengths.StopCode).WithName("Durak kodu");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLengths.Name).WithName("Durak adı");
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90).WithName("Enlem");
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).WithName("Boylam");
    }
}

public class UpdateStopRequestValidator : AbstractValidator<UpdateStopRequest>
{
    public UpdateStopRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(FieldLengths.StopCode).WithName("Durak kodu");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLengths.Name).WithName("Durak adı");
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90).WithName("Enlem");
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).WithName("Boylam");
    }
}

public class AddRouteStopRequestValidator : AbstractValidator<AddRouteStopRequest>
{
    public AddRouteStopRequestValidator()
    {
        RuleFor(x => x.StopId).GreaterThan(0).WithName("Durak");
        RuleFor(x => x.SequenceNo).GreaterThanOrEqualTo(1).When(x => x.SequenceNo.HasValue).WithName("Sıra numarası");
    }
}
