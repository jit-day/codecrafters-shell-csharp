using Commands.Core;

namespace Commands.Builtins
{
    public class CdCommand : ICommand
    {
        public string Name => "cd";

        public string Arguments { get; }

        public string Summary => $"{Name} is a shell builtin";

        public CdCommand(string arguments)
        {
            Arguments = arguments;
        }

        public void Handle()
        {
            string? newDirectoryPath = Arguments
                .Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault();

            if (!string.IsNullOrEmpty(newDirectoryPath) && newDirectoryPath.StartsWith('~'))
            {
                string homeDirectory = Environment.GetEnvironmentVariable("HOME")!;
                newDirectoryPath = newDirectoryPath.Replace("~", homeDirectory);
            }

            if (!string.IsNullOrEmpty(newDirectoryPath) && Directory.Exists(newDirectoryPath))
            {
                Directory.SetCurrentDirectory(newDirectoryPath);
            }
            else
            {
                Console.WriteLine($"{Name}: {newDirectoryPath}: No such file or directory");
            }
        }
    }
}