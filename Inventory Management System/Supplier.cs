using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace Inventory_Management_System
{

    public interface ISupplier
    {
        public void DisplaySupplier();
    }

    internal class Supplier : ISupplier
    {
        private int SupplierId;
        private string SupplierName;
        private string ContactNumber;
        private List<InventoryItem> SuppliedItems;

        public Supplier() { SuppliedItems = new List<InventoryItem>(); }
        public Supplier(int SupplierId, string SupplierName, string ContactNumber)
        {
            this.SupplierI = SupplierId;
            this.SupplierN = SupplierName;
            this.ContactN = ContactNumber;
            this.SuppliedItems = new List<InventoryItem>();
        }

        public int SupplierI
        {
            get { return SupplierId; }
            set { if (value > 0) SupplierId = value; else throw new ArgumentException("Supplier ID must be greater than zero."); }
        }
        public string SupplierN
        {
            get { return SupplierName; }
            set { if (string.IsNullOrWhiteSpace(value)) SupplierName = "Supplier"; else SupplierName = value; }
        }
        public string ContactN
        {
            get { return ContactNumber; }
            set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Contact number cannot be empty."); else ContactNumber = value; }
        }
        public List<InventoryItem> SuppliedI
        {
            get { return SuppliedItems; }
        }

        public void AddSuppliedItem(InventoryItem item)
        {
            if (item == null) throw new ArgumentException("Item cannot be null.");
            if (SuppliedItems.Contains(item))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"'{item.ItemN}' is already associated with this supplier.");
                Console.ResetColor();
                return;
            }
            SuppliedItems.Add(item);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"'{item.ItemN}' associated with supplier '{SupplierN}'.");
            Console.ResetColor();
        }

        public void RemoveSuppliedItem(InventoryItem item)
        {
            if (!SuppliedItems.Contains(item))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"'{item.ItemN}' is not associated with this supplier.");
                Console.ResetColor();
                return;
            }
            SuppliedItems.Remove(item);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"'{item.ItemN}' removed from supplier '{SupplierN}'.");
            Console.ResetColor();
        }

        public virtual void DisplaySupplier()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("[SUPPLIER] ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write(SupplierN);
            Console.ResetColor();
            Console.WriteLine($", ID: {SupplierI}, Contact: {ContactN}");

            if (SuppliedItems.Count == 0)
            {
                Console.Write("Supplied Items: ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("None");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Supplied Items:");
                Console.ResetColor();
                foreach (InventoryItem item in SuppliedItems)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("  - ");
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine($"[{item.ItemI}] {item.ItemN}");
                    Console.ResetColor();
                }
            }
            Console.WriteLine("=========================");
        }
    }
}




