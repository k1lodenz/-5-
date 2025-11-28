namespace project_5A;

using System;
using System.Collections.Generic;

public class LeadScoringService
{
    public int ScoreLead(Lead lead, List<ILeadScoringRule> rules)
    {
        if (lead.Budget <= 0)
            throw new IncompleteLeadDataException("Не вказано бюджет.");

        if (string.IsNullOrWhiteSpace(lead.Source))
            throw new IncompleteLeadDataException("Не вказано джерело.");

        int total = 0;

        foreach (var rule in rules)
        {
            total += rule.CalculateScore(lead);
        }

        return total;
    }
}
