namespace ComputerClubAdmin;

public class LoginForm : Form
{
    private readonly TextBox hostBox = new() { Text = "localhost", Width = 260 };
    private readonly TextBox loginBox = new() { Width = 260 };
    private readonly TextBox passwordBox = new() { Width = 260, UseSystemPasswordChar = true };
    private readonly Label errorLabel = new() { ForeColor = Ui.Danger, AutoSize = true, MaximumSize = new Size(260, 0) };

    public LoginForm()
    {
        AutoScaleMode = AutoScaleMode.None;
        Text = "Компьютерный клуб: вход";
        Font = Ui.BaseFont;
        BackColor = Ui.Background;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(360, 360);

        var layout = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(40, 28, 40, 20),
            WrapContents = false
        };
        layout.Controls.Add(new Label { Text = "Компьютерный клуб", Font = Ui.TitleFont, AutoSize = true, Margin = new Padding(0, 0, 0, 16) });
        AddField(layout, "Сервер", hostBox);
        AddField(layout, "Логин БД", loginBox);
        AddField(layout, "Пароль", passwordBox);
        var signIn = Ui.MakeButton("Войти", (_, _) => SignIn(), primary: true);
        signIn.Margin = new Padding(0, 6, 0, 8);
        layout.Controls.Add(signIn);
        layout.Controls.Add(errorLabel);
        Controls.Add(layout);
        AcceptButton = signIn;
    }

    private static void AddField(Control parent, string caption, Control box)
    {
        parent.Controls.Add(new Label { Text = caption, AutoSize = true, Margin = new Padding(0, 0, 0, 2) });
        box.Margin = new Padding(0, 0, 0, 12);
        parent.Controls.Add(box);
    }

    public void Prefill(string login, string password)
    {
        loginBox.Text = login;
        passwordBox.Text = password;
    }

    public bool SignIn()
    {
        try
        {
            Db.Connect(hostBox.Text.Trim(), loginBox.Text.Trim(), passwordBox.Text);
            DialogResult = DialogResult.OK;
            return true;
        }
        catch (Exception error)
        {
            errorLabel.Text = "Не удалось войти: " + Db.Explain(error);
            return false;
        }
    }
}
