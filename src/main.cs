using Commands.Core;
using Commands.Helpers;
using ReadLineReboot;
using Utils;

class Program
{
    static void Main()
    {
        ReadLine.AutoCompletionHandler = new AutoCompletionHandler();

        while (true)
        {
            string? userCommand = ReadLine.Read("$ ")?.Trim()!;
            if (string.IsNullOrWhiteSpace(userCommand))
                continue;

            ICommand command = CommandBuilder.Create(userCommand);
            command.Handle();
        }
    }
}
