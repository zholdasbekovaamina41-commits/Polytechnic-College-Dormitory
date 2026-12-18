using CollegeDormitory.Data;
using CollegeDormitory.Forms;

namespace CollegeDormitory;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            if (!db.Users.Any())
                db.Users.Add(new Models.User { Login = "admin", Password = "12345", Role = "Administrator" });
            db.SaveChanges();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Деректер қорына қосылу мүмкін болмады.\n" + ex.Message,
                "Қосылу қатесі", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        Application.Run(new LoginForm());
    }
}
