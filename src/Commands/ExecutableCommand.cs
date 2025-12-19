using Commands.Core;

namespace Commands
{
    public class ExecutableCommand : ICommand
    {
        public string CommandText { get; }

        public string SummaryText => $"{CommandText} is {filePath}";

        private string filePath;

        public ExecutableCommand(string commandText, string filePath)
        {
            this.filePath = filePath;
            CommandText = commandText;
        }

        public void Handle()
        {
            // Do nothing for now
        }
    }
}