using Commands.Core;

namespace Commands.Builtins
{
    public class ExitCommand : ICommand
    {
        public string CommandText { get; }

        public string SummaryText => "exit is a shell builtin";

        public ExitCommand(string commandText)
        {
            CommandText = commandText;
        }

        public void Handle()
        {
            Environment.Exit(0);
        }
    }
}