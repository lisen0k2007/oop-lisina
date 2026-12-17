using System.Windows.Forms;

namespace Battleship.App;

public static class Prompt
{
    public static string? Show(string title, string label, string def)
    {
        using var f = new Form
        {
            Text = title,
            Width = 340,
            Height = 150,
            StartPosition = FormStartPosition.CenterParent
        };
        var l = new Label { Text = label, Left = 10, Top = 15, Width = 300 };
        var tb = new TextBox { Text = def, Left = 10, Top = 45, Width = 300 };
        var ok = new Button { Text = "OK", Left = 145, Top = 80, DialogResult = DialogResult.OK };
        f.Controls.AddRange(new Control[] { l, tb, ok });
        f.AcceptButton = ok;
        return f.ShowDialog() == DialogResult.OK ? tb.Text : null;
    }
}