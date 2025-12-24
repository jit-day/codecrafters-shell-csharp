namespace Helpers
{
    public class ShellWriter
    {
        public static string[] RedirectionOperators = new[] { ">", "1>", "2>", ">>", "1>>", "2>>" };

        private RedirectionMode redirectionMode;

        public ShellWriter(IEnumerable<string> arguments)
        {
            for (int i = 0; i < arguments.Count() - 1; ++i)
            {
                string argument = arguments.ElementAt(i);

                if (argument == ">" || argument == "1>")
                {
                    redirectionMode = RedirectionMode.Create;
                    RedirectOutputTo = arguments.ElementAt(i + 1);
                }
                else if (argument == "2>")
                {
                    redirectionMode = RedirectionMode.Create;
                    RedirectErrorTo = arguments.ElementAt(i + 1);
                }
                else if (argument == ">>" || argument == "1>>")
                {
                    redirectionMode = RedirectionMode.Append;
                    RedirectOutputTo = arguments.ElementAt(i + 1);
                }
                else if (argument == "2>>")
                {
                    redirectionMode = RedirectionMode.Append;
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
                    WriteToFile(RedirectErrorTo, error);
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
                    WriteToFile(RedirectOutputTo, output);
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

        private void WriteToFile(string path, string content)
        {
            if (redirectionMode == RedirectionMode.Create)
            {
                File.WriteAllText(path, content);
            }
            else
            {
                File.AppendAllText(path, content);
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

        private enum RedirectionMode
        {
            Create,
            Append
        }
    }
}