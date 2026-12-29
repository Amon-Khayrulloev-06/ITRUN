
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== SHOP PAYMENT SYSTEM =====");
        
        // Enter product price
        Console.Write("Price: ");
        decimal price = decimal.Parse(Console.ReadLine());

        // Enter product count
        Console.Write("Count: ");
        int count = int.Parse(Console.ReadLine());

        // Check product count
        if (count <= 0)
        {
            Console.WriteLine("Wrong count");
            return;
        }

        // Enter payment method
        Console.Write("Pay with (1 or 2): ");
        int payment = int.Parse(Console.ReadLine());

        // Calculate total price
        decimal total = price * count;

        // Calculate discount
        decimal discount = 0;

        if (total > 500)
        {
            discount = total * 0.10m;
        }

        // Calculate final payment
        decimal toPay = total - discount;

        // Determine payment method
        string paymentMethod;

        if (payment == 1)
        {
            paymentMethod = "Cash";
        }
        else if (payment == 2)
        {
            paymentMethod = "Card";
        }
        else
        {
            Console.WriteLine("Wrong payment method");
            return;
        }

        // Display results
        Console.WriteLine("\n===== PAYMENT RESULT =====");

        Console.WriteLine($"Price: {price:F2}");
        Console.WriteLine($"Count: {count}");
        Console.WriteLine($"Total: {total:F2}");
        Console.WriteLine($"Discount: {discount:F2}");
        Console.WriteLine($"To pay: {toPay:F2}");
        Console.WriteLine($"Payment: {paymentMethod}");

        Console.WriteLine("==========================");
    }
}
