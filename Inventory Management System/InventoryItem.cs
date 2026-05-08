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


    }
    internal class InventoryItem : IInventoryItem
    {
        private int ItemId;
        private string ItemName;
        private int QuantityInStock;
        private decimal UnitPrice;
        private int ReorderLevel;

    }
}
