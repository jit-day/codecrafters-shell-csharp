using Commands.Core;

namespace Commands.Helpers
{
    public class InvalidCommand : ICommand
    {
        public string CommandText { get; }
        public string SummaryText => $"{CommandText}: not found";

        public InvalidCommand(string commandText)
        {
            CommandText = commandText;
        }

        public void Handle()
        {
            Console.WriteLine($"{CommandText}: command not found");
        }
    }
}