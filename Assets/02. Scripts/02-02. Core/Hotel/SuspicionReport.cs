using System.Collections.Generic;

public class SuspicionReport
{
    public SuspicionReport(List<SuspicionViolation> violations)
    {
        Violations = violations;
        foreach (SuspicionViolation violation in violations)
        {
            Total += violation.Points;
        }
    }

    public IReadOnlyList<SuspicionViolation> Violations { get; }
    public int Total { get; }
}
