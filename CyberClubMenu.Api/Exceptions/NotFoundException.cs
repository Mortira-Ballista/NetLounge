namespace CyberClubMenu.Api.Exceptions;

/// <summary>Запрашиваемый ресурс не найден (HTTP 404).</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
