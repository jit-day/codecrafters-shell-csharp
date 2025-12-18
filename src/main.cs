class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");

            string command = Console.ReadLine()!;
            
            if (command.StartsWith("echo"))
            {
                HandleEcho(command);
            }
            else if (command == "exit")
            {
                break;
            }
            else
            {
                Console.WriteLine($"{command}: command not found");
            }
        }
    }

    private static void HandleEcho(string command)
    {
        string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Console.WriteLine(string.Join(" ", parts.Skip(1)));
    }
}
