using System.Data;
using System.Text;

namespace ComputerClubAdmin;

public class MainForm : Form
{
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill, Padding = new Point(14, 6) };
    private readonly ToolStripStatusLabel status = new() { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly DataGridView workstationsGrid = Ui.MakeGrid();
    private readonly DataGridView sessionsGrid = Ui.MakeGrid();
    private readonly DataGridView bookingsGrid = Ui.MakeGrid();
    private readonly DataGridView clientsGrid = Ui.MakeGrid();
    private readonly DataGridView revenueGrid = Ui.MakeGrid();
    private readonly DataGridView historyGrid = Ui.MakeGrid();
    private readonly TextBox clientSearch = new() { Width = 240, PlaceholderText = "ФИО или телефон" };
    private readonly ComboBox bookingFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly DateTimePicker reportFrom = new() { Format = DateTimePickerFormat.Short, Width = 120 };
    private readonly DateTimePicker reportTo = new() { Format = DateTimePickerFormat.Short, Width = 120 };

    public bool Silent { get; set; }

    public MainForm()
    {
        AutoScaleMode = AutoScaleMode.None;
        Text = $"Компьютерный клуб: администрирование - {Db.Login} ({Db.RoleTitle})";
        Font = Ui.BaseFont;
        BackColor = Ui.Background;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1180, 680);
        MinimumSize = new Size(900, 500);

        tabs.TabPages.Add(BuildWorkstationsTab());
        tabs.TabPages.Add(BuildSessionsTab());
        tabs.TabPages.Add(BuildBookingsTab());
        tabs.TabPages.Add(BuildClientsTab());
        tabs.TabPages.Add(BuildReportsTab());
        tabs.SelectedIndexChanged += (_, _) => RefreshCurrent();

        var strip = new StatusStrip { SizingGrip = false, BackColor = Color.White };
        strip.Items.Add(status);
        Controls.Add(tabs);
        Controls.Add(strip);
        workstationsGrid.CellFormatting += ColorStatus;
        Shown += (_, _) => RefreshCurrent();
        Info($"Вход выполнен: {Db.Login}, роль: {Db.RoleTitle}");
        ApplyRole();
    }

    private void ApplyRole()
    {
        var readOnly = new HashSet<string> { "Обновить", "Сформировать", "Экспорт в CSV" };
        foreach (TabPage page in tabs.TabPages)
            foreach (var bar in page.Controls.OfType<FlowLayoutPanel>())
                foreach (var button in bar.Controls.OfType<Button>())
                {
                    var locked = (Db.Role == UserRole.Viewer && !readOnly.Contains(button.Text))
                        || (Db.Role != UserRole.Admin && button.Text == "Импорт из CSV");
                    if (!locked) continue;
                    button.Enabled = false;
                    button.BackColor = Color.FromArgb(229, 231, 235);
                    button.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
                }
    }

    public void SelectTab(int index)
    {
        tabs.SelectedIndex = index;
        RefreshCurrent();
    }

    private TabPage Page(string title, Control toolbar, Control content)
    {
        var page = new TabPage(title) { BackColor = Ui.Background, Padding = new Padding(14) };
        page.Controls.Add(content);
        page.Controls.Add(toolbar);
        return page;
    }

    private TabPage BuildWorkstationsTab()
    {
        var bar = Ui.MakeToolbar();
        bar.Controls.Add(Ui.MakeButton("Обновить", (_, _) => LoadWorkstations()));
        bar.Controls.Add(Ui.MakeButton("Отправить в ремонт", (_, _) => SetWorkstationStatus("repair")));
        bar.Controls.Add(Ui.MakeButton("Сделать свободным", (_, _) => SetWorkstationStatus("free")));
        return Page("Игровые места", bar, workstationsGrid);
    }

    private TabPage BuildSessionsTab()
    {
        var bar = Ui.MakeToolbar();
        bar.Controls.Add(Ui.MakeButton("Начать сеанс", (_, _) => StartSession(), primary: true));
        bar.Controls.Add(Ui.MakeButton("Завершить и оплатить", (_, _) => CloseSession()));
        bar.Controls.Add(Ui.MakeButton("Обновить", (_, _) => LoadSessions()));
        return Page("Сеансы", bar, sessionsGrid);
    }

    private TabPage BuildBookingsTab()
    {
        bookingFilter.Items.AddRange(new object[] { "Активные", "Завершённые", "Отменённые", "Все" });
        bookingFilter.SelectedIndex = 0;
        bookingFilter.SelectedIndexChanged += (_, _) => LoadBookings();
        var bar = Ui.MakeToolbar();
        bar.Controls.Add(Ui.MakeButton("Новая бронь", (_, _) => NewBooking(), primary: true));
        bar.Controls.Add(Ui.MakeButton("Отменить бронь", (_, _) => CancelBooking()));
        bar.Controls.Add(Ui.MakeLabel("Показать:"));
        bar.Controls.Add(bookingFilter);
        return Page("Бронирования", bar, bookingsGrid);
    }

    private TabPage BuildClientsTab()
    {
        clientSearch.TextChanged += (_, _) => LoadClients();
        var bar = Ui.MakeToolbar();
        bar.Controls.Add(Ui.MakeLabel("Поиск:"));
        bar.Controls.Add(clientSearch);
        bar.Controls.Add(Ui.MakeButton("Добавить клиента", (_, _) => AddClient(), primary: true));
        bar.Controls.Add(Ui.MakeButton("Импорт из CSV", (_, _) => ImportClients()));
        return Page("Клиенты", bar, clientsGrid);
    }

    private TabPage BuildReportsTab()
    {
        reportFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        reportTo.Value = DateTime.Today;
        var bar = Ui.MakeToolbar();
        bar.Controls.Add(Ui.MakeLabel("С:"));
        bar.Controls.Add(reportFrom);
        bar.Controls.Add(Ui.MakeLabel("По:"));
        bar.Controls.Add(reportTo);
        bar.Controls.Add(Ui.MakeButton("Сформировать", (_, _) => LoadReports(), primary: true));
        bar.Controls.Add(Ui.MakeButton("Экспорт в CSV", (_, _) => ExportReport()));

        revenueGrid.Dock = DockStyle.Top;
        revenueGrid.Height = 136;
        var content = new Panel { Dock = DockStyle.Fill };
        var caption = new Label { Text = "Завершённые сеансы за период", Dock = DockStyle.Top, Height = 34, TextAlign = ContentAlignment.BottomLeft, Font = new Font("Segoe UI Semibold", 10F) };
        content.Controls.Add(historyGrid);
        content.Controls.Add(caption);
        content.Controls.Add(revenueGrid);
        return Page("Отчёты", bar, content);
    }

    private void RefreshCurrent()
    {
        switch (tabs.SelectedIndex)
        {
            case 0: LoadWorkstations(); break;
            case 1: LoadSessions(); break;
            case 2: LoadBookings(); break;
            case 3: LoadClients(); break;
            case 4: LoadReports(); break;
        }
    }

    private void Fill(DataGridView grid, Func<DataTable> load)
    {
        try { grid.DataSource = load(); }
        catch (Exception error) { grid.DataSource = null; Fail(error); }
    }

    private void LoadWorkstations() => Fill(workstationsGrid, () => Db.Query(
        "SELECT code AS \"Место\", zone AS \"Зона\", cpu AS \"Процессор\", gpu AS \"Видеокарта\", monitor_hz AS \"Гц\", " +
        "status_title(status) AS \"Статус\", to_char(next_booking, 'DD.MM.YYYY HH24:MI') AS \"Ближайшая бронь\" FROM v_workstations ORDER BY workstation_id"));

    private void LoadSessions() => Fill(sessionsGrid, () => Db.Query(
        "SELECT s.session_id AS \"№\", c.full_name AS \"Клиент\", w.code AS \"Место\", t.name || ' (' || z.name || ')' AS \"Тариф\", " +
        "t.price_per_hour AS \"Цена за час\", to_char(s.started_at, 'DD.MM.YYYY HH24:MI') AS \"Начало\", " +
        "to_char(now() - s.started_at, 'HH24:MI') AS \"Длительность\", calc_session_cost(s.started_at, now()::timestamp, s.tariff_id) AS \"Стоимость сейчас\" " +
        "FROM sessions s JOIN clients c USING (client_id) JOIN workstations w USING (workstation_id) " +
        "JOIN tariffs t USING (tariff_id) JOIN zones z ON z.zone_id = t.zone_id WHERE s.ended_at IS NULL ORDER BY s.started_at"));

    private void LoadBookings()
    {
        var filter = bookingFilter.SelectedIndex switch { 1 => "completed", 2 => "cancelled", 3 => "all", _ => "active" };
        Fill(bookingsGrid, () => Db.Query(
            "SELECT b.booking_id AS \"№\", c.full_name AS \"Клиент\", c.phone AS \"Телефон\", w.code AS \"Место\", " +
            "to_char(b.start_at, 'DD.MM.YYYY HH24:MI') AS \"Начало\", to_char(b.end_at, 'DD.MM.YYYY HH24:MI') AS \"Окончание\", status_title(b.status) AS \"Статус\" " +
            "FROM bookings b JOIN clients c USING (client_id) JOIN workstations w USING (workstation_id) " +
            "WHERE @f = 'all' OR b.status = @f ORDER BY b.start_at DESC", ("f", filter)));
    }

    private void LoadClients() => Fill(clientsGrid, () => Db.Query(
        "SELECT client_id AS \"№\", full_name AS \"ФИО\", phone AS \"Телефон\", email AS \"Эл. почта\", " +
        "to_char(birth_date, 'DD.MM.YYYY') AS \"Дата рождения\", " +
        "(SELECT count(*) FROM sessions s WHERE s.client_id = c.client_id) AS \"Посещений\" " +
        "FROM clients c WHERE @q = '' OR lower(full_name) LIKE '%' || lower(@q) || '%' OR phone LIKE '%' || @q || '%' " +
        "ORDER BY full_name", ("q", clientSearch.Text.Trim())));

    private void LoadReports()
    {
        var from = DateOnly.FromDateTime(reportFrom.Value);
        var to = DateOnly.FromDateTime(reportTo.Value);
        Fill(revenueGrid, () => Db.Query(
            "SELECT zone AS \"Зона\", sessions_count AS \"Оплат\", revenue AS \"Выручка, руб.\" FROM revenue_for_period(@a, @b)",
            ("a", from), ("b", to)));
        Fill(historyGrid, () => Db.Query(
            "SELECT session_id AS \"№\", client AS \"Клиент\", workstation AS \"Место\", tariff AS \"Тариф\", " +
            "to_char(started_at, 'DD.MM.YYYY HH24:MI') AS \"Начало\", to_char(ended_at, 'DD.MM.YYYY HH24:MI') AS \"Окончание\", cost AS \"Стоимость, руб.\" " +
            "FROM v_session_history WHERE ended_at IS NOT NULL AND started_at::date BETWEEN @a AND @b ORDER BY started_at DESC",
            ("a", from), ("b", to)));
    }

    private object? Selected(DataGridView grid, string column) =>
        grid.CurrentRow?.Cells[column].Value;

    private void SetWorkstationStatus(string newStatus)
    {
        if (Selected(workstationsGrid, "Место") is not string code) { Warn("Сначала выберите игровое место."); return; }
        Run(() => Db.Execute("UPDATE workstations SET status = @s WHERE code = @c", ("s", newStatus), ("c", code)),
            $"Место {code}: статус «{(newStatus == "repair" ? "в ремонте" : "свободно")}»", LoadWorkstations);
    }

    public void StartSession()
    {
        try
        {
            using var dialog = new EditDialog("Начать сеанс");
            var client = dialog.AddCombo("Клиент", Db.Query("SELECT client_id, full_name FROM clients ORDER BY full_name"), "full_name", "client_id");
            var place = dialog.AddCombo("Игровое место", Db.Query(
                "SELECT workstation_id, code || ' (' || zone || ')' AS title FROM v_workstations WHERE status IN ('free', 'reserved') ORDER BY workstation_id"),
                "title", "workstation_id");
            var tariff = dialog.AddCombo("Тариф", Db.Query(
                "SELECT t.tariff_id, t.name || ' (' || z.name || ') - ' || t.price_per_hour || ' руб./ч' AS title FROM tariffs t JOIN zones z USING (zone_id) ORDER BY t.tariff_id"),
                "title", "tariff_id");
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            Run(() => Db.Scalar("SELECT start_session(@c, @w, @t, @e)",
                    ("c", client.SelectedValue), ("w", place.SelectedValue), ("t", tariff.SelectedValue), ("e", Db.EmployeeId)),
                "Сеанс начат", LoadSessions);
        }
        catch (Exception error) { Fail(error); }
    }

    private void CloseSession()
    {
        if (Selected(sessionsGrid, "№") is not int id) { Warn("Сначала выберите открытый сеанс."); return; }
        using var dialog = new EditDialog($"Завершение сеанса №{id}");
        var method = dialog.AddChoice("Оплата", "Карта", "Наличные", "СБП");
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        CloseSession(id, method.SelectedIndex switch { 1 => "cash", 2 => "sbp", _ => "card" });
    }

    public void CloseSession(int id, string method)
    {
        Run(() => Db.Execute("CALL close_session(@id, @m, @e)", ("id", id), ("m", method), ("e", Db.EmployeeId)),
            "", LoadSessions);
        var cost = Db.Scalar("SELECT cost FROM sessions WHERE session_id = @id AND ended_at IS NOT NULL", ("id", id));
        if (cost != null) Info($"Сеанс №{id} завершён, оплачено {cost} руб. ({MethodTitle(method)})");
    }

    private void NewBooking()
    {
        try
        {
            using var dialog = new EditDialog("Новая бронь");
            var client = dialog.AddCombo("Клиент", Db.Query("SELECT client_id, full_name FROM clients ORDER BY full_name"), "full_name", "client_id");
            var place = dialog.AddCombo("Игровое место", Db.Query("SELECT workstation_id, code FROM workstations WHERE status <> 'repair' ORDER BY workstation_id"), "code", "workstation_id");
            var start = dialog.AddDateTime("Начало", DateTime.Today.AddDays(1).AddHours(18));
            var end = dialog.AddDateTime("Окончание", DateTime.Today.AddDays(1).AddHours(20));
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            CreateBooking((int)client.SelectedValue!, (int)place.SelectedValue!, start.Value, end.Value);
        }
        catch (Exception error) { Fail(error); }
    }

    public void CreateBooking(int clientId, int workstationId, DateTime start, DateTime end)
    {
        Run(() => Db.Execute(
                "INSERT INTO bookings (client_id, workstation_id, employee_id, start_at, end_at) VALUES (@c, @w, @e, @s, @f)",
                ("c", clientId), ("w", workstationId), ("e", Db.EmployeeId), ("s", start), ("f", end)),
            "Бронь создана", LoadBookings);
    }

    private void CancelBooking()
    {
        if (Selected(bookingsGrid, "№") is not int id) { Warn("Сначала выберите бронь."); return; }
        Run(() => Db.Execute("UPDATE bookings SET status = 'cancelled' WHERE booking_id = @id AND status = 'active'", ("id", id)),
            $"Бронь №{id} отменена", LoadBookings);
    }

    private void AddClient()
    {
        using var dialog = new EditDialog("Добавить клиента");
        var name = dialog.AddText("ФИО");
        var phone = dialog.AddText("Телефон", "+7");
        var email = dialog.AddText("Эл. почта");
        var birth = dialog.AddDateTime("Дата рождения", DateTime.Today.AddYears(-18), withTime: false);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        Run(() => Db.Execute(
                "INSERT INTO clients (full_name, phone, email, birth_date) VALUES (@n, @p, NULLIF(@e, ''), @b)",
                ("n", name.Text.Trim()), ("p", phone.Text.Trim()), ("e", email.Text.Trim()), ("b", birth.Value.Date)),
            "Клиент добавлен", LoadClients);
    }

    private void ImportClients()
    {
        using var dialog = new OpenFileDialog { Filter = "Файлы CSV|*.csv" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        ImportClients(dialog.FileName);
    }

    public void ImportClients(string path)
    {
        var added = 0;
        var skipped = 0;
        try
        {
            foreach (var line in File.ReadLines(path, Encoding.UTF8).Skip(1))
            {
                var parts = line.Split(';');
                if (parts.Length < 4) { skipped++; continue; }
                added += Db.Execute(
                    "INSERT INTO clients (full_name, phone, email, birth_date) VALUES (@n, @p, NULLIF(@e, ''), to_date(@b, 'DD.MM.YYYY')) ON CONFLICT DO NOTHING",
                    ("n", parts[0].Trim()), ("p", parts[1].Trim()), ("e", parts[2].Trim()), ("b", parts[3].Trim()));
            }
            Info($"Импорт завершён: добавлено {added}, пропущено строк {skipped}, дубликаты по телефону не загружены");
            LoadClients();
        }
        catch (Exception error) { Fail(error); }
    }

    private void ExportReport()
    {
        using var dialog = new SaveFileDialog { Filter = "Файлы CSV|*.csv", FileName = $"Сеансы {reportFrom.Value:dd.MM.yyyy}-{reportTo.Value:dd.MM.yyyy}.csv" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        ExportReport(dialog.FileName);
    }

    public void ExportReport(string path)
    {
        if (historyGrid.DataSource is not DataTable table) { Warn("Сначала сформируйте отчёт."); return; }
        var lines = new List<string> { string.Join(";", table.Columns.Cast<DataColumn>().Select(c => c.ColumnName)) };
        lines.AddRange(table.Rows.Cast<DataRow>().Select(r => string.Join(";", r.ItemArray.Select(v => v?.ToString()?.Replace(";", ",")))));
        File.WriteAllLines(path, lines, new UTF8Encoding(true));
        Info($"Выгружено строк: {table.Rows.Count}, файл {Path.GetFileName(path)}");
    }

    private void Run(Func<object?> action, string done, Action reload)
    {
        try
        {
            action();
            if (done.Length > 0) Info(done);
            reload();
        }
        catch (Exception error) { Fail(error); }
    }

    private void ColorStatus(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (workstationsGrid.Columns[e.ColumnIndex].Name != "Статус" || e.Value is not string value || e.CellStyle is null) return;
        e.CellStyle.ForeColor = value switch
        {
            "свободно" => Ui.Success,
            "занято" => Ui.Danger,
            "забронировано" => Ui.Accent,
            _ => Color.FromArgb(146, 64, 14)
        };
        e.CellStyle.Font = new Font("Segoe UI Semibold", 10F);
    }

    private static string MethodTitle(string method) => method switch
    {
        "cash" => "наличные",
        "sbp" => "СБП",
        _ => "карта"
    };

    private void Info(string text) { status.ForeColor = Ui.Success; status.Text = text; }

    private void Warn(string text)
    {
        status.ForeColor = Ui.Danger;
        status.Text = text;
        if (!Silent) MessageBox.Show(this, text, "Компьютерный клуб", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void Fail(Exception error) => Warn("Ошибка: " + Db.Explain(error));
}
