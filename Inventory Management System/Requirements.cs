



//The system must include a base class InventoryItem that contains general 
//attributes like (~ItemID, ~ItemName, ~QuantityInStock, ~UnitPrice, and 
//~ReorderLevel). ~This class should be inherited by specific item types such as 
//~PerishableItem and NonPerishableItem. Each subclass must override a 
//method named CheckReorderStatus() to determine whether the item needs 
//restocking, with different criteria for perishable and non-perishable items—
//demonstrating polymorphism. 
//A Supplier class must be implemented with attributes such as (SupplierID,
//Name, ContactNumber, and SuppliedItems). This class will be used to associate #####
//each inventory item with one or more suppliers. 
//Another key class is Transaction, which will record stock operations like 
//restocking and item dispatch. It should include fields like (TransactionID,
//InventoryItem, TransactionType[IN / OUT], Quantity, TransactionDate, and 
//PerformedBy). This class is responsible for updating stock levels and logging
//transaction history.

//The required system features include: adding new inventory items, updating
//stock quantities, removing outdated items, generating reorder alerts, listing all
//items with low stock, viewing item transaction history, and associating
//suppliers with inventory items.File handling should be used to persist data
//related to items, suppliers, and transactions.
