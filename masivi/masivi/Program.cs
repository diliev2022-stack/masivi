namespace masivi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> array = Console.ReadLine()
            .Split(" ", StringSplitOptions.RemoveEmptyEntries)
            .ToList();

            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                string command = Console.ReadLine();
                string[] parts = command.Split();

                if (parts[0] == "Reverse")
                {
                    array.Reverse();
                }
                else if (parts[0] == "Distinct")
                {
                    array = array.Distinct().ToList();
                }
                else if (parts[0] == "Replace")
                {
                    int index = int.Parse(parts[1]);
                    string newValue = parts[2];

                    array[index] = newValue;
                }
            }

            Console.WriteLine(string.Join(", ", array));
        }
    }
}
