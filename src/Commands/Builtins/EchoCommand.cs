using Commands.Core;
using Helpers;

namespace Commands.Builtins
{
    public class EchoCommand : ICommand
    {
        public string Name { get; } = "echo";
        public IEnumerable<string> Arguments { get; }
        public string Summary => $"{Name} is a shell builtin";

        private ShellWriter shellWriter;

        public EchoCommand(IEnumerable<string> arguments)
        {
            Arguments = arguments;

            shellWriter = new ShellWriter(arguments);
        }

        public void Handle()
        {
            var arguments = Arguments.TakeWhile(arg => !ShellWriter.RedirectionOperators.Contains(arg));

            shellWriter.WriteOutput(string.Join(" ", arguments) + Environment.NewLine);
        }
    }
}