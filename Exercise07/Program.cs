namespace Exercise07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Program to print all names from an array: ");

            string[] names = { "Petar", "Georgi", "Maria", "Anna", "Svetlyo" };

            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}
