public class Job
{
    public int Id { get; set; }

    public int ServiceTime { get; set; }
    public int ThinkingTime { get; set; } 

    public int FirstStartTime { get; set; } = -1;

    public int StartTime { get; set; }

    public int EndTime { get; set; }

    public int RemainingTime { get; set; }

    public int ResponseTime
    {
        get { return EndTime - ThinkingTime; }
    }

    public int WaitingTime
    {
        get { return FirstStartTime - ThinkingTime; }
    }
}
