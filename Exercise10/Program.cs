namespace Exercise10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i < 6; i++)
            {
                for (int j = 1; j < 6; j++)
                {
                    Console.WriteLine($"{i} * {j} = {i*j}");                    
                }
                Console.WriteLine("---------------------");
            }
        }
    }
}
