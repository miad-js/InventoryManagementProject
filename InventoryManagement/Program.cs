using InventoryManagement.Models;

namespace InventoryManagement
{
    public class Program
    {
        public class InventoryItem
        {
            public int Id { get; set; }
            public required Info Item { get; set; }
        }

        public static int InventoryID = 1;
        public static string projectTitle = "\t\t\t\t\t|==== Inventory Management System ====|\n\t\t\t\t\t|___________________________________|\n\n";
        public static string goBackPrompt = "\nPress anything to go back to the main menu";

        public static void printText(string text, bool goBack = false, bool writeLine = true)
        {
            if (goBack)
            {
                text += goBackPrompt;
            }

            if (writeLine)
            {
                Console.WriteLine(text);
                return;
            }

            Console.Write(text);
        }

        public static void printTitle(string titleText)
        {
            Console.WriteLine("\t\t-====" + titleText + "====-\n");
        }

        public static bool CheckInventoryId(List<InventoryItem> items, int id)
        {
            if (items.FirstOrDefault(i => i.Id == id) != null) return true;
            printText("Item not found." + goBackPrompt);
            Console.ReadKey();
            return false;
        }

        public static void InventoryMenu()
        {
            printText(projectTitle);
            printText("Options:\n");
            printText("1. Add Item");
            printText("2. Show Inventory");
            printText("3. Change Item Attributes");
            printText("4. Sort Items by Price");
            printText("5. Sort Items by Alphabet");
            printText("6. Remove Item");
            printText("7. Exit\n");
            printText("Choose an option: ", false, false);
        }

        public static void AddItem(List<InventoryItem> items)
        {
            printTitle("Add Item");
            printText("Enter Item Details:");

            int id = InventoryID++;

            printText("Brand: ", false, false);
            string brand = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(brand))
            {
                printText("Invalid Brand" + goBackPrompt);
                Console.ReadKey();
                return;
            }

            printText("Product Name: ", false, false);
            string productName = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(productName))
            {
                printText("Invalid Product Name" + goBackPrompt);
                Console.ReadKey();
                return;
            }

