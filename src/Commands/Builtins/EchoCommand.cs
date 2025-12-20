using Commands.Core;

namespace Commands.Builtins
{
    public class EchoCommand : ICommand
    {
        public string Name { get; } = "echo";
        public string Arguments { get; }
        public string Summary => $"{Name} is a shell builtin";

        public EchoCommand(string arguments)
        {
            Arguments = arguments;
        }

        public void Handle()
        {
            Console.WriteLine(Arguments);
        }
    }
}