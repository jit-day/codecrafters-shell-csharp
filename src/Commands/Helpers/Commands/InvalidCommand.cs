using Commands.Core;
using Helpers;

namespace Commands.Helpers
{
    public class InvalidCommand : ICommand
    {
        public string Name { get; }
        public IEnumerable<string> Arguments { get; }
        public string Summary => $"{Name}: not found";

        private ShellWriter shellWriter;

        public InvalidCommand(string name, IEnumerable<string> arguments)
        {
            Name = name;
            Arguments = arguments;

            shellWriter = new ShellWriter(arguments);
        }

        public void Handle()
        {
            shellWriter.WriteError($"{Name}: command not found" + Environment.NewLine);
        }
    }
}