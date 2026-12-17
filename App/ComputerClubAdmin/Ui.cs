namespace ComputerClubAdmin;

public static class Ui
{
    public static readonly Color Background = Color.FromArgb(246, 247, 249);
    public static readonly Color Accent = Color.FromArgb(37, 99, 235);
    public static readonly Color Danger = Color.FromArgb(185, 28, 28);
    public static readonly Color Success = Color.FromArgb(21, 128, 61);
    public static readonly Font BaseFont = new("Segoe UI", 10F);
    public static readonly Font TitleFont = new("Segoe UI Semibold", 14F);

    public static Button MakeButton(string text, EventHandler onClick, bool primary = false)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Padding = new Padding(10, 4, 10, 4),
            Margin = new Padding(0, 0, 8, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = primary ? Accent : Color.White,
            ForeColor = primary ? Color.White : Color.FromArgb(31, 41, 55),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderColor = primary ? Accent : Color.FromArgb(209, 213, 219);
        button.Click += onClick;
        return button;
    }

    public static DataGridView MakeGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 34,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            GridColor = Color.FromArgb(229, 231, 235)
        };
        grid.RowTemplate.Height = 28;
        grid.DataBindingComplete += (_, _) => { grid.ClearSelection(); grid.CurrentCell = null; };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        return grid;
    }

    public static FlowLayoutPanel MakeToolbar() => new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        Padding = new Padding(0, 0, 0, 10),
        WrapContents = false
    };

    public static Label MakeLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Margin = new Padding(0, 7, 6, 0)
    };
}
