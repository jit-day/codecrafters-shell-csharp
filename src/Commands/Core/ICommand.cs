namespace Commands.Core
{
    public interface ICommand
    {
        string Name { get; }
        IEnumerable<string> Arguments { get; }
        string Summary { get; }
        void Handle();
    }
}