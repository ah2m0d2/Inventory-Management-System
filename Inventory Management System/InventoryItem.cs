using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace Inventory_Management_System
{
    public interface IInventoryItem
    {
        public void Display();

    }
    internal abstract class InventoryItem : IInventoryItem
    {
        protected int ItemId;
        protected string ItemName;
        protected int QuantityInStock;
        protected decimal UnitPrice;
        protected int ReorderLevel;


        public InventoryItem() { }
        public InventoryItem(int ItemId, string ItemName, int QuantityInStock, decimal UnitPrice, int ReorderLevel)
        {
            //ItemI, ItemN etc.. are not practical in terms of naming, but I'll leave them like that for now 
            ItemI = ItemId;
            ItemN = ItemName;
            QuantityInS = QuantityInStock;
            UnitP = UnitPrice;
            ReorderL = ReorderLevel;
        }

       
        public int ItemI
        {
            get {  return ItemId; }
            set {  if (value > 0) ItemId = value; else { Console.WriteLine("Error in Item ID."); }}
        }

        public string ItemN
        {
            get { return ItemName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    ItemName = "Item";
                }
                else { ItemName = value; }
            }
        }

        public int QuantityInS
        {
            get { return QuantityInStock; }
            set { if (value >= 0) QuantityInStock = value; else { Console.WriteLine("Item quantity in stock is less than zero, error in records?"); } }
        }

        public decimal UnitP
        {
            get { return UnitPrice; }
            set { if (value > 0) UnitPrice = value; else { Console.WriteLine("Error in unit price."); } } //I think the validation here doesn't work, it just sets it to 0 if unit price is negative
        }

        public int ReorderL
        {
            get { return ReorderLevel; }
            set { ReorderLevel = value; }
        }

        public abstract void CheckReorderStatus();

        public virtual void Display()
        {
            Console.WriteLine($"Item ID: {ItemI}, Item name: {ItemN}, In stock: {QuantityInS}, Unit price: ${UnitP}");//هو هنا تقريبا ممكن اكتب الأسماء اللي من الفيلد عادي بس دا بيبوظ مبدأ الأبستراكشن والانكابسيوليشن
        }

    }
}
