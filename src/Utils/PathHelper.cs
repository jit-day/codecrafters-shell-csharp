using System.Runtime.InteropServices;
using Commands;
using Mono.Unix;

namespace Utils
{
    public static class PathHelper
    {
        public static IEnumerable<string> ListDirectories()
        {
            string? paths = Environment.GetEnvironmentVariable("PATH");

            if (paths == null)
                yield break;

            paths = paths.Trim('"');
            string[] dirs = paths.Split(Path.PathSeparator);

            foreach (string dir in dirs)
            {
                yield return dir;
            }
        }

        public static IEnumerable<ExecutableCommandRef> ListCommands()
        {
            // Try to look for the executable commands in available PATHs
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
                    if (IsExecutable(filePath))
                    {
                        yield return new ExecutableCommandRef(fileName, filePath);
                    }
                }
            }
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
            if (!fileInfo.Exists)
                return false;

            return fileInfo.FileAccessPermissions.HasFlag(
                FileAccessPermissions.UserExecute |
                FileAccessPermissions.GroupExecute |
                FileAccessPermissions.OtherExecute
            );
        }
    }
}