using Commands.Core;

namespace Commands.Builtins
{
    public class TypeCommand : ICommand
    {
        public string Name { get; } = "type";
        public IEnumerable<string> Arguments { get; }
        public string Summary => $"{Name} is a shell builtin";

        public TypeCommand(IEnumerable<string> arguments)
        {
            Arguments = arguments;
        }

        public void Handle()
        {
            ICommand command = CommandBuilder.Create(string.Join(" ", Arguments));

            Console.WriteLine(command.Summary);
        }
    }
}