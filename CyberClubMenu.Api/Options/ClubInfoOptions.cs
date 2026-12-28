namespace CyberClubMenu.Api.Options;

/// <summary>Секция конфигурации "Club" из appsettings.json.</summary>
public class ClubInfoOptions
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Tagline { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Schedule { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string SocialLink { get; set; } = string.Empty;

    public string[] PaymentMethods { get; set; } = Array.Empty<string>();

    public string MapUrl { get; set; } = string.Empty;

    public string HardwareStandard { get; set; } = string.Empty;

    public string HardwareVip { get; set; } = string.Empty;
}
