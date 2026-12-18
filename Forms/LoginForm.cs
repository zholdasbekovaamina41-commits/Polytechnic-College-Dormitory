using CollegeDormitory.Data;

namespace CollegeDormitory.Forms;

public class LoginForm : Form
{
    TextBox login = new() { PlaceholderText = "Логин", Width = 240 };
    TextBox password = new() { PlaceholderText = "Құпия сөз", Width = 240, UseSystemPasswordChar = true };

    public LoginForm()
    {
        Text = "Polytechnic College Dormitory — Жүйеге кіру";
        Width = 390; Height = 290; StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 252);
        var title = new Label { Text = "POLYTECHNIC COLLEGE DORMITORY", Font = new Font("Segoe UI", 17, FontStyle.Bold),
            AutoSize = true, Left = 65, Top = 28, ForeColor = Color.FromArgb(37, 67, 112) };
        var btn = new Button { Text = "Кіру", Width = 240, Height = 38, Left = 65, Top = 165,
            BackColor = Color.FromArgb(43, 93, 160), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        login.Left = password.Left = 65; login.Top = 90; password.Top = 125;
        btn.Click += (_, _) =>
        {
            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(x => x.Login == login.Text && x.Password == password.Text);
            if (user == null) { MessageBox.Show("Логин немесе құпия сөз қате!"); return; }
            Hide();
            using var main = new MainForm();
            main.ShowDialog();
            Close();
        };
        Controls.AddRange([title, login, password, btn]);
    }
}
