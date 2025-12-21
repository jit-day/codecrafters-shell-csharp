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
            string[] parts = command.Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            string commandName = parts[0];
            string arguments = parts.Length > 1 ? string.Join(" ", parts.Skip(1)) : string.Empty;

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

        private static ICommand FindExecutable(string name, string arguments)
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
    }
}