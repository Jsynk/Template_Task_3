using System.Collections;
using System.Numerics;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera 
        SeedProducts();

        bool running = true;

        do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();
            Console.Clear();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while (running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        // Exempel på hur du lägger till en produkt i dictionaryn:
        // products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        //
        // TODO:
        // Lägg till minst 10 produkter i products-dictionaryn.
        // Välj egna koder, namn, priser och lagersaldon.

        products["STRAWBERRIES"] = new Product("STRAWBERRIES", "Strawberries", 31.90m, 30);
        products["BLUEBERRIES"] = new Product("BLUEBERRIES", "Blueberries", 32.90m, 20);
        products["BANANA"] = new Product("BANANA", "Banana", 17.90m, 19);
        products["GREEK_YOGURT"] = new Product("GREEK_YOGURT", "Greek Yogurt", 32.90m, 20);
        products["CINNAMON"] = new Product("CINNAMON", "Cinnamon", 24.90m, 13);
        products["KAKAO"] = new Product("KAKAO", "Kakao", 49.90m, 15);
        products["COCONUT_OIL"] = new Product("COCONUT_OIL", "Coconut oil", 69.90m, 24);
        products["EGGS"] = new Product("EGGS", "Eggs", 59.90m, 28);
        products["OLIVES"] = new Product("OLIVES", "Olives", 34.90m, 1);
        products["GREEN_PEAS"] = new Product("GREEN_PEAS", "Green Peas", 14.90m, 18);
    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Products ===");
        decimal totalStockValue = 0.0m;
        foreach (var (key, value) in products)
        {
            Console.WriteLine(value.ToString());
            totalStockValue += value.Price * value.Stock;
        }
        Console.WriteLine($"Total stock value: {totalStockValue.ToString("#.##")}");

        // TODO:
        // Loopa igenom dictionaryn products.
        // Skriv ut varje produkt.
        // Räkna även ut totalt lagervärde.
        // Lagervärde för en produkt:
        // product.Price * product.Stock

        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        Console.WriteLine("\nFråga: Varför passar Dictionary bra för ett produktregister?");
        Console.WriteLine("Svar: För att man har en direkt indexering till objektet. Så man kan läsa och ändra direkt värdet av produkten. Och blir inte slöare att hitta ju mer produkter man har jämfört gå igenom en lista t.ex.");
    }

    static void FindProduct()
    {
        Console.Write("Enter productcode: ");
        Product product;
        string input = ReadLine.ToUpper();
        if (products.TryGetValue(input, out product))
        {
            Console.WriteLine($"Found {product.ToString()}");
        }
        else
        {
            Console.WriteLine($"Product not found try again.");
        }


        // TODO:
        // Hämta produktens code
        // Gör koden till stora bokstäver med .ToUpper()
        // Slå upp produkten med TryGetValue
        // Om produkten finns, skriv ut den.
        // Om produkten saknas, skriv ett felmeddelande.

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        Console.WriteLine("\nFråga: Varför är TryGetValue bättre än att skriva products[code] direkt?");
        Console.WriteLine("Svar: För att kunna även hantera fallet då det inte finns produkt med angivna produkt koden.");
    }

    static void AddProduct()
    {
        Console.Write("Enter unique productcode: ");
        Product product;
        bool uniqueProductIDValid = false;
        string inputProductId;
        do
        {
            inputProductId = ReadLine.ToUpper();
            if (!products.TryGetValue(inputProductId, out product))
            {
                Console.WriteLine($"Entered unique productcode successfully.");
                uniqueProductIDValid = true;
            }
            else
            {
                Console.WriteLine($"Product with code already exist {product.ToString()}. Try again.");
            }
        }
        while (uniqueProductIDValid == false);

        Console.Write("Enter productname: ");
        bool productNameValid = false;
        string inputName;
        do
        {
            inputName = ReadLine;
            if (inputName != string.Empty)
            {
                Console.WriteLine($"Entered productname successfully.");
                productNameValid = true;
            }
            else
            {
                Console.WriteLine("Invalid name entered. Try again.");
            }
        }
        while (productNameValid == false);

        Console.Write("Enter productprice: ");
        bool productPriceValid = false;
        decimal inputProductPrice;
        do
        {
            if (Decimal.TryParse(ReadLine, out inputProductPrice))
            {
                Console.WriteLine($"Entered product price successfully.");
                productPriceValid = true;
            }
            else
            {
                Console.WriteLine("Invalid price entered. Try again.");
            }
        }
        while (productPriceValid == false);

        Console.Write("Enter product stock: ");
        bool productStockValid = false;
        int inputProductStock;
        do
        {
            if (int.TryParse(ReadLine, out inputProductStock))
            {
                Console.WriteLine($"Entered product price successfully.");
                productStockValid = true;
            }
            else
            {
                Console.WriteLine("Invalid price entered. Try again.");
            }
        }
        while (productStockValid == false);

        Product newProduct = new Product(inputProductId, inputName, inputProductPrice, inputProductStock);
        products[inputProductId] = newProduct;

        string productAddedMessage = $"Product {newProduct.ToString()} was added";
        logMessages.Add(productAddedMessage);
        Console.WriteLine(productAddedMessage);

        // TODO:
        // Läs in produktkod.
        // Gör produktkoden till stora bokstäver med .ToUpper().
        // Kontrollera om koden redan finns i products — skriv felmeddelande om den gör det.
        // Läs in namn.
        // Läs in pris (använd InputHelpers.ReadDecimal).
        // Läs in lagersaldo (använd InputHelpers.ReadInt).
        // Skapa ett Product-objekt.
        // Lägg till produkten i products-dictionaryn.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine("\nFråga: Vad är nyckeln och vad är värdet i products?");
        Console.WriteLine("Svar: Nyckeln är det unika värdet/index som pekar till värdet i dictionary:n. Och värdet är referens till vad nu dictionary:n lagrar");
    }

    static void ChangeStock()
    {
        Console.Write("Enter productcode: ");
        Product product;
        bool productIDValid = false;
        string inputProductId;
        do
        {
            inputProductId = ReadLine.ToUpper();
            if (products.TryGetValue(inputProductId, out product) && product != null)
            {
                Console.WriteLine($"Product with code found {product.ToString()}.");
                productIDValid = true;
            }
            else
            {
                Console.WriteLine($"Product does not exist try again.");
            }
        }
        while (productIDValid == false);

        Console.Write("Enter updated product stock: ");
        bool productStockValid = false;
        int inputProductStock;
        do
        {
            if (int.TryParse(ReadLine, out inputProductStock))
            {
                Console.WriteLine($"Entered product price successfully.");
                productStockValid = true;
            }
            else
            {
                Console.WriteLine("Invalid price entered. Try again.");
            }
        }
        while (productStockValid == false);

        if (product != null)
        {
            string changeMessage = $"Changing Product({product.Code} stock from {product.Stock} to {inputProductStock})";
            logMessages.Add(changeMessage);
            Console.WriteLine(changeMessage);
            product.Stock = inputProductStock;
            Console.WriteLine($"Product stock updated: {product}");
        }

        // TODO:
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Läs in nytt lagersaldo från användaren.
        // Validera
        // Ändra produktens Stock. Validera även i product
        // 
        // Logga ändringen.

    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
        Dictionary<string, int> prices = new Dictionary<string, int>();
        prices["KAF"] = 15;
        prices["TE"] = 12;
        prices["BUL"] = 18;
        prices["MCK"] = 35;
        int price = -1;
        bool codeExists = prices.TryGetValue(code, out price);
        // TryGetValue Ändrar price till 0 om den inte existerar
        if (codeExists == false)
        {
            price = -1;
        }

        // TODO:
        // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
        // Samma fyra produkter och priser som i GetPriceBad ska finnas.
        // Använd TryGetValue för att slå upp priset.
        // Returnera priset om koden finns, annars -1.
        //
        // Jämför sedan de två metoderna — vad händer om du behöver lägga till
        // en femte produkt? Vilken metod är enklare att utöka?

        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        Console.WriteLine("\nFråga: Varför är Dictionary-lösningen bättre än många if/else-satser?");
        Console.WriteLine("Svar: Det är enklare lägga till och ta bort/kommentera kod priser med mindre kod. Samt kan man dynamiskt ändra dem. Om man skulle hämta dem via ett api t.ex.");

        return price;
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {

        string customerName = InputHelpers.ReadString("Enter customer name: ");
        Customer newCustomer = new Customer(customerName);
        customerQueue.Enqueue(newCustomer);

        int spotInQueue = customerQueue.ToArray().ToList().IndexOf(newCustomer);
        string customerAddedMessage = $"Customer {customerName} has been added and has the spot {spotInQueue} in queue.";
        Console.WriteLine(customerAddedMessage);
        logMessages.Add(customerAddedMessage);

        // TODO:
        // Läs in kundens namn (använd InputHelpers.ReadString).
        // Skapa ett Customer-objekt med namnet.
        // Lägg kunden i customerQueue med Enqueue.
        // Skriv ut att kunden lagts till och vilken plats i kön de har.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine($"\nFråga: Vad vetyder FIFO?");
        Console.WriteLine("Svar: FIFO står för First-In, First Out vilket är en kö där den första som läggs till i kön är den första klar med kön.");
    }

    static void ServeNextCustomer()
    {

        int customerQueueCount = customerQueue.Count();
        if (customerQueueCount == 0)
        {
            Console.WriteLine($"Customer queue is empty");
        }
        else
        {
            Customer servedCustomer = customerQueue.Dequeue();
            string customerServedMessage = $"Served Customer {servedCustomer}";
            Console.WriteLine(customerServedMessage);
            logMessages.Add(customerServedMessage);
        }

        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Dequeue för att ta bort och hämta den första kunden.
        // Skriv ut vilken kund som blev betjänad.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine("\nFråga: Varför passar Queue bättre än Stack för en kundkö?");
        Console.WriteLine("Svar: För ordningen i Queue matchar en kö medan Stack(LIFO) Last in/First out har motsatt hanterings ording.");
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");

        if (customerQueue.Count() > 0)
        {
            int i = 0;
            foreach (Customer customer in customerQueue)
            {
                ++i;
                Console.WriteLine($"{i}. {customer}");
                //Console.WriteLine($"{i}. {customer.Name} ({customer.AddedAt:yyyy-MM-dd HH:mm})");
            }
        }
        else
        {
            Console.WriteLine($"The customer queue is empty.");
        }

        // TODO:
        // Om customerQueue är tom, skriv att kön är tom.
        // Annars: loopa igenom customerQueue med en räknare.
        // Skriv ut platsnummer, namn och tidsstämpel för varje kund.
        //
        // Exempel:
        // 1. Kalle (2026-05-26 10:01)
        // 2. Greta (2026-05-26 10:02)
        // 3. Stina (2026-05-26 10:03)
        //
        // Tips: foreach fungerar på Queue utan att ta bort elementen.
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        if (customerQueue.Count() == 0)
        {
            Console.WriteLine($"Customer queue is empty");
        }
        else
        {
            Customer customer = customerQueue.Peek();

            Console.Write("Enter productcode: ");
            Product product;
            bool productIDValid = false;
            string inputProductId;
            do
            {
                inputProductId = ReadLine.ToUpper();
                if (products.TryGetValue(inputProductId, out product) && product != null)
                {
                    Console.WriteLine($"Product with code found {product.ToString()}.");
                    productIDValid = true;
                }
                else
                {
                    Console.WriteLine($"Product does not exist try again.");
                }
            }
            while (productIDValid == false);

            if (product.Stock <= 0)
            {
                Console.WriteLine($"Product {product} is out of stock");
            }
            else
            {
                string saleMessage = $"{product} was sold to {customer.Name} -> New stock {product.Stock - 1}";
                Console.WriteLine(saleMessage);
                logMessages.Add(saleMessage);
                product.Stock--;
                Sale sale = new Sale(product.Code, product.Name, product.Price, customer.Name);
                saleHistory.Push(sale);

            }
            // Extra ta bort kund för att visa jag kan och då en bättre implementation fanns inte som t.ex. Customer.CartItems = List<CartItem> | CartItem med props Product, Quantity
            customerQueue.Dequeue();
        }

        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Kontrollera att produkten finns i lager (Stock > 0).
        // Minska produktens Stock med 1.
        // Skapa ett Sale-objekt med produktinfo och kundens namn.
        // Lägg Sale-objektet på saleHistory med Push.
        // Lägg till ett loggmeddelande i logMessages.
        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.

        // Fråga:
        // Varför sparar vi försäljningar i en Stack?
        Console.WriteLine("\nFråga: Varför sparar vi försäljningar i en Stack?");
        Console.WriteLine("Svar: För Stack är Last in/First out(LIFO) och har en passande hanterings ording för försäljningar.");
    }

    static void UndoLastSale()
    {
        if (saleHistory.Count == 0)
        {
            Console.WriteLine($"No sales history found");
        }
        else
        {
            Sale LastSale = saleHistory.Pop();
            Product lastSaleProduct;
            products.TryGetValue(LastSale.ProductCode, out lastSaleProduct);
            string lastSaleProductMessage = "";
            if (lastSaleProduct != null)
            {
                lastSaleProductMessage = $"Last sale {lastSaleProduct} was returned. New Stock became {lastSaleProduct.Stock + 1}";
                lastSaleProduct.Stock++;
            }
            else
            {
                lastSaleProductMessage = $"Last sale product not found.";
            }
            logMessages.Add(lastSaleProductMessage);
            Console.WriteLine(lastSaleProductMessage);
        }

        // TODO:
        // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Pop för att hämta och ta bort senaste försäljningen.
        // Slå upp produkten i products med försäljningens ProductCode.
        // Öka produktens Stock med 1.
        // Logga vad som ångrades i logMessages.

        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine("\nFråga: Vad betyder LIFO?");
        Console.WriteLine("Svar: LIFO står för Last in/First out som passar försäljningar. Stack är en sådan lista.");
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");
        string text = InputHelpers.ReadString($"Enter text to reverse: ");
        Console.Write("Reversed text: ");
        //string reversedText = new string(text.Reverse().ToArray());
        //Console.WriteLine(reversedText);
        Stack reversedText = new Stack(text.ToList());
        foreach (var letter in reversedText)
        {
            Console.Write(letter);
        }

        // TODO:
        // Läs in en text från användaren.
        // Skriv ut texten bakofram använd en lämplig collektion.
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");
        if (logMessages.Count == 0)
        {
            Console.WriteLine($"No logmessages found.");
        }
        else
        {
            foreach (string logMessage in logMessages)
            {
                Console.WriteLine(logMessage);
            }
        }

        // TODO:
        // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
        // Annars: loopa igenom logMessages och skriv ut varje meddelande.

        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        Console.WriteLine("\nFråga: Varför passar List bra för loggmeddelanden");
        Console.WriteLine("Svar: För man dynamiskt lägger till fler meddelanden och kan ta bort dem när är loggade. Samt om loggen var ett objekt så skulle man kunna sortera efter tidsstämpel.");
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        List<string> extraShoppingList = new() { "Yogurt", "Gröna bönor", "Jordgubbar", "Ägg" };
        foreach (var item in extraShoppingList)
        {
            shoppingList.Add(item);
            PrintListInfo(shoppingList, $"Efter {item}");
        }

        // TODO:
        // Lägg till minst 4 egna varor med en loop.
        // Skriv ut hela listan.

        // Fråga 1:
        // Vad betyder Count?
        Console.WriteLine("\nFråga 1: Vad betyder Count?");
        Console.WriteLine("Svar 1: Count är hur många referenser finns i listan.");

        // Fråga 2:
        // Vad betyder Capacity?
        Console.WriteLine("Fråga 2: Vad betyder Capacity?");
        Console.WriteLine("Svar 2: Capacity är hur mycket internt minne har allokerats för listan. Alltid högre eller lika med listans count.");

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        Console.WriteLine("Fråga 3: Varför ökar inte Capacity med exakt 1 varje gång?");
        Console.WriteLine("Svar 3: För att optimera prestanda och minnesallokeringar. Den behöver en ytterligare pekare vart den fortsätter i listan vid fallet att inte fanns ledigt minne precis efter sista raden.");

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        Console.WriteLine("Fråga 4: Minskar Capacity automatiskt när element tas bort?");
        Console.WriteLine("Svar 4: Nej, den allokerar bara om man kör list.Capacity = list.Count; eller listTrimExcess() om det passar prestanda och minnesoptimering kraven från funktionerna.");
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];
        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine($"Veckodag {i + 1} av {weekdays.Length}. {weekdays[i]}");
        }

        foreach (var day in weekdays)
        {
            Console.WriteLine($"Foreach loop: {day}");
        }

        // TODO:
        // Skriv ut alla veckodagar med en for-loop.
        // Tips: använd weekdays.Length för att veta hur många element det finns.

        // TODO:
        // Skriv ut alla veckodagar med foreach.

        // Fråga 1:
        // v
        Console.WriteLine("Fråga 1: När passar en array bättre än en List?");
        Console.WriteLine("Svar 1: När en lista är constant och inte behöver ändras i mängd.");

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        Console.WriteLine("Fråga 2: Vad händer om du försöker skriva weekdays[5]?");
        Console.WriteLine("Svar 2: Programmet skulle slänga ut en expection som säger att den inte kan läsa värdet 5 in arrayen. 0-4 funkar i detta fall.");

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        Console.WriteLine("Fråga 3: Varför måste arrayens storlek anges från början?");
        Console.WriteLine("Svar 3: För att säga till datorn hur mycket minne ska allokeras till denna lista av referenser.");
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        string text = InputHelpers.ReadString("Skriv en mening: ");

        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine($"Resultat: {wordCounts.Count} unika ord totalt");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        Console.WriteLine("Fråga: Varför passar Dictionary bra när vi ska räkna ord?");
        Console.WriteLine("Svar: För att nyckel måste vara unik i dictionary. Vilket gör att man kan ha ord som nyckel för att urskilja unika ord.");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        string[] words = text.Split(new[] { ' ', '.', '!', '?', ':', ';' }, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < words.Length; i++)
        {
            string word = words[i].ToLower();
            if (wordCounts.ContainsKey(word))
            {
                wordCounts[word] = wordCounts[word] + 1;
            }
            else 
            {
                wordCounts[word] = 1;
            }
        }

        // TODO:
        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.

        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        Console.WriteLine("Fråga: Vad är nyckeln och vad är värdet i wordCounts?");
        Console.WriteLine("Svar: Nycklen är ordet i små bokstäver för göra den case-insensitive och värdet är antal gånger ordet hittats.");

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }


    }

    static bool CheckParentheses(string text)
    {
        // TODO:
        // Använd en Stack<char> och en Dictionary<char, char>.
        //
        // Tips Dictionary:
        // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
        // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
        //
        // Tips Stack:
        // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
        // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
        //
        // Fråga:
        // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
        Console.WriteLine("Svar: TODO - skriv ditt svar här");

        return false;
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Är Product en value type eller reference type?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        Console.WriteLine("Svar 5: TODO - skriv ditt svar här");

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        Console.WriteLine("Svar 6: TODO - skriv ditt svar här");

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        Console.WriteLine("Svar 7: TODO - skriv ditt svar här");
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
