public class Lead
{
    // Дані про ліда
    private decimal _budget;     // бюджет
    private string _source;      // джерело
    private string _name;        // ім'я ліда
    private string _email;       // email ліда

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public string Email
    {
        get { return _email; }
        set { _email = value; }
    }

    public decimal Budget
    {
        get { return _budget; }
        set { _budget = value; }
    }

    public string Source
    {
        get { return _source; }
        set { _source = value; }
    }
}