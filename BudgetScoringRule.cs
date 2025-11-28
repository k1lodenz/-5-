namespace project_5A;

public class BudgetScoringRule : ILeadScoringRule
{
    public int CalculateScore(Lead lead)
    {
        if (lead.Budget > 5000)
            return 30;

        if (lead.Budget > 1000)
            return 15;

        return 5;
    }
}
