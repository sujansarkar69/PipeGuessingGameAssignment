using System.Diagnostics;

public class AgentHandler
{
    public Process Process { get; set; }
    public Stopwatch Stopwatch { get; set; }

    public AgentHandler(Process process)
    {
        Process = process;
        Stopwatch = new Stopwatch();
    }
}