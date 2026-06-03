namespace Lab31;

public sealed class ProcessRow
{
    public int Id { get; set; }

    public string ProcessName { get; set; } = "";

    public string MachineName { get; set; } = "";

    public string MainWindowTitle { get; set; } = "";

    public int ThreadsCount { get; set; }

    public double WorkingSetMb { get; set; }

    public double VirtualMemoryMb { get; set; }

    public string StartTime { get; set; } = "";

    public string FileName { get; set; } = "";
}