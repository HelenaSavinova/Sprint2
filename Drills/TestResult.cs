
class TestResult
{
    public string Name {get; set;}
    public bool IsPassed {get; set;}
    public int DurationMs { get; set; }

public TestResult(string name, bool isPassed, int durationMs)
    {
        Name = name;
        IsPassed = isPassed;
        DurationMs = durationMs;
    }


}