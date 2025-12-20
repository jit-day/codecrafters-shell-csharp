namespace Commands.Core
{
    public interface ICommand
    {
        string Name { get; }
        string Arguments { get; }
        string Summary { get; }
        void Handle();
    }
}