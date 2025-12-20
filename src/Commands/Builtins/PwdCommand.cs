using Commands.Core;

namespace Commands.Builtins
{
    public class PwdCommand : ICommand
    {
        public string Name => "pwd";

        public string Arguments { get; }

        public string Summary => $"{Name} is a shell builtin";

        public PwdCommand()
        {
            Arguments = string.Empty;
        }

        public void Handle()
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            Console.WriteLine(currentDirectory);
        }
    }
}