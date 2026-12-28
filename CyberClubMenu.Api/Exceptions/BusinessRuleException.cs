namespace CyberClubMenu.Api.Exceptions;

/// <summary>Запрос нарушает бизнес-правило (HTTP 400).</summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
