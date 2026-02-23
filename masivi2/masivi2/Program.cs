namespace masivi2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> array = Console.ReadLine()
           .Split(" ", StringSplitOptions.RemoveEmptyEntries)
           .ToList();

            string command;

            while ((command = Console.ReadLine()) != "END")
            {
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
                    if (parts.Length < 3)
                    {
                        Console.WriteLine("Invalid command!");
                        continue;
                    }

                    int index;
                    bool isValidIndex = int.TryParse(parts[1], out index);

                    if (!isValidIndex || index < 0 || index >= array.Count)
                    {
                        Console.WriteLine("Invalid input!");
                        continue;
                    }

                    string newValue = parts[2];
                    array[index] = newValue;
                }
                else
                {
                    Console.WriteLine("Invalid command!");
                }
            }

            Console.WriteLine(string.Join(", ", array));
        }
    }
}
