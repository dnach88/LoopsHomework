namespace Exercise09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number;

            do
            {
                Console.WriteLine("Press number 7");
                number = Convert.ToInt32(Console.ReadLine());
            }
            while (number != 7);

            Console.WriteLine("You did it!!! Have a nice day!!! :D");
        }
    }
}
