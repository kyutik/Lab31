using System.Text;

namespace Lab31;

public sealed class TextViewerForm : Form
{
    private readonly TextBox textBox = new();
    private readonly Button saveButton = new();

    public TextViewerForm(string title, string text)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(760, 520);
        Size = new Size(950, 650);

        BuildInterface();

        textBox.Text = text;
        textBox.SelectionStart = 0;
        textBox.SelectionLength = 0;
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            ColumnCount = 1,
            RowCount = 2
        };

        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        Controls.Add(root);

        textBox.Multiline = true;
        textBox.ReadOnly = true;
        textBox.ScrollBars = ScrollBars.Both;
        textBox.WordWrap = false;
        textBox.Dock = DockStyle.Fill;
        textBox.Font = new Font("Consolas", 10f);

        saveButton.Text = "Зберегти у файл";
        saveButton.Width = 150;
        saveButton.Height = 32;
        saveButton.Anchor = AnchorStyles.Right;
        saveButton.Click += SaveButton_Click;

        var bottomPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };

        bottomPanel.Controls.Add(saveButton);

        root.Controls.Add(textBox, 0, 0);
        root.Controls.Add(bottomPanel, 0, 1);
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Зберегти інформацію",
            Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*",
            FileName = "process-info.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        File.WriteAllText(dialog.FileName, textBox.Text, Encoding.UTF8);

        MessageBox.Show(
            "Інформацію збережено.",
            "Збереження",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}