using FluentValidation;

namespace MenueOrder.Application.Features.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandValidator : AbstractValidator<CreateRestaurantCommand>
{
    public CreateRestaurantCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.LegalName).MaximumLength(200);
        RuleFor(x => x.LogoUrl).MaximumLength(2048);
        RuleFor(x => x.DefaultCurrency).NotEmpty().Length(3).Matches("^[A-Za-z]{3}$");
    }
}
