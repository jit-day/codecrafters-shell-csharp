using System.Diagnostics;
using Commands.Core;
using Helpers;

namespace Commands
{
    public class ExecutableCommand : ICommand
    {
        public string Name { get; }
        public IEnumerable<string> Arguments { get; }
        public string Summary => $"{Name} is {ExecutableFile}";
        public string ExecutableFile;

        private ShellWriter shellWriter;

        public ExecutableCommand(string name, string filePath, IEnumerable<string> arguments)
        {
            ExecutableFile = filePath;
            Name = name;
            Arguments = arguments;

            shellWriter = new ShellWriter(arguments);
        }

        public void Handle()
        {
            var arguments = Arguments.TakeWhile(arg => !ShellWriter.RedirectionOperators.Contains(arg));

            var process = Process.Start(new ProcessStartInfo(Name, arguments)
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            });

            if (process != null)
            {
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                if (!string.IsNullOrEmpty(error))
                {
                    shellWriter.WriteError(error);
                }

                if (!string.IsNullOrEmpty(output))
                {
                    shellWriter.WriteOutput(output);
                }
            }
        }
    }

    public record ExecutableCommandRef(string Name, string FilePath);
}