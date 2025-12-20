using Commands.Core;

namespace Commands.Builtins
{
    public class TypeCommand : ICommand
    {
        public string Name { get; } = "type";
        public string Arguments { get; }
        public string Summary => $"{Name} is a shell builtin";

        public TypeCommand(string arguments)
        {
            Arguments = arguments;
        }

        public void Handle()
        {
            ICommand command = CommandBuilder.Create(Arguments);

            Console.WriteLine(command.Summary);
        }
    }
}