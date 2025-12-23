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
            try
            {
                CreateRedirectionFilesIfRequired();

                if (!string.IsNullOrEmpty(RedirectErrorTo))
                {
                    File.WriteAllText(RedirectErrorTo!, error);
                }
                else
                {
                    Console.Write(error);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void WriteOutput(string output)
        {
            try
            {
                CreateRedirectionFilesIfRequired();

                if (!string.IsNullOrEmpty(RedirectOutputTo))
                {
                    File.WriteAllText(RedirectOutputTo!, output);
                }
                else
                {
                    Console.Write(output);
                }
            }
            catch (Exception ex)
            {
                WriteError(ex.Message + Environment.NewLine);
            }
        }

        private void CreateRedirectionFilesIfRequired()
        {
            if (!string.IsNullOrEmpty(RedirectOutputTo))
            {
                CreateFileIfNotExists(RedirectOutputTo);
            }

            if (!string.IsNullOrEmpty(RedirectErrorTo))
            {
                CreateFileIfNotExists(RedirectErrorTo);
            }
        }

        private void CreateFileIfNotExists(string path)
        {
            if (!File.Exists(path))
            {
                using var _ = File.Create(path);
            }
        }
    }
}