using System.Linq;
using Utils;

namespace Commands.Helpers
{
    public class AutoCompletionHandler : IAutoCompleteHandler
    {
        public char[] Separators { get; set; }

        private string[] builtinCommands = ["echo", "exit"];

        public AutoCompletionHandler()
        {
            Separators = "abcdefghijklmnopqrstuvwxyz".ToArray();
        }

        public string[] GetSuggestions(string text, int index)
        {
            var suggestions = builtinCommands
                .Concat(
                    PathHelper.ListCommands()
                        .Select(c => c.Name)
                )
                .Where(c => c.StartsWith(text))
                .Select(c => c.Substring(text.Length) + " ")
                .OrderBy(c => c)
                .ToArray();

            if (suggestions.Length == 0)
            {
                Console.Write('\x07');
            }

            return suggestions;
        }
    }
}