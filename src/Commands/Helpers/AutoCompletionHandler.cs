using ReadLineReboot;
using Utils;

namespace Commands.Helpers
{
    public class AutoCompletionHandler : IAutoCompleteHandler
    {
        public char[] Separators { get; set; }

        private string[] builtinCommands = ["echo", "exit"];
        private string? lastText = null;

        public AutoCompletionHandler()
        {
            Separators = "abcdefghijklmnopqrstuvwxyz".ToArray();
        }

        public string[] GetSuggestions(string text, int index)
        {
            string[] matches = GetMatches(text);
            bool isDoubleTab = lastText == text;
            lastText = text;

            if (matches.Length == 0)
            {
                Console.Beep();
            }

            if (matches.Length > 1)
            {
                if (!isDoubleTab)
                {
                    Console.Beep();
                    return [];
                }

                Console.Write("\n");
                Console.Write(string.Join("  ", matches) + "\n");

                Console.Write("$ ");
                ReadLine.KeyHandler.RewriteCurrentLine();

                return [];
            }
            else
            {
                matches = matches
                    .Select(c => c.Substring(text.Length) + " ")
                    .ToArray();
            }

            return matches;
        }

        private string[] GetMatches(string text)
        {
            return builtinCommands
                .Concat(
                    PathHelper.ListCommands()
                        .Select(c => c.Name)
                )
                .Distinct()
                .Where(c => c.StartsWith(text))
                .OrderBy(c => c)
                .ToArray();
        }

        public static void AutoComplete()
        {
            ReadLine.KeyHandler.WriteNewString("Doing auto-complete...");
        }
    }
}