namespace ToursApp.Shopping.Application.Interfaces;

public class UserInfo
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public decimal BonusPoints { get; set; }
}