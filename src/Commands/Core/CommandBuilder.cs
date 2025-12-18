using Commands.Builtins;
using Commands.Helpers;

namespace Commands.Core
{
    public class CommandBuilder
    {
        public static ICommand Create(string command)
        {
            if (command.StartsWith("echo"))
            {
                return new EchoCommand(command);
            }
            else if (command.StartsWith("type"))
            {
                return new TypeCommand(command);
            }
            else if (command == "exit")
            {
                return new ExitCommand(command);
            }
            else
            {
                return new InvalidCommand(command);
            }
        }
    }
}