namespace project_5A;

using System;

public class IncompleteLeadDataException : Exception
{
    public IncompleteLeadDataException(string message)
        : base(message)
    {
    }
}
