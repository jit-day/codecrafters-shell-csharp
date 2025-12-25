using ReadLineReboot;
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
            string[] matches = GetMatches(text);
            return matches;
        }

        private string[] GetMatches(string text)
        {
            return builtinCommands
                .Concat(
                    PathHelper.ListCommands()
                        .Select(c => c.Name)
                )
                .Where(c => c.StartsWith(text))
                .Select(c => c.Substring(text.Length) + " ")
                .OrderBy(c => c)
                .ToArray();
        }
    }
}