using Commands.Core;

namespace Commands.Builtins
{
    public class TypeCommand : ICommand
    {
        public string CommandText { get; }

        public string SummaryText => "type is a shell builtin";

        public TypeCommand(string commandText)
        {
            CommandText = commandText;
        }

        public void Handle()
        {
            string input = CommandText.Substring("type ".Length);
            ICommand command = CommandBuilder.Create(input);

            Console.WriteLine(command.SummaryText);
        }
    }
}