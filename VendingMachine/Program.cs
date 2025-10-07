using System.Reflection.PortableExecutable;

public class Program
{
    public static void Main()
    {
        string [] coffeeTypes = new string [5];
        coffeeTypes[0] = "Espresso";
        coffeeTypes[1] = "Latte";
        coffeeTypes[2] = "Cappuccino";
        coffeeTypes[3] = "Iced Coffee";
        coffeeTypes[4] = "Mocha";

        decimal[] coffeePrices = new decimal[5];
        coffeePrices[0]= 2.5m;
        coffeePrices[1] = 3.5m;
        coffeePrices[2] = 4m;
        coffeePrices[3] = 4.2m;
        coffeePrices[4] = 4.5m;

        int [] coffeeBeans = new int [5];
        coffeeBeans[0] = 10;
        coffeeBeans[1] = 10;
        coffeeBeans[2] = 10;
        coffeeBeans[3] = 10;
        coffeeBeans[4] = 10;

        int[] Coffeemilk = new int[5];
        Coffeemilk[0] = 10;
        Coffeemilk[1] = 20;
        Coffeemilk[2] = 30;
        Coffeemilk[3] = 30;
        Coffeemilk[4] = 30;

        int[] coffeeWater = new int[5];
        coffeeWater[0] = 30;
        coffeeWater[1] = 20;
        coffeeWater[2] = 10;
        coffeeWater[3] = 10;
        coffeeWater[4] = 10;

        int[] coffeeSugar = new int[5];
        coffeeSugar[0] = 5;
        coffeeSugar[1] = 5;
        coffeeSugar[2] = 5;
        coffeeSugar[3] = 5;
        coffeeSugar[3] = 5;

        const int coffeeBeanResource =0;
        const int CoffeemilkResource = 1;
        const int CoffeewaterResource = 2;
        const int CoffeesugarResource =3;

        int[] resources = new int[4];

        resources[coffeeBeanResource]=100;
        resources[CoffeemilkResource]=50;
        resources[CoffeewaterResource]=1000;
        resources[CoffeesugarResource]=100;

        decimal paymentscollected = 0;

        int espressoCount = 0;
        int latteCount = 0;
        int cappuccinoCount = 0;
        int icedCoffeeCount = 0;
        int mochaCount = 0;

        var continueRunning = true;

        do
        {
            DisplayMenu(coffeeTypes, coffeePrices);
            var input = Console.ReadKey(true);

            if (input.Key == ConsoleKey.Q)
            {
                Console.WriteLine("Goodbye");
                break;
            }
            int drinkIndex = 0;
            switch (input.Key)
            {
                case ConsoleKey.NumPad1:
                case ConsoleKey.D1:
                drinkIndex = 0;
                break;
                case ConsoleKey.NumPad2:
                case ConsoleKey.D2:
                drinkIndex = 1;
                break;
                case ConsoleKey.NumPad3:
                case ConsoleKey.D3:
                drinkIndex = 2;
                break;
                case ConsoleKey.NumPad4:
                case ConsoleKey.D4:
                drinkIndex = 3;
                break;
                case ConsoleKey.NumPad5:
                case ConsoleKey.D5:
                drinkIndex = 4;
                break;
                default:
                Console.WriteLine($"Please select your coffee (1-5) or Q to quit");
                Console.ReadKey(true);
                drinkIndex = -1;
                break;
            }
            if (drinkIndex == -1)
            {
                continue;
            }
            if (drinkIndex == 0)
            {
                espressoCount = espressoCount + 1;
            }
            if (drinkIndex == 1)
            {
                latteCount = latteCount + 1;
            }
            if (drinkIndex == 2)
            {
                cappuccinoCount = cappuccinoCount + 1;
            }
            if (drinkIndex == 3)
            {
                icedCoffeeCount = icedCoffeeCount + 1;
            }
            if (drinkIndex == 4)
            {
                mochaCount = mochaCount + 1;
            }

            Console.WriteLine($"You selected {coffeeTypes[drinkIndex]}");
            //check inventory
            Console.WriteLine("Checking inventory...");
            if (coffeeBeans[drinkIndex] > resources[coffeeBeanResource] ||
            coffeeWater[drinkIndex] > resources[CoffeewaterResource] ||
            Coffeemilk[drinkIndex] > resources[CoffeemilkResource] ||
            coffeeSugar[drinkIndex] > resources[CoffeesugarResource])
            {
                Console.WriteLine($"Sorry, not enough resources to make {coffeeTypes[drinkIndex]}");
                Console.WriteLine("Press [any] key to continue.");
                continue;
            }

            //process payment
            Console.WriteLine("Processing Payment...");
            Console.WriteLine($"You owe {coffeePrices[drinkIndex]:C} for your {coffeeTypes[drinkIndex]}");
            Console.WriteLine("Enter amount to pay");
            var payment = decimal.Parse(Console.ReadLine());

            if (payment< coffeePrices[drinkIndex])
            {
                Console.WriteLine($"Sorry, insufficient payment. Transaction cancelled.");
                Console.WriteLine("Press [any] keu to continue.");
                continue;
            }
            resources[coffeeBeanResource] = resources[coffeeBeanResource] - coffeeBeans[drinkIndex];
            resources[CoffeewaterResource] = resources[CoffeewaterResource] - coffeeWater[drinkIndex];
            resources[CoffeesugarResource] = resources[CoffeesugarResource] - coffeeSugar[drinkIndex];

            paymentscollected = paymentscollected + payment;
            Console.WriteLine($"Thank you for your purchase, enjoy your {coffeeTypes[drinkIndex]}");
            Console.WriteLine("Press [any] key to continue.");
            Console.ReadKey(true);
        } while (continueRunning);
        //Report
        Console.WriteLine("Report:");
        Console.WriteLine("Purchases:");
        Console.WriteLine($">{coffeeTypes[0]}: {espressoCount}");
        Console.WriteLine($">{coffeeTypes[1]}: {latteCount}");
        Console.WriteLine($">{coffeeTypes[2]}: {cappuccinoCount}");
        Console.WriteLine($">{coffeeTypes[3]}: {icedCoffeeCount}");
        Console.WriteLine($">{coffeeTypes[4]}: {mochaCount}");

        Console.WriteLine("Remaining Resorces:");
        Console.WriteLine($">Coffee Beans: {resources[coffeeBeanResource]} pounds");
        Console.WriteLine($">Coffee Milk: {resources[CoffeemilkResource]} pounds");
        Console.WriteLine($">Coffee Water: {resources[CoffeewaterResource]} pounds");
        Console.WriteLine($">Coffee Sugar: {resources[CoffeesugarResource]} pounds");

        Console.WriteLine($"Total Payments Collected: {paymentscollected:C2}");
    }
    private static void DisplayMenu(string[] names, decimal[] Prices)
    {
        
        Console.WriteLine("Welcome to the Coffee Vending Machine!");
        for (int index =0; index<names.Length; index++)
       {
        Console.WriteLine($"{index}. {names[index]} - ${Prices[index]:F2}");
       }
        Console.WriteLine($"Please select your coffee (1-5) or Q to quit");
    }
}
