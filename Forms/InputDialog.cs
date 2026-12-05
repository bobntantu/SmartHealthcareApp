namespace SmartHealthcareApp.Forms;

internal sealed class InputDialog : Form
{
    private readonly Dictionary<string, Control> _inputs = new();
    public Dictionary<string, string> Values { get; } = new();

    public InputDialog(string title, params (string Label, string Key, string DefaultValue)[] fields)
    {
        Text = title;
        Width = 430;
        Height = 150 + fields.Length * 48;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), ColumnCount = 2, RowCount = fields.Length + 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        for (int row = 0; row < fields.Length; row++)
        {
            var field = fields[row];
            layout.Controls.Add(new Label { Text = field.Label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            var box = new TextBox { Text = field.DefaultValue, Dock = DockStyle.Fill };
            layout.Controls.Add(box, 1, row);
            _inputs[field.Key] = box;
        }

        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        var ok = new Button { Text = "Save", DialogResult = DialogResult.OK, Width = 90 };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 90 };
        buttons.Controls.Add(ok);
        buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons, 0, fields.Length);
        layout.SetColumnSpan(buttons, 2);
        Controls.Add(layout);
        AcceptButton = ok;
        CancelButton = cancel;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (DialogResult == DialogResult.OK)
            foreach (var item in _inputs)
                Values[item.Key] = item.Value.Text.Trim();
        base.OnFormClosing(e);
    }
}
