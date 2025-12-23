namespace Helpers
{
    public class ShellWriter
    {
        public static string[] RedirectionOperators = new[] { ">", "1>" };

        public ShellWriter(IEnumerable<string> arguments)
        {
            for (int i = 0; i < arguments.Count(); ++i)
            {
                string argument = arguments.ElementAt(i);
                if (i + 1 < arguments.Count() && (argument == ">" || argument == "1>"))
                {
                    RedirectTo = arguments.ElementAt(i + 1);
                }
            }
        }

        public string? RedirectTo { get; set; }

        public void WriteError(string error)
        {
            Console.Write(error);
        }

        public void WriteOutput(string output)
        {
            if (!string.IsNullOrEmpty(RedirectTo))
            {
                try
                {
                    File.WriteAllText(RedirectTo!, output);
                }
                catch (Exception ex)
                {
                    WriteError(ex.Message + Environment.NewLine);
                }
            }
            else
            {
                Console.Write(output);
            }
        }
    }
}