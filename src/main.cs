using Commands.Core;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");

            string userCommand = Console.ReadLine()!;
            ICommand command = CommandBuilder.Create(userCommand);
            command.Handle();
        }
    }
}
