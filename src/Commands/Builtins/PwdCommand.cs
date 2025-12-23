using Commands.Core;
using Helpers;

namespace Commands.Builtins
{
    public class PwdCommand : ICommand
    {
        public string Name => "pwd";
        public IEnumerable<string> Arguments { get; }
        public string Summary => $"{Name} is a shell builtin";

        public PwdCommand()
        {
            Arguments = new List<string>();
        }

        public void Handle()
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            Console.WriteLine(currentDirectory);
        }
    }
}