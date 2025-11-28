namespace project_5A;

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var rules = new List<ILeadScoringRule>
        {
            new BudgetScoringRule(),
            new SourceScoringRule()
        };

        var service = new LeadScoringService();

        Console.WriteLine("=== Успішна оцінка ліда ===");

        var lead1 = new Lead
        {
            Name = "Ivan",
            Budget = 6000,
            Source = "Google"
        };

        int result = service.ScoreLead(lead1, rules);
        Console.WriteLine("Lead Score: " + result);

        Console.WriteLine("\n=== Помилка ===");

        var lead2 = new Lead
        {
            Name = "Petro",
            Budget = 0,      // Ошибка
            Source = "Facebook"
        };

        try
        {
            service.ScoreLead(lead2, rules);
        }
        catch (IncompleteLeadDataException ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
        Console.ReadKey();
    }
}
