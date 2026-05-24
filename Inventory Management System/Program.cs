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
using System.Diagnostics; // دي عشان اضيف اوبشن يسمح لليوزر انه يفتح ملف الأنفنتوري من جوا البرنامج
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
            LoadFromFile(inventory, filePath);

           

            //==================================================


            static void RegisterItem(List<InventoryItem> inventory)
            {
                int type;
                while (true)
                {
                    Console.WriteLine("Item type: 1 = Non-Perishable, 2 = Perishable");
                    try
                    {
                        Console.WriteLine("");
                        Console.Write("@: ");
                        type = int.Parse(Console.ReadLine());
                        
                        if (type == 1 || type == 2) break;
                        Console.Clear();
                        Console.WriteLine("Invalid choice. Please enter 1 or 2");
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
                            Console.Clear();
                            Console.WriteLine("Invalid date format. Please use yyyy-mm-dd (ex: 2026-12-31).");
                            return;
                        }
              
                    }
                    else
                    {
                        inventory.Add(new NonPerishableItem(id, name, qty, price, reorder));
                    }                  
                }
                catch (FormatException)
                {
                    Console.Clear();
                    Console.WriteLine("Invalid input. Please enter numbers only where required.");
                }
            }

            //==================================================
           
            static void SaveToFile(List<InventoryItem> inventory, string filePath)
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
                Console.WriteLine("------");
                Console.WriteLine("");
                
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

            while (true)
            {
                Console.WriteLine("1. Show All Items");
                Console.WriteLine("2. Add New Item");
                Console.WriteLine("3. Save to File");
                Console.WriteLine("4. Help");
                Console.WriteLine("5. Reset Inventory");
                Console.WriteLine("6. Exit");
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
                else if (choice == "2") { Console.Clear(); RegisterItem(inventory); SaveToFile(inventory, filePath); }
                else if (choice == "3") { SaveToFile(inventory, filePath); } // دي بتتنادى عادي لما منتج جديد بيتم تسجيله ويعتبر ملهاش لازمة ك اوبشن بس هسيبها وخلاص
                else if (choice == "4")
                {
                    Console.Clear();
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
                else if (choice == "5")
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Inventory will reset, are you sure?");
                    Console.ResetColor();
                    Console.WriteLine("Y/N");
                    Console.Write("@: ");
                    string option = Console.ReadLine();
                    if (string.Equals (option, "y", StringComparison.OrdinalIgnoreCase))
                    {
                        inventory.Clear();
                        if (File.Exists(filePath))
                            File.Delete(filePath);
                        Console.Clear();
                        Console.ForegroundColor= ConsoleColor.Red;
                        Console.WriteLine("Inventory reset");
                        Console.ResetColor();
                    }


                    else
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Inventory was not reset");
                        Console.ResetColor();
                    }
                    
                }
                else if (choice == "6") break;
                else if (choice == "openinv")
                {
                    if (File.Exists(filePath))
                    {
                        try
                        {
                            Process.Start(new ProcessStartInfo("notepad.exe", filePath) { UseShellExecute = true });
                            Console.Clear();
                        }
                        catch(Exception)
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
