namespace Helpers
{
    public class ShellWriter
    {
        public static string[] RedirectionOperators = new[] { ">", "1>", "2>" };

        public ShellWriter(IEnumerable<string> arguments)
        {
            for (int i = 0; i < arguments.Count(); ++i)
            {
                string argument = arguments.ElementAt(i);
                if (i + 1 < arguments.Count() && (argument == ">" || argument == "1>"))
                {
                    RedirectOutputTo = arguments.ElementAt(i + 1);
                }

                if (i + 1 < arguments.Count() && argument == "2>")
                {
                    RedirectErrorTo = arguments.ElementAt(i + 1);
                }
            }
        }

        public string? RedirectOutputTo { get; set; }
        public string? RedirectErrorTo { get; set; }

        public void WriteError(string error)
        {
            if (!string.IsNullOrEmpty(RedirectErrorTo))
            {
                try
                {
                    File.WriteAllText(RedirectErrorTo!, error);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.Write(error);
            }
        }

        public void WriteOutput(string output)
        {
            if (!string.IsNullOrEmpty(RedirectOutputTo))
            {
                try
                {
                    File.WriteAllText(RedirectOutputTo!, output);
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