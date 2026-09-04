namespace BizERP.Domain.Enums;
public enum SalesOrderStatus { Draft, Confirmed, Processing, Completed, Cancelled }
public enum PurchaseOrderStatus { Draft, Submitted, Approved, Received, Cancelled }
public enum InventoryTransactionType { Purchase, Sale, Adjustment, Return, TransferIn, TransferOut }
