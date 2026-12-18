
namespace App
{
    class Program
    {

        static void Main()

        {
            Console.Write("Enter the number of purchased items:");
            int num;
            while (!int.TryParse(Console.ReadLine(),out num) || num <= 0)
            {
                Console.Write("Invalid input. Enter a positive whole number: ");
            }
            decimal[] prices = new decimal[num];
            for (int i = 0; i < num; i++)
            {
                Console.Write($"Enter the price of item {i + 1}:");
                while (!decimal.TryParse(Console.ReadLine(), out prices[i]) || prices[i] < 0) 
                {
                    Console.Write("Invalid price. Enter a valid price: ");
                }
            }
            int choise;
            do
            {
                Console.WriteLine();
                Console.WriteLine("===== Shopping Bill Calculator =====");
                Console.WriteLine();
                Console.WriteLine("1. Display All Prices");
                Console.WriteLine("2. Calculate Total Price");
                Console.WriteLine("3. Display Highest Price");
                Console.WriteLine("4. Calculate Final Bill");
                Console.WriteLine("0. Exit\n");
                Console.Write("Enter your choice:");
                choise = int.Parse(Console.ReadLine());
                Console.WriteLine(" ");
                switch (choise)
                {
                    case 1:
                        Console.WriteLine(">>All Prices\n");
                        Displayprices(prices);
                        break;
                    case 2:
                        Console.WriteLine($"Total price:{totalprice(prices):F2}'EGP'");
                        break;
                    case 3:
                        Console.WriteLine($"Highest Price:{HighestPrice(prices):F2}'EGP'");
                        break;
                    case 4:
                        Console.WriteLine($"Total price:{totalprice(prices):F2}'EGP'");
                        Console.WriteLine($"Discount Bill:{discountbill(prices):F2}'EGP'");
                        Console.WriteLine($"Final Bill:{finalbill(prices):F2}'EGP'");
                        break;
                    case 0:
                        Console.WriteLine("Thank you. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }
            } while (choise != 0);
        }
        static void Displayprices(decimal[] prices)
        {
            for (int i = 0; i < prices.Length; i++)
            {
                Console.WriteLine($"Iitem {i + 1}:{prices[i]:F2}'EGP'");
            }
        }
        static decimal totalprice(decimal[] price)
        {
            decimal total = 0;
            for (int i = 0; i < price.Length; i++)
            {
                total += price[i];
            }
            return total;
        }
        static decimal HighestPrice(decimal[] price)
        {
            decimal highest = 0;
            for (int i = 0; i < price.Length; i++)
            {
                if (price[i] > highest)
                {
                    highest = price[i];
                }
            }
            return highest;
        }
        static decimal discountbill(decimal[] price)
        {
            decimal total = totalprice(price);
            decimal discount;
            if (total >= 1000)
            {
                discount = (total * 0.10m);
            }
            else
            {
                discount = (total * 0.05m);
            }
            return discount;
        }
        static decimal finalbill(decimal[] price)
        {
            decimal total = totalprice(price);
            decimal discount= discountbill(price);
            decimal final = (total-discount);
            return final;
        }
    
    }
}
