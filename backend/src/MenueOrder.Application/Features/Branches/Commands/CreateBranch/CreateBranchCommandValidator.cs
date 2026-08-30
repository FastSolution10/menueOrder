using FluentValidation;

namespace MenueOrder.Application.Features.Branches.Commands.CreateBranch;

public class CreateBranchCommandValidator : AbstractValidator<CreateBranchCommand>
{
    public CreateBranchCommandValidator()
    {
        RuleFor(x => x.RestaurantId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(500);
        RuleFor(x => x.City).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90).When(x => x.Latitude.HasValue);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).When(x => x.Longitude.HasValue);
        RuleFor(x => x.GeofenceRadiusMeters).GreaterThanOrEqualTo(10);
        RuleFor(x => x.TaxRatePercent).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ServiceChargePercent).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CurrencyOverride).Length(3).Matches("^[A-Za-z]{3}$").When(x => !string.IsNullOrEmpty(x.CurrencyOverride));
    }
}
