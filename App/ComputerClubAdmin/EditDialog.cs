using System.Data;

namespace ComputerClubAdmin;

public class EditDialog : Form
{
    private readonly TableLayoutPanel fields = new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        ColumnCount = 2,
        Padding = new Padding(20, 20, 20, 8)
    };

    public EditDialog(string title)
    {
        AutoScaleMode = AutoScaleMode.None;
        Text = title;
        Font = Ui.BaseFont;
        BackColor = Ui.Background;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(20, 4, 20, 16) };
        var ok = Ui.MakeButton("Сохранить", (_, _) => { DialogResult = DialogResult.OK; }, primary: true);
        buttons.Controls.Add(ok);
        buttons.Controls.Add(Ui.MakeButton("Отмена", (_, _) => { DialogResult = DialogResult.Cancel; }));
        Controls.Add(buttons);
        Controls.Add(fields);
        AcceptButton = ok;
    }

    private T Add<T>(string caption, T control) where T : Control
    {
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 0, 0, 10);
        fields.Controls.Add(new Label { Text = caption, AutoSize = true, Margin = new Padding(0, 4, 12, 0) });
        fields.Controls.Add(control);
        return control;
    }

    public TextBox AddText(string caption, string value = "") => Add(caption, new TextBox { Text = value });

    public DateTimePicker AddDateTime(string caption, DateTime value, bool withTime = true) =>
        Add(caption, new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = withTime ? "dd.MM.yyyy HH:mm" : "dd.MM.yyyy",
            Value = value
        });

    public ComboBox AddCombo(string caption, DataTable source, string display, string value)
    {
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        combo.DataSource = source;
        combo.DisplayMember = display;
        combo.ValueMember = value;
        return Add(caption, combo);
    }

    public ComboBox AddChoice(string caption, params string[] items)
    {
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        combo.Items.AddRange(items);
        combo.SelectedIndex = 0;
        return Add(caption, combo);
    }
}
