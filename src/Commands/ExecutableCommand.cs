using System.Diagnostics;
using Commands.Core;

namespace Commands
{
    public class ExecutableCommand : ICommand
    {
        public string Name { get; }
        public IEnumerable<string> Arguments { get; }

        public string Summary => $"{Name} is {filePath}";

        private string filePath;

        public ExecutableCommand(string name, string filePath, IEnumerable<string> arguments)
        {
            this.filePath = filePath;
            Name = name;
            Arguments = arguments;
        }

        public void Handle()
        {
            var process = Process.Start(new ProcessStartInfo(Name, Arguments)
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
                    Console.Write(error);
                }    
                else
                {
                    Console.Write(output);
                }
            }
        }
    }
}