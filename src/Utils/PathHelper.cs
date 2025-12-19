namespace Utils
{
    public static class PathHelper
    {
        public static IEnumerable<string> ListDirectories()
        {
            string? paths = Environment.GetEnvironmentVariable("PATH");

            if (paths == null)
                yield break;

            paths = paths.Trim('"');
            string[] dirs = paths.Split(Path.PathSeparator);

            foreach (string dir in dirs)
            {
                yield return dir;
            }
        }
    }
}