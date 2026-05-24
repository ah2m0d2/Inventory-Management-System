using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace Inventory_Management_System
{

   
    internal class NonPerishableItem : InventoryItem
    {

        public NonPerishableItem(int ItemId, string ItemName, int QuantityInStock, decimal UnitPrice, int ReorderLevel)
        : base(ItemId, ItemName, QuantityInStock, UnitPrice, ReorderLevel)
        { 
        
        }

        public override void CheckReorderStatus()
        {
            bool lowStock = QuantityInS < ReorderL;
            if (lowStock)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("[NON-PERISHABLE ITEM] ");
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write(ItemN);
                Console.ResetColor();
                Console.Write(": ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"RESTOCK - Low stock: {QuantityInS}, Reorder Level: {ReorderL}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("[NON-PERISHABLE ITEM] ");
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write(ItemN);
                Console.ResetColor();
                Console.Write(": ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Status OK");
                Console.ResetColor();
            }
            //Console.WriteLine($"[NON-PERISHABLE ITEM] {ItemN}: RESTOCK - Low stock: {QuantityInS}, Reorder Level: {ReorderL}");
            
           
        }
    }
}
