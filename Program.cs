using System;
using System.Collections.Generic;
using System.Globalization;

Console.WriteLine("CodeOps Module 4 — Addis Eats Exercises");
Console.WriteLine("Choose an exercise (2-8), or 0 to exit.");

while (true)
{
    Console.Write("\nExercise number: ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "0":
            return;
        case "2":
            Exercise2();
            break;
        case "3":
            Exercise3();
            break;
        case "4":
            Exercise4();
            break;
        case "5":
            Exercise5();
            break;
        case "6":
            Exercise6();
            break;
        case "7":
            Exercise7();
            break;
        case "8":
            Exercise8();
            break;
        default:
            Console.WriteLine("Please enter a number from 2 to 8, or 0 to exit.");
            break;
    }
}

static void Exercise2()
{
    Console.Write("Enter your name: ");
    string name = Console.ReadLine() ?? "Your Name";

    Console.WriteLine(name);
    Console.WriteLine(DateTime.Now.ToString("dd MMM yyyy", CultureInfo.InvariantCulture));
    Console.WriteLine("CodeOps Module 4 — .NET track");
}

static void Exercise3()
{
    int restaurantId = 14;
    long orderId = 1000001L;
    short quantity = 2;
    byte tableNumber = 5;
    decimal subtotal = 1480.50m;
    double deliveryDistance = 4.5;
    float rating = 4.8f;
    bool isAvailable = true;
    char category = 'A';
    string restaurantName = "Addis Eats";

    Console.WriteLine($"int: {restaurantId}");
    Console.WriteLine($"long: {orderId}");
    Console.WriteLine($"short: {quantity}");
    Console.WriteLine($"byte: {tableNumber}");
    Console.WriteLine($"decimal: {subtotal}");
    Console.WriteLine($"double: {deliveryDistance}");
    Console.WriteLine($"float: {rating}");
    Console.WriteLine($"bool: {isAvailable}");
    Console.WriteLine($"char: {category}");
    Console.WriteLine($"string: {restaurantName}");
}

static void Exercise4()
{
    decimal subtotal = 1480.5m;
    decimal deliveryFee = 60m;
    decimal total = subtotal + deliveryFee;

    Console.WriteLine("Receipt");
    Console.WriteLine($"Subtotal: {subtotal,10:N2}");
    Console.WriteLine($"Delivery: {deliveryFee,10:N2}");
    Console.WriteLine($"Total:    {total,10:N2}");
}

static void Exercise5()
{
    int integerResult = 7 / 2;
    decimal decimalResult = (decimal)7 / 2;

    Console.WriteLine($"Integer division: {integerResult}");
    Console.WriteLine($"Decimal division: {decimalResult}");

    // I would use decimal division when splitting a delivery fee three ways because it preserves fractional values.
}

static void Exercise6()
{
    // int is a value type, so assigning it creates an independent copy.
    int originalNumber = 10;
    int copiedNumber = originalNumber;
    copiedNumber = 20;

    Console.WriteLine($"Original number: {originalNumber}");
    Console.WriteLine($"Copied number: {copiedNumber}");

    // List<string> is a reference type, so both variables refer to the same list object.
    List<string> originalRestaurants = new() { "Restaurant A", "Restaurant B" };
    List<string> copiedRestaurants = originalRestaurants;
    copiedRestaurants.Add("Restaurant C");

    Console.WriteLine($"Original list: {string.Join(", ", originalRestaurants)}");
    Console.WriteLine($"Copied list: {string.Join(", ", copiedRestaurants)}");
}

static void Exercise7()
{
    string? restaurantName = null;

    // Method 1: Explicit null check.
    if (restaurantName is not null)
        Console.WriteLine($"Explicit null check: {restaurantName.Length}");
    else
        Console.WriteLine("Explicit null check: 0");

    // Method 2: Null-coalescing operator provides 0 when the value is null.
    int lengthWithCoalescing = restaurantName?.Length ?? 0;
    Console.WriteLine($"Using ??: {lengthWithCoalescing}");

    // Method 3: Null-conditional operator safely returns null when the string is null.
    int? lengthWithConditional = restaurantName?.Length;
    Console.WriteLine($"Using ?.: {(lengthWithConditional?.ToString() ?? "null")}");
}

static void Exercise8()
{
    Console.Write("Enter an amount in ETB: ");
    string? input = Console.ReadLine();

    if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount))
    {
        Console.WriteLine("Invalid input. Please enter a valid number.");
    }
    else if (amount <= 0)
    {
        Console.WriteLine("Invalid amount. Please enter a number greater than zero.");
    }
    else
    {
        Console.WriteLine($"Amount: {amount:N2} ETB");
    }
}
