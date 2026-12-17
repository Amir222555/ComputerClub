namespace ComputerClubAdmin;

internal static class Screenshots
{
    public static void Run(string[] args)
    {
        var folder = args[0];
        var login = args[1];
        var password = Environment.GetEnvironmentVariable("CLUB_PASSWORD") ?? "";
        var scenario = args.Length > 2 ? args[2] : "tabs";
        Directory.CreateDirectory(folder);

        using var loginForm = new LoginForm();
        loginForm.Prefill(login, password);
        loginForm.Show();
        Save(loginForm, Path.Combine(folder, $"Login {login}.png"));
        if (!loginForm.SignIn()) { Save(loginForm, Path.Combine(folder, $"Login failed {login}.png")); return; }
        loginForm.Hide();

        using var main = new MainForm { Silent = true };
        main.Show();
        Application.DoEvents();
        switch (scenario)
        {
            case "tabs":
                for (var i = 0; i < 5; i++)
                {
                    main.SelectTab(i);
                    Save(main, Path.Combine(folder, $"{login} tab {i}.png"));
                }
                break;
            case "overlap":
                main.SelectTab(2);
                main.CreateBooking(9, 3, new DateTime(2026, 12, 16, 18, 30, 0), new DateTime(2026, 12, 16, 20, 0, 0));
                Save(main, Path.Combine(folder, $"{login} overlap.png"));
                break;
            case "import":
                main.SelectTab(3);
                main.ImportClients(args[3]);
                Save(main, Path.Combine(folder, $"{login} import.png"));
                break;
            case "export":
                main.SelectTab(4);
                main.ExportReport(args[3]);
                Save(main, Path.Combine(folder, $"{login} export.png"));
                break;
            case "close":
                main.SelectTab(1);
                main.CloseSession(int.Parse(args[3]), "card");
                Save(main, Path.Combine(folder, $"{login} close.png"));
                break;
        }
    }

    private static void Save(Form form, string path)
    {
        for (var i = 0; i < 5; i++) { Application.DoEvents(); Thread.Sleep(60); }
        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
        bitmap.Save(path, System.Drawing.Imaging.ImageFormat.Png);
    }
}
