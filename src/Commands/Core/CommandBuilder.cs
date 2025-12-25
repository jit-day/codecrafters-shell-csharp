using Commands.Builtins;
using Commands.Helpers;
using Utils;
using System.Text;

namespace Commands.Core
{
    public class CommandBuilder
    {
        public static ICommand Create(string command)
        {
            int index = 0;
            string commandName = ReadCommandName(command, ref index);
            IEnumerable<string> arguments = ReadArguments(command, ref index);

            return commandName switch
            {
                "echo" => new EchoCommand(arguments),
                "type" => new TypeCommand(arguments),
                "exit" => new ExitCommand(),
                "pwd" => new PwdCommand(),
                "cd" => new CdCommand(arguments),
                _ => FindExecutable(commandName, arguments)
            };
        }

        private static ICommand FindExecutable(string name, IEnumerable<string> arguments)
        {
            foreach (var commandRef in PathHelper.ListCommands())
            {
                if (name == commandRef.Name)
                {
                    return new ExecutableCommand(commandRef.Name, commandRef.FilePath, arguments);
                }
            }

            return new InvalidCommand(name, arguments);
        }
    
        private static string ReadCommandName(string command, ref int index)
        {
            return ReadArgument(command, ref index)!;
        }

        private static IEnumerable<string> ReadArguments(string command, ref int index)
        {
            List<string> arguments = new List<string>();
            while (index < command.Length)
            {
                string? arg = ReadArgument(command, ref index);
                
                if (!string.IsNullOrEmpty(arg))
                {
                    arguments.Add(arg);
                }
            }

            return arguments;
        }

        private static string? ReadArgument(string command, ref int index)
        {
            bool inSingleQuotes = false;
            bool inDoubleQuotes = false;
            bool escaped = false;
            StringBuilder argument = new();

            while (index < command.Length)
            {
                char currentChar = command[index];
                char nextChar = index + 1 < command.Length ? command[index + 1] : '\0';

                if (inDoubleQuotes)
                {
                    if (!escaped && currentChar == '\\' && (nextChar == '\"' || nextChar == '\\'))
                    {
                        escaped = true;
                        ++index;
                        continue;
                    }
                }

                if (!inSingleQuotes && !inDoubleQuotes && currentChar == '\\' && !escaped)
                {
                    escaped = true;
                    ++index;
                    continue;
                }

                if (!inDoubleQuotes && currentChar == '\'' && !escaped)
                {
                    inSingleQuotes = !inSingleQuotes;
                    ++index;
                    continue;
                }

                if (!inSingleQuotes && currentChar == '\"' && !escaped)
                {
                    inDoubleQuotes = !inDoubleQuotes;
                    ++index;
                    continue;
                }

                if (!inSingleQuotes && !inDoubleQuotes && currentChar == ' ' && !escaped)
                {
                    ++index;
                    return (argument.Length > 0) ? argument.ToString() : null;
                }

                argument.Append(currentChar);
                escaped = false;
                ++index;
            }

            return argument.Length > 0 ? argument.ToString() : null;
        }
    }
}