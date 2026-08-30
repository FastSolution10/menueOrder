namespace MenueOrder.Application.Features.Orders.Commands;

public record CartLineInput(Guid MenuItemId, int Quantity, List<Guid> SelectedModifierIds);
