namespace CyroAuthAPI;

public class User
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Rank { get; set; } = "Civilian"; // CyroTech evrenine uygun rol ismi
}