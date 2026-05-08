using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace Inventory_Management_System
{

    public interface INonPerishableItem
    {


    }
    internal class NonPerishableItem : InventoryItem, INonPerishableItem
    {


    }
}
