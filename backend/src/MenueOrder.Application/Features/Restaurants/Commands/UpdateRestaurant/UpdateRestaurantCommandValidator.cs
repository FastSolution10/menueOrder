using FluentValidation;

namespace MenueOrder.Application.Features.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandValidator : AbstractValidator<UpdateRestaurantCommand>
{
    public UpdateRestaurantCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.LegalName).MaximumLength(200);
        RuleFor(x => x.LogoUrl).MaximumLength(2048);
        RuleFor(x => x.DefaultCurrency).NotEmpty().Length(3).Matches("^[A-Za-z]{3}$");
    }
}
