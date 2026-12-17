namespace ComputerClubAdmin;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length > 0 && args[0] == "--shots")
        {
            Screenshots.Run(args.Skip(1).ToArray());
            return;
        }
        using var login = new LoginForm();
        if (login.ShowDialog() != DialogResult.OK) return;
        Application.Run(new MainForm());
    }
}
