using Commands.Core;
using Utils;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");

            string? userCommand = Console.ReadLine()?.Trim()!;
            if (string.IsNullOrWhiteSpace(userCommand))
                continue;

            ICommand command = CommandBuilder.Create(userCommand);
            command.Handle();
        }
    }
}
