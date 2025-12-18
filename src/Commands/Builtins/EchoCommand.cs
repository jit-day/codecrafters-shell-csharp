using Commands.Core;

namespace Commands.Builtins
{
    public class EchoCommand : ICommand
    {
        public string CommandText { get; }
        public string SummaryText => "echo is a shell builtin";

        public EchoCommand(string commandText)
        {
            CommandText = commandText;
        }

        public void Handle()
        {
            string[] parts = CommandText.Split(' ', 
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            Console.WriteLine(string.Join(" ", parts.Skip(1)));
        }
    }
}