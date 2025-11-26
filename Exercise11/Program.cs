namespace Exercise11
{
    internal class Program
    {
        static void Main(string[] args)
        {

         // This solution I created with the help of AI as I was unable to make it work.


            Console.Write("Enter a positive number: ");
            int number = int.Parse(Console.ReadLine());

            Console.WriteLine($"Prime numbers from 1 to {number}:");

            for (int i = 2; i <= number; i++) // primes start from 2
            {
                if (IsPrime(i))
                    Console.Write(i + " ");
            }
        }

        static bool IsPrime(int num)
        {
            if (num < 2) return false;

            for (int i = 2; i * i <= num; i++)
            {
                if (num % i == 0)
                    return false;
            }
            return true;
        }
    }
}
