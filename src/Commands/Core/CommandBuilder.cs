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
                        if (command == fileName && IsExecutable(filePath))
                        {
                            return new ExecutableCommand(command, filePath);
                        }
                    }
                }
            }

            return new InvalidCommand(command);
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