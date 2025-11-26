namespace Exercise08
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int number;
            bool tryAgain = true;
            string response;

            while (tryAgain)
            {
                Console.Write("Insert a number greater than 100: ");
                number = Convert.ToInt32(Console.ReadLine());

                if (number > 100)
                {
                    for (int i = 1; i <= number; i++)
                    {
                        Console.WriteLine(i);
                    }

                    Console.WriteLine("Would you like to try again and pick another number? (YES / NO)");
                    response = Console.ReadLine().ToUpper();

                    if (response == "YES")
                    {
                        tryAgain = true;
                    }
                    else
                    {
                        tryAgain = false;
                    }
                }                               
            }
            Console.WriteLine("Thanks for using our product, have a great day!!!");
        }
    }
}
