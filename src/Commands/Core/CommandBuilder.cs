using System.Runtime.InteropServices;
using Commands.Builtins;
using Commands.Helpers;
using Utils;
using Mono.Unix;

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
            // Try to look for the command in available PATHs
            foreach (string path in PathHelper.ListDirectories())
            {
                if (!Directory.Exists(path))
                {
                    continue;
                }

                var filePaths = Directory.EnumerateFiles(path);
                foreach (string filePath in filePaths)
                {
                    string fileName = Path.GetFileName(filePath);
                    if (name == fileName && IsExecutable(filePath))
                    {
                        return new ExecutableCommand(name, filePath, arguments);
                    }
                }
            }

            return new InvalidCommand(name, arguments);
        }

        private static bool IsExecutable(string filePath)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return IsExecutableWindows(filePath);
            else
                return IsExecutableUnix(filePath);
        }

        private static bool IsExecutableWindows(string filePath)
        {
            string extension = Path.GetExtension(filePath);
            return extension.Equals(".exe", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".bat", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".cmd", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".com", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsExecutableUnix(string filePath)
        {
            var fileInfo = new UnixFileInfo(filePath);

            return fileInfo.FileAccessPermissions.HasFlag(
                FileAccessPermissions.UserExecute |
                FileAccessPermissions.GroupExecute |
                FileAccessPermissions.OtherExecute
            );
        }
    
        private static string ReadCommandName(string command, ref int index)
        {
            SkipWhitespace(command, ref index);

            int nextStop = index;
            while (nextStop < command.Length && command[nextStop] != ' ')
            {
                ++nextStop;
            }

            string name = command.Substring(index, nextStop - index);
            index = nextStop + 1;

            return name;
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
            SkipWhitespace(command, ref index);
            if (index >= command.Length)
                return null;

            bool isQuoted = command[index] == '\'';
            char[] delimiters = isQuoted ? ['\''] : [' ', '\''];
            int startIndex = isQuoted ? index + 1 : index;
            int nextStop = startIndex;

            while (nextStop < command.Length && !delimiters.Contains(command[nextStop]))
            {
                ++nextStop;
            }

            string argument = command.Substring(startIndex, nextStop - startIndex);
            index = nextStop + 1;

            if (index < command.Length)
            {
                char firstCharOfNextArgument = command[index];
                if (firstCharOfNextArgument != ' ')
                {
                    return argument + ReadArgument(command, ref index);
                }
            }

            return argument;
        }

        private static void SkipWhitespace(string str, ref int index)
        {
            while (index < str.Length && str[index] == ' ')
                ++index;
        }
    }
}