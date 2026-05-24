using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace Inventory_Management_System
{

   
    internal class PerishableItem : InventoryItem
    {
        private DateTime ExpiryDate;
        public DateTime ExpiryD
        {
            get { return ExpiryDate; }
        }
        public PerishableItem(int ItemId, string ItemName, int QuantityInStock, decimal UnitPrice, int ReorderLevel, DateTime ExpiryDate)
       : base(ItemId, ItemName, QuantityInStock, UnitPrice, ReorderLevel)
        {
            this.ExpiryDate = ExpiryDate;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Expiry Date: {ExpiryDate.ToShortDateString()}");
        }
        public override void CheckReorderStatus()
        {
            bool lowStock = QuantityInS < ReorderL;
            bool nearExpiry = ExpiryDate <= DateTime.Now.AddDays(7); // دا بيحدد عدد الأيام اللي لو تاريخ الصلاحية نزل تحتها ساعتها هيظهر تحذير على الكونسول
            if (lowStock && nearExpiry)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("[PERISHABLE ITEM] ");
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write(ItemN);
                Console.ResetColor();
                Console.Write(": ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"RESTOCK - Low stock and near or past expiry! In stock: {QuantityInS}, Reorder Level: {ReorderL}, Expiry date: {ExpiryDate.ToShortDateString()}");
                Console.ResetColor();
            }
            else if (lowStock)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("[PERISHABLE ITEM] ");
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write(ItemN);
                Console.ResetColor();
                Console.Write(": ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"RESTOCK - Low stock: {QuantityInS}, Reorder Level: {ReorderL}");
                Console.ResetColor();
            }
            else if (nearExpiry)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("[PERISHABLE ITEM] ");
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write(ItemN);
                Console.ResetColor();
                Console.Write(": ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"RESTOCK - near or past expiry: {ExpiryDate.ToShortDateString()}, In stock: {QuantityInS}, Reorder Level: {ReorderL}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor= ConsoleColor.DarkGray;
                Console.Write("[PERISHABLE ITEM] ");
                Console.ForegroundColor = ConsoleColor.DarkCyan; 
                Console.Write(ItemN);
                Console.ResetColor();
                Console.Write(": ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Status OK");
                Console.ResetColor();
            }
        }
    }
}
