using MenueOrder.Domain.Enums;

namespace MenueOrder.Api.Contracts;

/// <summary>Payload for the "Generate Tables" dialog.</summary>
public record GenerateTablesRequest(int Count, int? StartingNumber);

/// <summary>Payload for the "Add Single Table" button.</summary>
public record CreateTableRequest(int? TableNumber);

/// <summary>Payload for a manual table status change (Set Maintenance / Set Available / Set Closed).</summary>
public record TableStatusRequest(TableStatus Status);