            printText("Quality: ", false, false);
            string quality = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(quality))
            {
                printText("Invalid Quality" + goBackPrompt);
                Console.ReadKey();
                return;
            }

            printText("Weight Value (integer): ", false, false);
            if (!int.TryParse(Console.ReadLine(), out int weightValue))
            {
                printText("Weight Value must be a number!" + goBackPrompt);
                Console.ReadKey();
                return;
            }

            printText("Weight Unit (string ex. kg, g, lb, oz): ", false, false);
            string weightunit = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(weightunit))
            {
                printText("Weight Unit must be kg, g, lb, oz etc. and not a number!" + goBackPrompt);
                Console.ReadKey();
                return;
            }

            printText("Quantity (integer): ", false, false);
            if (!int.TryParse(Console.ReadLine(), out int quantity))
            {
                printText("Quantity must be a number!" + goBackPrompt);
                Console.ReadKey();
                return;
            }

            printText("Retail Price (integer): ", false, false);
            if (!int.TryParse(Console.ReadLine(), out int retailPrice))
            {
                printText("Retail Price must be a number!" + goBackPrompt);
                Console.ReadKey();
                return;
            }

            printText("Production Price (integer): ", false, false);
            if (!int.TryParse(Console.ReadLine(), out int productionPrice))
            {
                printText("Production Price must be a number!" + goBackPrompt);
                Console.ReadKey();
                return;
            }

            var info = new Info
            {
                Brand = brand,
                ProductName = productName,
                Quality = quality,
                WeightValue = weightValue,
                WeightUnit = weightunit,
                Quantity = quantity,
                RetailPrice = retailPrice,
                ProductionPrice = productionPrice
            };

            items.Add(new InventoryItem { Id = id, Item = info });
            printText("Item Added Successfully " + goBackPrompt);
            Console.ReadKey();
        }

        public static void ListItems(IEnumerable<InventoryItem> items)
        {
            printTitle("Inventory");
            var list = items.ToList();
            if (!list.Any())
            {
                printText("Inventory is empty.");
                printText(goBackPrompt);
                Console.ReadKey();
                return;
            }

            foreach (var it in list)
            {
                var info = it.Item;
                printText($"{it.Id}. Brand: {info.Brand}, Product: {info.ProductName}, Quality: {info.Quality}, Weight: {info.WeightValue}/{info.WeightUnit}, Quantity: {info.Quantity}, RetailPrice: {info.RetailPrice}, ProductionPrice: {info.ProductionPrice}");
            }

            printText("", true);
            Console.ReadKey();
        }

        public static void ChangeItemAttributes(List<InventoryItem> items)
        {
            printTitle("Change Item Attributes");
            printText("Enter Item ID to modify: ", false, false);
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                printText("ID must be a number!" + goBackPrompt);
                Console.ReadKey();
                return;
            }

            var entry = items.FirstOrDefault(i => i.Id == id);
            if (entry == null)
            {
                printText("Item not found." + goBackPrompt);
                Console.ReadKey();
                return;
            }

            var info = entry.Item;

            printText($"Brand ({info.Brand}): ", false, false);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) info.Brand = input.Trim();

            printText($"Product Name ({info.ProductName}): ", false, false);
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) info.ProductName = input.Trim();

            printText($"Quality ({info.Quality}): ", false, false);
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) info.Quality = input.Trim();

            printText($"Weight Value ({info.WeightValue}): ", false, false);
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out int wv)) info.WeightValue = wv;

            printText($"Weight Unit ({info.WeightUnit}): ", false, false);
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) info.WeightUnit = input.Trim();

            printText($"Quantity ({info.Quantity}): ", false, false);
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out int q)) info.Quantity = q;

            printText($"Retail Price ({info.RetailPrice}): ", false, false);
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out int rp)) info.RetailPrice = rp;

            printText($"Production Price ({info.ProductionPrice}): ", false, false);
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out int pp)) info.ProductionPrice = pp;

            printText("Item updated successfully." + goBackPrompt);
            Console.ReadKey();
        }

        public static void SortByPrice(IEnumerable<InventoryItem> items)
        {
            printTitle("Items Sorted by Retail Price");
            var sorted = items.OrderBy(i => i.Item.RetailPrice);
            ListItems(sorted);
        }

        public static void SortByAlphabet(IEnumerable<InventoryItem> items)
        {
            printTitle("Items Sorted by Product Name");
            var sorted = items.OrderBy(i => i.Item.ProductName, StringComparer.CurrentCultureIgnoreCase);
            ListItems(sorted);
        }

        public static void RemoveItem(List<InventoryItem> items)
        {
            printTitle("Remove Item");
            printText("Enter Item ID to remove: ", false, false);
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                printText("ID must be a number!" + goBackPrompt);
                Console.ReadKey();
                return;
            }

            var entry = items.FirstOrDefault(i => i.Id == id);
            if (entry == null)
            {
                printText("Item not found." + goBackPrompt);
                Console.ReadKey();
                return;
            }

            items.Remove(entry);
            printText($"Removed item {id} successfully." + goBackPrompt);
            Console.ReadKey();
        }

        public static void Main()
        {
            var inventory = new List<InventoryItem>();
            var choice = "";

            while (choice != "7")
            {
                Console.Clear();
                InventoryMenu();
                choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        AddItem(inventory);
                        break;
                    case "2":
                        ListItems(inventory);
                        break;
                    case "3":
                        ChangeItemAttributes(inventory);
                        break;
                    case "4":
                        SortByPrice(inventory);
                        break;
                    case "5":
                        SortByAlphabet(inventory);
                        break;
                    case "6":
                        RemoveItem(inventory);
                        break;
                    case "7":
                        printText("Exiting the program. Goodbye!");
                        break;
                    default:
                        printText("Invalid option. " + goBackPrompt);
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}