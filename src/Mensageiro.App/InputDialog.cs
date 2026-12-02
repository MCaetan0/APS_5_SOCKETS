namespace Mensageiro.App;

public static class InputDialog
{
    public static string? Prompt(IWin32Window? owner, string title, string prompt, string defaultValue = "")
    {
        using var form = new Form
        {
            Text = title,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(420, 140),
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false
        };

        var label = new Label
        {
            Text = prompt,
            Location = new Point(12, 12),
            Size = new Size(396, 40)
        };

        var box = new TextBox
        {
            Text = defaultValue,
            Location = new Point(12, 56),
            Size = new Size(396, 27)
        };

        var ok = new Button
        {
            Text = "OK",
            DialogResult = DialogResult.OK,
            Location = new Point(232, 96),
            Size = new Size(85, 28)
        };

        var cancel = new Button
        {
            Text = "Cancelar",
            DialogResult = DialogResult.Cancel,
            Location = new Point(323, 96),
            Size = new Size(85, 28)
        };

        form.Controls.Add(label);
        form.Controls.Add(box);
        form.Controls.Add(ok);
        form.Controls.Add(cancel);
        form.AcceptButton = ok;
        form.CancelButton = cancel;

        return form.ShowDialog(owner) == DialogResult.OK ? box.Text : null;
    }
}
