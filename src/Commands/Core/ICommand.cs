namespace Commands.Core
{
    public interface ICommand
    {
        string CommandText { get; }
        string SummaryText { get; }
        void Handle();
    }
}