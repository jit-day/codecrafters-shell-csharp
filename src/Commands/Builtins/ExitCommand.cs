using Commands.Core;

namespace Commands.Builtins
{
    public class ExitCommand : ICommand
    {
        public string Name { get; } = "exit";
        public string Arguments { get; }
        public string Summary => $"{Name} is a shell builtin";

        public ExitCommand()
        {
            Arguments = string.Empty;
        }

        public void Handle()
        {
            Environment.Exit(0);
        }
    }
}