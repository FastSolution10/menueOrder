using MenueOrder.Application.Features.Menu.DTOs;
using MenueOrder.Domain.Enums;

namespace MenueOrder.Api.Contracts;

/// <summary>Payload for creating or renaming a menu category.</summary>
public record MenuCategoryRequest(string Name);

/// <summary>Payload for the category drag-to-reorder action.</summary>
public record ReorderMenuCategoriesRequest(List<Guid> OrderedCategoryIds);

/// <summary>Payload for the Item Editor's "Add Item" flow.</summary>
public record CreateMenuItemRequest(
    Guid CategoryId,
    string Name,
    string? Description,
    string? PhotoUrl,
    decimal Price,
    Guid? StationId,
    List<Guid> ModifierGroupIds);

/// <summary>Payload for the Item Editor's "Save" flow.</summary>
public record UpdateMenuItemRequest(
    Guid CategoryId,
    string Name,
    string? Description,
    string? PhotoUrl,
    decimal Price,
    MenuItemAvailability Availability,
    Guid? StationId,
    List<Guid> ModifierGroupIds);

/// <summary>Payload for the Modifier Group Editor's "Save" flow — Modifiers is the full, replace-style row list.</summary>
public record ModifierGroupRequest(
    string Name,
    ModifierSelectionType SelectionType,
    int MaxQuantity,
    List<ModifierRowInput> Modifiers);
