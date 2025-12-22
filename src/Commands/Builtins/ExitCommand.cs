using Commands.Core;

namespace Commands.Builtins
{
    public class ExitCommand : ICommand
    {
        public string Name { get; } = "exit";
        public IEnumerable<string> Arguments { get; }
        public string Summary => $"{Name} is a shell builtin";

        public ExitCommand()
        {
            Arguments = new List<string>();
        }

        public void Handle()
        {
            Environment.Exit(0);
        }
    }
}