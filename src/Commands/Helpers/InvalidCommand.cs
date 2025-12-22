using Commands.Core;

namespace Commands.Helpers
{
    public class InvalidCommand : ICommand
    {
        public string Name { get; }
        public IEnumerable<string> Arguments { get; }
        public string Summary => $"{Name}: not found";

        public InvalidCommand(string name, IEnumerable<string> arguments)
        {
            Name = name;
            Arguments = arguments;
        }

        public void Handle()
        {
            Console.WriteLine($"{Name}: command not found");
        }
    }
}