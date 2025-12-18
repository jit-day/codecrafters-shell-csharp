class Program
{
    static void Main()
    {
        Console.Write("$ ");

        string command = Console.ReadLine();
        Console.Write($"{command}: command not found");
    }
}
