using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.IO;
namespace Inventory_Management_System
{
    public interface ITransaction
    {
        public void Display();
    }

    public enum TransactionType
    {
        IN,
        OUT
    }

    internal class Transaction : ITransaction
    {
        private int TransactionID;
        private InventoryItem Item;
        private TransactionType Type;
        private int Quantity;
        private DateTime TransactionDate;
        private string PerformedBy;

        public Transaction() { }

        public Transaction(int TransactionID, InventoryItem Item, TransactionType Type, int Quantity, string PerformedBy)
        {
            this.TransID = TransactionID;
            this.TransItem = Item;
            this.TransType = Type;
            this.TransQty = Quantity;
            this.TransDate = DateTime.Now;
            this.TransBy = PerformedBy;
        }

        public int TransID
        {
            get { return TransactionID; }
            set { if (value > 0) TransactionID = value; else throw new ArgumentException("Transaction ID must be greater than zero."); }
        }
        public InventoryItem TransItem
        {
            get { return Item; }
            set { if (value != null) Item = value; else throw new ArgumentException("Item cannot be null."); }
        }
        public TransactionType TransType
        {
            get { return Type; }
            set { Type = value; }
        }
        public int TransQty
        {
            get { return Quantity; }
            set { if (value > 0) Quantity = value; else throw new ArgumentException("Quantity must be greater than zero."); }
        }
        public DateTime TransDate
        {
            get { return TransactionDate; }
            set { TransactionDate = value; }
        }
        public string TransBy
        {
            get { return PerformedBy; }
            set { if (!string.IsNullOrWhiteSpace(value)) PerformedBy = value; else throw new ArgumentException("PerformedBy cannot be empty."); }
        }

        public void Execute()
        {
            try
            {
                if (TransType == TransactionType.IN)
                {
                    TransItem.QuantityInS += TransQty;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"[IN] {TransQty} units added to '{TransItem.ItemN}'. New stock: {TransItem.QuantityInS}");
                    Console.ResetColor();
                }
                else if (TransType == TransactionType.OUT)
                {
                    if (TransItem.QuantityInS < TransQty)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Error: Not enough stock for '{TransItem.ItemN}'. Available: {TransItem.QuantityInS}, Requested: {TransQty}");
                        Console.ResetColor();
                        return;
                    }
                    TransItem.QuantityInS -= TransQty;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[OUT] {TransQty} units dispatched from '{TransItem.ItemN}'. Remaining stock: {TransItem.QuantityInS}");
                    Console.ResetColor();
                }
                SaveToFile();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error executing transaction: {ex.Message}");
                Console.ResetColor();
            }
        }

        public void Display()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"[{TransType}] ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write(TransItem.ItemN);
            Console.ResetColor();
            Console.WriteLine($": ID: {TransID}, Qty: {TransQty}, Date: {TransDate.ToShortDateString()}, By: {TransBy}");
            Console.WriteLine("=========================");
        }

        private void SaveToFile()
        {
            try
            {
                string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "transactions.csv");
                string line = $"{TransID},{TransItem.ItemI},{TransItem.ItemN},{TransType},{TransQty},{TransDate.ToShortDateString()},{TransBy}";
                File.AppendAllText(filePath, line + Environment.NewLine);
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

        public static void LoadFromFile(List<Transaction> transactions)
        {
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "transactions.csv");
            if (!File.Exists(filePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No transaction history found.");
                Console.ResetColor();
                return;
            }
            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split(',');
                try
                {
                    string transId = parts[0];
                    string itemName = parts[2];
                    string type = parts[3];
                    string qty = parts[4];
                    string date = parts[5];
                    string by = parts[6];

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write($"[{type.ToUpper()}] ");
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.Write(itemName);
                    Console.ResetColor();
                    Console.WriteLine($", ID: {transId}, Qty: {qty}, Date: {date}, By: {by}");
                    Console.WriteLine("=========================");
                }
                catch (Exception)
                {
                    Console.WriteLine($"Skipped corrupted line: {line}");
                }
            }
        }
    }
}