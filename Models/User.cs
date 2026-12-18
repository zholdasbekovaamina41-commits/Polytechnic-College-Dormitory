namespace CollegeDormitory.Models;
public class User
{
    public int UserID { get; set; }
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "Administrator";
}
