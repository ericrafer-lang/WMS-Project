namespace WMS.Services;

public interface IInventoryService
{
    // The single choke point for every stock movement in the system.
    // Every controller that changes stock (Receiving, Shipping, manual
    // adjustments) should call this instead of touching Inventory directly,
    // so every movement is always logged in InventoryTransactions.
    Task RecordTransactionAsync(
        int productId,
        int locationId,
        string transactionType, // IN / OUT / ADJUST / TRANSFER
        int quantity,           // signed: positive for IN, negative for OUT
        string? referenceType,  // "PO", "SalesOrder", "Adjustment", etc.
        int? referenceId,
        int performedBy);
}
