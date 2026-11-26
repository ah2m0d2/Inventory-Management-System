using System;
using System.Buffers.Text;
using System.ComponentModel;
using System.Reflection;
using System.Reflection.Metadata;
using static System.Formats.Asn1.AsnWriter;
using static System.Net.Mime.MediaTypeNames;
using System.IO;
using System.Net.Security;
using System.ComponentModel.Design;
using System.Xml.Serialization;
using System.Diagnostics; 
// This is a student projectw

// Mandatory Requirements
// Must apply OOP principles: 
// Classes and Objects
// Inheritance
// Encapsulation
// Polymorphism
// Abstraction
// Generics
// The project must use files to store and retrieve data(e.g., .txt, .csv, or .json). 
// Must include exception handling(not limited to I/O exceptions). 
// Handle invalid user input
// Handle logical errors(e.g., division by zero, missing records)
// Handle file read/write exceptions
// Code should be modular, readable, and well-commented.
// A simple text-based or GUI-based(bonus) interface is acceptable

//The system supports adding, updating, and removing inventory items while tracking incoming and outgoing stock movements.


namespace Inventory_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Inventory Management System V1.0";
            List<InventoryItem> inventory = new List<InventoryItem>();
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "inventory.csv"); //دي هتروح وتعمل ملف الانفينتوري في المكان المخصص ليها
            LoadFromFile(inventory, filePath); //دي متعرفه تحت
            List<Supplier> suppliers = new List<Supplier>();
            string supplierFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "suppliers.csv");
            LoadSuppliersFromFile(suppliers, inventory, supplierFilePath);
            List<Transaction> transactions = new List<Transaction>();
            Console.WriteLine("------");
            Console.WriteLine("");

            //==================================================
            //transactions

            static bool RecordTransaction(List<Transaction> transactions, List<InventoryItem> inventory)
            {
                try
                {
                    Console.Write("Transaction ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Enter Item ID: ");
                    int itemId = int.Parse(Console.ReadLine());
                    InventoryItem item = null;

                    foreach (InventoryItem i in inventory)
                    {
                        if (i.ItemI == itemId) { item = i; break; }
                    }

                    if (item == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;                        
                        Console.WriteLine("Item not found.");
                        Console.ResetColor();
                        return false;
                    }

                    Console.WriteLine("Transaction Type: 1 = IN, 2 = OUT");
                    Console.Write("@: ");
                    int typeChoice = int.Parse(Console.ReadLine());
                    if (typeChoice != 1 && typeChoice != 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid type. Please enter 1 or 2.");
                        Console.ResetColor();
                        return false;
                    }
                    TransactionType type = typeChoice == 1 ? TransactionType.IN : TransactionType.OUT;

                    Console.Write("Quantity: ");
                    int qty = int.Parse(Console.ReadLine());

                    Console.Write("Performed By: ");
                    string performedBy = Console.ReadLine();

                    Transaction t = new Transaction(id, item, type, qty, performedBy);
                    t.Execute();
                    transactions.Add(t);
                    return true;
                }
                catch (FormatException)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter numbers only where required.");
                    Console.ResetColor();
                    return false;
                }
                catch (ArgumentException ex)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Invalid value: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
            }

            static void ShowTransactionHistory()
            {
                Transaction.LoadFromFile(new List<Transaction>());
            }


            //==================================================
            //كل حاجه خاصة بالسبلاي
            static bool RegisterSupplier(List<Supplier> suppliers)
            {
                try
                {
                    Console.WriteLine("");
                    Console.Write("Supplier ID: ");
                    int id = int.Parse(Console.ReadLine());

                    foreach (Supplier s in suppliers)
                    {
                        if (s.SupplierI == id)
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"Supplier with ID '{id}' already exists.");
                            Console.WriteLine();
                            Console.ResetColor();
                            return false;
                        }
                    }

                    Console.WriteLine("");
                    Console.Write("Supplier Name: ");
                    string name = Console.ReadLine();
                    Console.WriteLine("");
                    Console.Write("Contact Number: ");
                    string contact = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(contact))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Contact number cannot be empty.");
                        Console.ResetColor();
                        return false;
                    }

                    suppliers.Add(new Supplier(id, name, contact));
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Supplier registered.");
                    Console.ResetColor();
                    return true;
                }
                catch (FormatException)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter numbers only where required.");
                    Console.ResetColor();
                    return false;
                }
                catch (ArgumentException ex)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Invalid value: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
            }

            static bool AssignItemToSupplier(List<Supplier> suppliers, List<InventoryItem> inventory)
            {
                try
                {
                    Console.Write("Enter Supplier ID: ");
                    int supplierId = int.Parse(Console.ReadLine());
                    Supplier supplier = null;

                    foreach (Supplier s in suppliers)
                    {
                        if (s.SupplierI == supplierId)
                        {
                            supplier = s;
                            break;
                        }
                    }

                    if (supplier == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Supplier not found.");
                        Console.ResetColor();
                        return false;
                    }

                    Console.Write("Enter Item ID to assign: ");
                    int itemId = int.Parse(Console.ReadLine());
                    InventoryItem item = null;

                    foreach (InventoryItem i in inventory)
                    {
                        if (i.ItemI == itemId)
                        {
                            item = i;
                            break;
                        }
                    }

                    if (item == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found.");
                        Console.ResetColor();
                        return false;
                    }

                    supplier.AddSuppliedItem(item);
                    return true;
                }
                catch (FormatException)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter numbers only.");
                    Console.ResetColor();
                    return false;
                }
                catch (ArgumentException ex)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Invalid value: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
            }

            static void ShowAllSuppliers(List<Supplier> suppliers)
            {
                if (suppliers.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("No suppliers registered.");
                    Console.ResetColor();
                    return;
                }

                foreach (Supplier s in suppliers)
                {
                    s.DisplaySupplier();
                }
            }

            static void SaveSuppliersToFile(List<Supplier> suppliers, List<InventoryItem> inventory, string filePath)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(filePath))
                    {
                        foreach (Supplier s in suppliers)
                        {
                            string suppliedIds = string.Join(";", s.SuppliedI.ConvertAll(item => item.ItemI.ToString()));
                            writer.WriteLine($"{s.SupplierI},{s.SupplierN},{s.ContactN},{suppliedIds}");
                        }
                    }
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Clear();
                    Console.WriteLine("Suppliers saved.");
                    Console.ResetColor();
                }
                catch (UnauthorizedAccessException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: No permission to write to the file.");
                    Console.ResetColor();
                }
                catch (DirectoryNotFoundException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: File path not found.");
                    Console.ResetColor();
                }
                catch (IOException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: Could not save suppliers. {ex.Message}");
                    Console.ResetColor();
                }
            }

            static void LoadSuppliersFromFile(List<Supplier> suppliers, List<InventoryItem> inventory, string filePath)
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("No saved suppliers found.");
                    Console.WriteLine("");
                    return;
                }
                foreach (string line in File.ReadAllLines(filePath))
                {
                    string[] parts = line.Split(',');
                    try
                    {
                        Supplier s = new Supplier(int.Parse(parts[0]), parts[1], parts[2]);
                        if (parts.Length > 3 && !string.IsNullOrWhiteSpace(parts[3]))
                        {
                            foreach (string idStr in parts[3].Split(';'))
                            {
                                int itemId = int.Parse(idStr);
                                foreach (InventoryItem item in inventory)
                                {
                                    if (item.ItemI == itemId)
                                    {
                                        s.SuppliedI.Add(item); 
                                        break;
                                    }
                                }
                            }
                        }
                        suppliers.Add(s);
                    }
                    catch (Exception)
                    {
                        Console.WriteLine($"Skipped corrupted line: {line}");
                    }
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Suppliers loaded.");
                Console.ResetColor();
            }


            //==================================================

            static bool RegisterItem(List<InventoryItem> inventory)
            {
                int type;
                while (true)
                {
                    Console.Write("Item type: 1 = Non-Perishable, 2 = Perishable");
                    Console.WriteLine(" | 3. Go back");
                    try
                    {
                        Console.WriteLine("");
                        Console.Write("@: ");
                        type = int.Parse(Console.ReadLine());

                        if (type == 1 || type == 2) break;
                        
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Invalid choice. Please enter one of the choices below");
                        }
                           
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid choice. Please enter 1 or 2");
                    }
                }

                try
                {
                    Console.WriteLine("");
                    Console.Write("Item ID: ");
                    int id = int.Parse(Console.ReadLine());
                    foreach (InventoryItem i in inventory)
                    {
                        if (i.ItemI == id)
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"Item with ID '{id}' already exists.");
                            Console.WriteLine("");
                            Console.ResetColor();
                            return false;
                        }
                    }
                    Console.WriteLine("");
                    Console.Write("Item Name: ");
                    string name = Console.ReadLine();
                    Console.WriteLine("");
                    Console.Write("Quantity: ");
                    int qty = int.Parse(Console.ReadLine());
                    Console.WriteLine("");
                    Console.Write("Unit Price: ");
                    decimal price = decimal.Parse(Console.ReadLine());
                    Console.WriteLine("");
                    Console.Write("Reorder Level: ");
                    int reorder = int.Parse(Console.ReadLine());

                    if (type == 2)
                    {
                        Console.Write("Expiry Date (yyyy-mm-dd): ");
                        try
                        {
                            DateTime expiry = DateTime.Parse(Console.ReadLine());
                            inventory.Add(new PerishableItem(id, name, qty, price, reorder, expiry));
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Invalid date format. Please use yyyy-mm-dd (ex: 2026-12-31).");
                            return false;
                        }
              
                    }
                    else if (type == 3)
                    {
                        Console.Clear(); return false;
                    }
                    else
                    {
                        inventory.Add(new NonPerishableItem(id, name, qty, price, reorder));
                    }
                    return true;
                }
                catch (FormatException)
                {
                    Console.Clear();
                    Console.WriteLine("Invalid input. Please enter numbers only where required.");
                    return false;
                }
                catch (ArgumentException ex)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Invalid value: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
            }

            //==================================================
           
            static void SaveToFile(List<InventoryItem> inventory, string filePath)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(filePath))
                    {
                        foreach (InventoryItem item in inventory)
                        {
                            if (item is PerishableItem p)
                                writer.WriteLine($"P,{p.ItemI},{p.ItemN},{p.QuantityInS},{p.UnitP},{p.ReorderL},{p.ExpiryD}");
                            else
                                writer.WriteLine($"N,{item.ItemI},{item.ItemN},{item.QuantityInS},{item.UnitP},{item.ReorderL}");
                        }


                    }
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Clear();
                    Console.WriteLine("Inventory saved.");
                    Console.WriteLine("");
                    Console.ResetColor();

                }

                catch (UnauthorizedAccessException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: No permission to write to the file.");
                    Console.ResetColor();
                }

                catch (DirectoryNotFoundException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: File path not found.");
                    Console.ResetColor();
                }

                catch (IOException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: Could not save inventory. {ex.Message}");
                    Console.ResetColor();
                }
            }


            static void LoadFromFile(List<InventoryItem> inventory, string filePath)
            {
                if (!File.Exists(filePath)) 
                {
                    Console.WriteLine("No saved inventory found.");
                    return;
                }
                foreach (string line in File.ReadAllLines(filePath))
                {
                    string[] parts = line.Split(',');
                    try
                    {
                        if (parts[0] == "P")
                            inventory.Add(new PerishableItem(int.Parse(parts[1]), parts[2], int.Parse(parts[3]), decimal.Parse(parts[4]), int.Parse(parts[5]), DateTime.Parse(parts[6])));
                        else
                            inventory.Add(new NonPerishableItem(int.Parse(parts[1]), parts[2], int.Parse(parts[3]), decimal.Parse(parts[4]), int.Parse(parts[5])));
                    }
                    catch (Exception)
                    {
                        Console.WriteLine($"Skipped corrupted line: {line}");
                    }
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Inventory loaded.");
                Console.ResetColor();

            }

            //==================================================

            static void ShowAll(List<InventoryItem> inventory)
            {
                foreach (var item in inventory)
                {
                    item.CheckReorderStatus();
                    item.Display();
                    Console.WriteLine("=========================");
                }
            }
            static void ShowLowStock(List<InventoryItem> inventory)
            {
                bool found = false;

                foreach (InventoryItem item in inventory)
                {
                    if (item.QuantityInS < item.ReorderL)
                    {
                        item.CheckReorderStatus();
                        item.Display();
                        Console.WriteLine("=========================");
                        found = true;
                    }
                }

                if (!found)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("No low-stock items found.");
                    Console.ResetColor();
                }
            }

            static bool UpdateStock(List<InventoryItem> inventory)
            {
                Console.Write("Enter Item ID to update: ");
                try
                {
                    int id = int.Parse(Console.ReadLine());
                    InventoryItem item = null;

                    foreach (InventoryItem i in inventory)
                    {
                        if (i.ItemI == id)
                        {
                            item = i;
                            break;
                        }
                    }

                    if (item == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found.");
                        Console.ResetColor();
                        return false;
                    }

                    Console.WriteLine($"Current quantity for '{item.ItemN}': {item.QuantityInS}");
                    Console.Write("Enter new quantity: ");
                    int newQty = int.Parse(Console.ReadLine());
                    item.QuantityInS = newQty;

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Quantity updated to {item.QuantityInS}.");
                    Console.ResetColor();
                    return true;
                }
                catch (FormatException)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter numbers only.");
                    Console.ResetColor();
                    return false;
                }
                catch (ArgumentException ex)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Invalid value: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
            }

            static void RemoveItem(List<InventoryItem> inventory)
            {
                Console.Write("Enter Item ID to remove: ");
                try
                {
                    int id = int.Parse(Console.ReadLine());
                    InventoryItem item = null;

                    foreach (InventoryItem i in inventory)
                    {
                        if (i.ItemI == id)
                        {
                            item = i;
                            break;
                        }
                    }

                    if (item == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found.");
                        Console.ResetColor();
                        return;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Are you sure you want to remove '{item.ItemN}'? Y/N");
                    Console.ResetColor();
                    Console.Write("@: ");
                    string confirm = Console.ReadLine();

                    if (string.Equals(confirm, "y", StringComparison.OrdinalIgnoreCase))
                    {
                        inventory.Remove(item);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"'{item.ItemN}' has been removed.");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Item was not removed.");
                        Console.ResetColor();
                    }
                }
                catch (FormatException)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter a number.");
                    Console.ResetColor();
                }
            }


            //==================================================

            while (true)
            {
                Console.WriteLine("1. Show All Items");
                Console.WriteLine("2. Add New Item");
                Console.WriteLine("3. Save to File");
                Console.WriteLine("4. Update Stock");
                Console.WriteLine("5. Remove Item");
                Console.WriteLine("6. Show Low or Obsolete Stock");
                Console.WriteLine("7. Suppliers");
                Console.WriteLine("8. Transactions");
                Console.WriteLine("9. Help");
                Console.WriteLine("10. Reset Menu");
                Console.WriteLine("11. Exit");
                Console.WriteLine("");
                Console.Write("@: ");
                string choice = Console.ReadLine();


                if (choice == "1")
                {
                    Console.Clear(); ShowAll(inventory);
                    while (true) //ضفت اللوب دي هنا عشان البريك تكسرها تطلع برا اللوب دي مش من البرنامج كله
                    {
                        Console.WriteLine("1. Go back");
                        Console.Write("@: ");
                        string input = Console.ReadLine();
                        if (input == "1") { Console.Clear(); break; }
                        else { Console.WriteLine("Invalid input, please try again."); }
                    }
                }
                else if (choice == "2")
                {
                    Console.Clear();
                    bool registered = RegisterItem(inventory);
                    if (registered) SaveToFile(inventory, filePath);
                }
                else if (choice == "3") { SaveToFile(inventory, filePath); } // دي بتتنادى عادي لما منتج جديد بيتم تسجيله ويعتبر ملهاش لازمة ك اوبشن بس هسيبها وخلاص
                else if (choice == "4")
                {
                    Console.Clear();
                    bool updated = UpdateStock(inventory);
                    if (updated) SaveToFile(inventory, filePath);
                }
                else if (choice == "5") { Console.Clear(); RemoveItem(inventory); SaveToFile(inventory, filePath); }
                else if (choice == "6")
                {
                    Console.Clear();
                    ShowLowStock(inventory);
                    while (true)
                    {
                        Console.WriteLine("1. Go back");
                        Console.Write("@: ");
                        string input = Console.ReadLine();
                        if (input == "1") { Console.Clear(); break; }
                        else { Console.WriteLine("Invalid input, please try again."); }
                    }
                }
                else if (choice == "7")
                {
                    Console.Clear();
                    while (true)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-- Suppliers --");
                        Console.ResetColor();
                        Console.WriteLine("");
                        Console.WriteLine("1. Show All Suppliers");
                        Console.WriteLine("2. Register Supplier");
                        Console.WriteLine("3. Assign Item to Supplier");
                        Console.WriteLine("4. Go back");
                        Console.WriteLine("");
                        Console.Write("@: ");
                        string supplierChoice = Console.ReadLine();

                        if (supplierChoice == "1")
                        {
                            Console.Clear();
                            ShowAllSuppliers(suppliers);
                            Console.WriteLine("");
                        }
                        else if (supplierChoice == "2")
                        {
                            Console.Clear();
                            bool registered = RegisterSupplier(suppliers);
                            if (registered) SaveSuppliersToFile(suppliers, inventory, supplierFilePath);
                        }
                        else if (supplierChoice == "3")
                        {
                            Console.Clear();
                            bool assigned = AssignItemToSupplier(suppliers, inventory);
                            if (assigned) SaveSuppliersToFile(suppliers, inventory, supplierFilePath);
                        }
                        else if (supplierChoice == "4") { Console.Clear(); break; }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine($"'{supplierChoice}' is not recognized, please try again.");
                            Console.WriteLine("");
                        }
                    }
                }

                else if (choice == "8")
                {
                    Console.Clear();
                    while (true)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-- Transactions --");
                        Console.ResetColor();
                        Console.WriteLine("");
                        Console.WriteLine("1. Record Transaction");
                        Console.WriteLine("2. View Transaction History");
                        Console.WriteLine("3. Go back");
                        Console.WriteLine("");
                        Console.Write("@: ");
                        string transChoice = Console.ReadLine();
                        try
                        {
                            if (transChoice == "1")
                            {
                                Console.Clear();
                                bool recorded = RecordTransaction(transactions, inventory);
                                if (recorded) SaveToFile(inventory, filePath);

                            }
                            else if (transChoice == "2")
                            {
                                Console.Clear();
                                ShowTransactionHistory();
                                Console.WriteLine("");
                            }
                            else if (transChoice == "3") { Console.Clear(); break; }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine($"'{transChoice}' is not recognized, please try again.");
                                Console.WriteLine("");
                            }
                        }
                        catch (UnauthorizedAccessException)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error: No permission to write to file.");
                            Console.ResetColor();
                        }
                        catch (DirectoryNotFoundException)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Error: File path not found.");
                            Console.ResetColor();
                        }
                        catch (IOException ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"Error: Could not save transaction. {ex.Message}");
                            Console.ResetColor();
                        }
                    }
                }
                

                else if (choice == "9")
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine("\u00A9 Team Structify - 2026");
                    Console.ResetColor();
                    Console.WriteLine("Inventory Management System V1.0");
                    Console.WriteLine("");
                    Console.WriteLine("=========================");
                    Console.WriteLine("");
                    Console.Write($"# For more control over specific items in the inventory, you can edit the values manually at {filePath},");
                    Console.Write(" or type @: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("openinv");
                    Console.ResetColor();
                    Console.WriteLine(" in the command line to open file automatically.");
                    Console.WriteLine("");
                    Console.Write("# If a specific item name was not written into the console while registring, it will simply show as '");
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.Write("Item");
                    Console.ResetColor();
                    Console.Write("'");
                    Console.WriteLine(" in the 'Show All Items' screen");
                    Console.WriteLine("");
                    Console.WriteLine("=========================");
                    Console.WriteLine("");
                }
                else if (choice == "10")
                {
                    Console.Clear();
                    while (true)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("-- Reset --");
                        Console.WriteLine("");
                        Console.ResetColor();
                        Console.WriteLine("1. Reset Inventory");
                        Console.WriteLine("2. Reset Suppliers");
                        Console.WriteLine("3. Reset Transactions");
                        Console.WriteLine("4. Reset All");
                        Console.WriteLine("5. Go back");
                        Console.WriteLine("");
                        Console.Write("@: ");
                        string resetChoice = Console.ReadLine();

                        if (resetChoice == "1")
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Reset inventory, are you sure? Y/N");
                            Console.ResetColor();
                            Console.Write("@: ");
                            if (string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase))
                            {
                                inventory.Clear();
                                if (File.Exists(filePath)) File.Delete(filePath);
                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Inventory reset.");
                                Console.ResetColor();
                            }
                            else { Console.Clear(); Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Inventory was not reset."); Console.ResetColor(); }
                        }
                        else if (resetChoice == "2")
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Reset suppliers, are you sure? Y/N");
                            Console.ResetColor();
                            Console.Write("@: ");
                            if (string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase))
                            {
                                suppliers.Clear();
                                if (File.Exists(supplierFilePath)) File.Delete(supplierFilePath);
                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Suppliers reset.");
                                Console.ResetColor();
                            }
                            else { Console.Clear(); Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Suppliers were not reset."); Console.ResetColor(); }
                        }
                        else if (resetChoice == "3")
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Reset transactions, are you sure? Y/N");
                            Console.ResetColor();
                            Console.Write("@: ");
                            string transFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "transactions.csv");
                            if (string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase))
                            {
                                transactions.Clear();
                                if (File.Exists(transFilePath)) File.Delete(transFilePath);
                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Transactions reset.");
                                Console.ResetColor();
                            }
                            else { Console.Clear(); Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Transactions were not reset."); Console.ResetColor(); }
                        }
                        else if (resetChoice == "4")
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Reset everything, are you sure? Y/N");
                            Console.ResetColor();
                            Console.Write("@: ");
                            string transFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "transactions.csv");
                            if (string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase))
                            {
                                inventory.Clear();
                                suppliers.Clear();
                                transactions.Clear();
                                if (File.Exists(filePath)) File.Delete(filePath);
                                if (File.Exists(supplierFilePath)) File.Delete(supplierFilePath);
                                if (File.Exists(transFilePath)) File.Delete(transFilePath);
                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Everything reset.");
                                Console.ResetColor();
                            }
                            else { Console.Clear(); Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Nothing was reset."); Console.ResetColor(); }
                        }
                        else if (resetChoice == "5") { Console.Clear(); break; }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine($"'{resetChoice}' is not recognized, please try again.");
                            Console.WriteLine("");
                        }
                    }
                }
                else if (choice == "11") break;
                else if (choice == "openinv")
                {
                    if (File.Exists(filePath))
                    {
                        try
                        {
                            Process.Start(new ProcessStartInfo("notepad.exe", filePath) { UseShellExecute = true });
                            Console.Clear();
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("Can not open file");
                        }
                    }

                    else
                    {
                        Console.Clear();
                        Console.WriteLine("No inventory file found. Save or register a new item first.");
                    }
                }


                else
                {
                    Console.Clear();
                    Console.WriteLine($"'{choice}' is not recognized as a command or an option, please try again.");
                    Console.WriteLine("");
                    Console.WriteLine("========");
                    Console.WriteLine("");
                }
                    

            }
        }
        
    }
}
