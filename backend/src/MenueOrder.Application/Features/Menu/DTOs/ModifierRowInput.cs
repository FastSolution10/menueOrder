namespace MenueOrder.Application.Features.Menu.DTOs;

/// <summary>One row in the Modifier Group Editor. Id is null for a brand-new row.</summary>
public record ModifierRowInput(Guid? Id, string Name, decimal PriceAdjustment, bool IsAvailable);
