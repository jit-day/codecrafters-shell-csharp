using Commands.Core;

namespace Commands
{
    public class ExecutableCommand : ICommand
    {
        public string Name { get; }
        public string Arguments { get; }

        public string Summary => $"{Name} is {filePath}";

        private string filePath;

        public ExecutableCommand(string name, string filePath, string arguments)
        {
            this.filePath = filePath;
            Name = name;
            Arguments = arguments;
        }

        public void Handle()
        {
            // Do nothing for now
        }
    }
}