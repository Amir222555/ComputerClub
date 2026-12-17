using System.Data;
using Npgsql;

namespace ComputerClubAdmin;

public enum UserRole { Admin, Operator, Viewer, Unknown }

public static class Db
{
    private static string connectionString = "";

    public static string Login { get; private set; } = "";
    public static UserRole Role { get; private set; } = UserRole.Unknown;
    public static int? EmployeeId { get; private set; }

    public static string RoleTitle => Role switch
    {
        UserRole.Admin => "администратор",
        UserRole.Operator => "оператор",
        UserRole.Viewer => "просмотр",
        _ => "неизвестно"
    };

    public static void Connect(string host, string login, string password)
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = host,
            Port = 5432,
            Database = "computer_club",
            Username = login,
            Password = password,
            Timeout = 5
        };
        connectionString = builder.ConnectionString;
        Login = login;
        Role = DetectRole();
        EmployeeId = Role == UserRole.Viewer ? null : Scalar("SELECT employee_id FROM employees WHERE db_login = current_user") as int?;
    }

    private static UserRole DetectRole()
    {
        if (IsMember("club_admin")) return UserRole.Admin;
        if (IsMember("club_operator")) return UserRole.Operator;
        if (IsMember("club_viewer")) return UserRole.Viewer;
        return UserRole.Unknown;
    }

    private static bool IsMember(string role) =>
        Scalar("SELECT pg_has_role(current_user, @r, 'MEMBER')", ("r", role)) is true;

    public static NpgsqlConnection Open()
    {
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    public static DataTable Query(string sql, params (string Name, object? Value)[] args)
    {
        using var connection = Open();
        using var command = Build(connection, sql, args);
        using var reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    public static object? Scalar(string sql, params (string Name, object? Value)[] args)
    {
        using var connection = Open();
        using var command = Build(connection, sql, args);
        var result = command.ExecuteScalar();
        return result is DBNull ? null : result;
    }

    public static int Execute(string sql, params (string Name, object? Value)[] args)
    {
        using var connection = Open();
        using var command = Build(connection, sql, args);
        return command.ExecuteNonQuery();
    }

    private static NpgsqlCommand Build(NpgsqlConnection connection, string sql, (string Name, object? Value)[] args)
    {
        var command = new NpgsqlCommand(sql, connection);
        foreach (var (name, value) in args)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command;
    }

    public static string Explain(Exception error) => error switch
    {
        PostgresException pg when pg.SqlState is "28P01" or "28000" => "неверный логин или пароль.",
        PostgresException pg when pg.SqlState == "42501" => "Нет доступа: у вашей роли нет прав на это действие.",
        PostgresException pg => pg.MessageText,
        _ => error.Message
    };
}
