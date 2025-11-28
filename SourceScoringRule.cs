namespace project_5A;

public class SourceScoringRule : ILeadScoringRule
{
    public int CalculateScore(Lead lead)
    {
        if (lead.Source == "Google")
            return 20;

        if (lead.Source == "Facebook")
            return 10;

        return 5;
    }
}