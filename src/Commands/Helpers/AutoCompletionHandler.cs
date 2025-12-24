namespace Commands.Helpers
{
    public class AutoCompletionHandler : IAutoCompleteHandler
    {
        public char[] Separators { get; set; }

        private string[] commands = ["echo", "exit"];

        public AutoCompletionHandler()
        {
            Separators = "abcdefghijklmnopqrstuvwxyz".ToArray();
        }

        public string[] GetSuggestions(string text, int index)
        {
            var suggestions = commands
                .Where(c => c.StartsWith(text))
                .Select(c => c.Substring(text.Length) + " ")
                .ToArray();

            if (suggestions.Length == 0)
            {
                Console.Write('\x07');
            }

            return suggestions;
        }
    }
}