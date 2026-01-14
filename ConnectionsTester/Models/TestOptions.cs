namespace ConnectionsTester.Models;

public class TestOptions
{
    public string InputFile { get; set; } = "conn-test.xlsx";
    public string OutputFile { get; set; } = "conn-test-results.xlsx";
    public bool Parallel { get; set; } = true;
    public bool TestHostNames { get; set; } = true;
    public int TimeoutSeconds { get; set; } = 5;
}
