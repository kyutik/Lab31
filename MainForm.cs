using Lab31;
using System.Diagnostics;
using System.Text;

namespace Lab31;

public sealed class MainForm : Form
{
    private readonly DataGridView processesGridView = new();
    private readonly BindingSource processesBindingSource = new();
    private readonly ListBox logListBox = new();

    private readonly Button refreshButton = new();
    private readonly Button exportButton = new();
    private readonly Button infoButton = new();
    private readonly Button threadsButton = new();
    private readonly Button modulesButton = new();
    private readonly Button killButton = new();
    private readonly Button startProcessButton = new();

    private readonly TextBox searchTextBox = new();

    private readonly ContextMenuStrip processContextMenu = new();

    private List<ProcessRow> allProcesses = [];

    public MainForm()
    {
        Text = "Process Manager — ЛР31";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1120, 700);
        Size = new Size(1280, 780);

        BuildInterface();
        RefreshProcesses();

        Log("Програма запущена.");
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            ColumnCount = 1,
            RowCount = 3
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));

        Controls.Add(root);

        root.Controls.Add(BuildTopPanel(), 0, 0);
        root.Controls.Add(BuildGrid(), 0, 1);
        root.Controls.Add(BuildLogPanel(), 0, 2);
    }

    private Control BuildTopPanel()
    {
        var group = new GroupBox
        {
            Text = "Керування процесами",
            Dock = DockStyle.Fill
        };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            ColumnCount = 9,
            RowCount = 2
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        group.Controls.Add(panel);

        refreshButton.Text = "Оновити";
        exportButton.Text = "Експорт TXT";
        infoButton.Text = "Інформація";
        threadsButton.Text = "Потоки";
        modulesButton.Text = "Модулі";
        killButton.Text = "Зупинити";
        startProcessButton.Text = "Запустити .exe";

        PrepareButton(refreshButton);
        PrepareButton(exportButton);
        PrepareButton(infoButton);
        PrepareButton(threadsButton);
        PrepareButton(modulesButton);
        PrepareButton(killButton);
        PrepareButton(startProcessButton);

        refreshButton.Click += RefreshButton_Click;
        exportButton.Click += ExportButton_Click;
        infoButton.Click += InfoButton_Click;
        threadsButton.Click += ThreadsButton_Click;
        modulesButton.Click += ModulesButton_Click;
        killButton.Click += KillButton_Click;
        startProcessButton.Click += StartProcessButton_Click;

        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.PlaceholderText = "Введіть назву процесу або PID...";
        searchTextBox.TextChanged += SearchTextBox_TextChanged;

        panel.Controls.Add(refreshButton, 0, 0);
        panel.Controls.Add(exportButton, 1, 0);
        panel.Controls.Add(infoButton, 2, 0);
        panel.Controls.Add(threadsButton, 3, 0);
        panel.Controls.Add(modulesButton, 4, 0);
        panel.Controls.Add(killButton, 5, 0);
        panel.Controls.Add(startProcessButton, 6, 0);

        panel.Controls.Add(MakeLabel("Пошук:"), 7, 0);
        panel.Controls.Add(searchTextBox, 8, 0);

        var hintLabel = new Label
        {
            Text = "Підказка: виберіть процес у таблиці або натисніть правою кнопкою миші для контекстного меню.",
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };

        panel.Controls.Add(hintLabel, 0, 1);
        panel.SetColumnSpan(hintLabel, 9);

        return group;
    }

    private Control BuildGrid()
    {
        processesGridView.Dock = DockStyle.Fill;
        processesGridView.ReadOnly = true;
        processesGridView.AllowUserToAddRows = false;
        processesGridView.AllowUserToDeleteRows = false;
        processesGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        processesGridView.MultiSelect = false;
        processesGridView.AutoGenerateColumns = false;
        processesGridView.RowHeadersVisible = false;
        processesGridView.ContextMenuStrip = processContextMenu;
        processesGridView.DataSource = processesBindingSource;

        processesGridView.CellDoubleClick += ProcessesGridView_CellDoubleClick;
        processesGridView.MouseDown += ProcessesGridView_MouseDown;

        AddColumn("Id", "PID", 80);
        AddColumn("ProcessName", "Назва процесу", 180);
        AddColumn("MachineName", "Комп'ютер", 130);
        AddColumn("ThreadsCount", "Потоки", 80);
        AddColumn("WorkingSetMb", "RAM, MB", 90, "N2");
        AddColumn("VirtualMemoryMb", "Virtual MB", 100, "N2");
        AddColumn("StartTime", "Час запуску", 160);
        AddColumn("MainWindowTitle", "Заголовок вікна", 260);
        AddColumn("FileName", "Файл", 360);

        CreateContextMenu();

        return processesGridView;
    }

    private Control BuildLogPanel()
    {
        var group = new GroupBox
        {
            Text = "Журнал дій",
            Dock = DockStyle.Fill
        };

        logListBox.Dock = DockStyle.Fill;
        logListBox.HorizontalScrollbar = true;

        group.Controls.Add(logListBox);

        return group;
    }

    private void AddColumn(string propertyName, string header, int width, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = header,
            Width = width,
            SortMode = DataGridViewColumnSortMode.Automatic
        };

        if (!string.IsNullOrWhiteSpace(format))
        {
            column.DefaultCellStyle.Format = format;
        }

        processesGridView.Columns.Add(column);
    }

    private void CreateContextMenu()
    {
        var infoItem = new ToolStripMenuItem("Інформація про процес");
        var threadsItem = new ToolStripMenuItem("Показати потоки");
        var modulesItem = new ToolStripMenuItem("Показати модулі");
        var killItem = new ToolStripMenuItem("Зупинити процес");
        var refreshItem = new ToolStripMenuItem("Оновити список");

        infoItem.Click += InfoButton_Click;
        threadsItem.Click += ThreadsButton_Click;
        modulesItem.Click += ModulesButton_Click;
        killItem.Click += KillButton_Click;
        refreshItem.Click += RefreshButton_Click;

        processContextMenu.Items.Add(infoItem);
        processContextMenu.Items.Add(threadsItem);
        processContextMenu.Items.Add(modulesItem);
        processContextMenu.Items.Add(new ToolStripSeparator());
        processContextMenu.Items.Add(killItem);
        processContextMenu.Items.Add(new ToolStripSeparator());
        processContextMenu.Items.Add(refreshItem);
    }

    private static void PrepareButton(Button button)
    {
        button.Dock = DockStyle.Fill;
        button.Margin = new Padding(4);
    }

    private static Label MakeLabel(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private void RefreshButton_Click(object? sender, EventArgs e)
    {
        RefreshProcesses();
    }

    private void RefreshProcesses()
    {
        Cursor = Cursors.WaitCursor;

        try
        {
            var rows = new List<ProcessRow>();

            foreach (Process process in Process.GetProcesses())
            {
                try
                {
                    rows.Add(CreateProcessRow(process));
                }
                finally
                {
                    process.Dispose();
                }
            }

            allProcesses = rows
                .OrderBy(process => process.ProcessName)
                .ThenBy(process => process.Id)
                .ToList();

            ApplyFilter();

            Log($"Список процесів оновлено. Знайдено процесів: {allProcesses.Count}.");
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося отримати список процесів.", ex);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private static ProcessRow CreateProcessRow(Process process)
    {
        return new ProcessRow
        {
            Id = SafeGet(() => process.Id, 0),
            ProcessName = SafeGet(() => process.ProcessName, "Немає доступу"),
            MachineName = SafeGet(() => process.MachineName, "Немає доступу"),
            MainWindowTitle = SafeGet(() => process.MainWindowTitle, ""),
            ThreadsCount = SafeGet(() => process.Threads.Count, 0),
            WorkingSetMb = SafeGet(() => BytesToMb(process.WorkingSet64), 0),
            VirtualMemoryMb = SafeGet(() => BytesToMb(process.VirtualMemorySize64), 0),
            StartTime = SafeGet(() => process.StartTime.ToString("yyyy-MM-dd HH:mm:ss"), "Немає доступу"),
            FileName = SafeGet(() => process.MainModule?.FileName ?? "Немає доступу", "Немає доступу")
        };
    }

    private static double BytesToMb(long bytes)
    {
        return bytes / 1024d / 1024d;
    }

    private static T SafeGet<T>(Func<T> getter, T fallback)
    {
        try
        {
            return getter();
        }
        catch
        {
            return fallback;
        }
    }

    private void SearchTextBox_TextChanged(object? sender, EventArgs e)
    {
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        string filter = searchTextBox.Text.Trim();

        List<ProcessRow> filtered;

        if (string.IsNullOrWhiteSpace(filter))
        {
            filtered = allProcesses;
        }
        else
        {
            filtered = allProcesses
                .Where(process =>
                    process.ProcessName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    process.Id.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    process.FileName.Contains(filter, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        processesBindingSource.DataSource = filtered;
    }

    private ProcessRow? GetSelectedProcessRow()
    {
        if (processesGridView.CurrentRow?.DataBoundItem is ProcessRow row)
        {
            return row;
        }

        MessageBox.Show(
            "Виберіть процес у таблиці.",
            "Процес не вибрано",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        return null;
    }

    private void InfoButton_Click(object? sender, EventArgs e)
    {
        ProcessRow? row = GetSelectedProcessRow();

        if (row is null)
        {
            return;
        }

        try
        {
            using Process process = Process.GetProcessById(row.Id);
            string text = BuildProcessInfo(process);

            using var form = new TextViewerForm($"Інформація про процес {row.ProcessName} ({row.Id})", text);
            form.ShowDialog(this);

            Log($"Виведено інформацію про процес PID={row.Id}.");
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося отримати інформацію про процес. Можливо, процес уже завершився або немає прав доступу.", ex);
        }
    }

    private static string BuildProcessInfo(Process process)
    {
        var builder = new StringBuilder();

        builder.AppendLine("ІНФОРМАЦІЯ ПРО ПРОЦЕС");
        builder.AppendLine(new string('=', 70));
        builder.AppendLine($"Id: {SafeGet(() => process.Id.ToString(), "Немає доступу")}");
        builder.AppendLine($"Name: {SafeGet(() => process.ProcessName, "Немає доступу")}");
        builder.AppendLine($"MachineName: {SafeGet(() => process.MachineName, "Немає доступу")}");
        builder.AppendLine($"MainWindowTitle: {SafeGet(() => process.MainWindowTitle, "")}");
        builder.AppendLine($"StartTime: {SafeGet(() => process.StartTime.ToString("yyyy-MM-dd HH:mm:ss"), "Немає доступу")}");
        builder.AppendLine($"Responding: {SafeGet(() => process.Responding.ToString(), "Немає доступу")}");
        builder.AppendLine($"HandleCount: {SafeGet(() => process.HandleCount.ToString(), "Немає доступу")}");
        builder.AppendLine($"BasePriority: {SafeGet(() => process.BasePriority.ToString(), "Немає доступу")}");
        builder.AppendLine($"PriorityClass: {SafeGet(() => process.PriorityClass.ToString(), "Немає доступу")}");
        builder.AppendLine($"TotalProcessorTime: {SafeGet(() => process.TotalProcessorTime.ToString(), "Немає доступу")}");
        builder.AppendLine($"Threads.Count: {SafeGet(() => process.Threads.Count.ToString(), "Немає доступу")}");
        builder.AppendLine($"Modules.Count: {SafeGet(() => process.Modules.Count.ToString(), "Немає доступу")}");
        builder.AppendLine();

        builder.AppendLine("ПАМ'ЯТЬ");
        builder.AppendLine(new string('-', 70));
        builder.AppendLine($"WorkingSet64: {SafeGet(() => BytesToMb(process.WorkingSet64).ToString("N2"), "Немає доступу")} MB");
        builder.AppendLine($"PagedMemorySize64: {SafeGet(() => BytesToMb(process.PagedMemorySize64).ToString("N2"), "Немає доступу")} MB");
        builder.AppendLine($"VirtualMemorySize64: {SafeGet(() => BytesToMb(process.VirtualMemorySize64).ToString("N2"), "Немає доступу")} MB");
        builder.AppendLine($"PrivateMemorySize64: {SafeGet(() => BytesToMb(process.PrivateMemorySize64).ToString("N2"), "Немає доступу")} MB");
        builder.AppendLine();

        builder.AppendLine("ОСНОВНИЙ МОДУЛЬ");
        builder.AppendLine(new string('-', 70));

        ProcessModule? mainModule = SafeGet(() => process.MainModule, null);

        if (mainModule is null)
        {
            builder.AppendLine("Немає доступу до основного модуля.");
        }
        else
        {
            builder.AppendLine($"ModuleName: {SafeGet(() => mainModule.ModuleName, "Немає доступу")}");
            builder.AppendLine($"FileName: {SafeGet(() => mainModule.FileName, "Немає доступу")}");
            builder.AppendLine($"BaseAddress: {SafeGet(() => mainModule.BaseAddress.ToString(), "Немає доступу")}");
            builder.AppendLine($"EntryPointAddress: {SafeGet(() => mainModule.EntryPointAddress.ToString(), "Немає доступу")}");
            builder.AppendLine($"ModuleMemorySize: {SafeGet(() => mainModule.ModuleMemorySize.ToString(), "Немає доступу")} bytes");
        }

        return builder.ToString();
    }

    private void ThreadsButton_Click(object? sender, EventArgs e)
    {
        ProcessRow? row = GetSelectedProcessRow();

        if (row is null)
        {
            return;
        }

        try
        {
            using Process process = Process.GetProcessById(row.Id);
            string text = BuildThreadsInfo(process);

            using var form = new TextViewerForm($"Потоки процесу {row.ProcessName} ({row.Id})", text);
            form.ShowDialog(this);

            Log($"Виведено потоки процесу PID={row.Id}.");
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося отримати потоки процесу.", ex);
        }
    }

    private static string BuildThreadsInfo(Process process)
    {
        var builder = new StringBuilder();

        builder.AppendLine($"ПОТОКИ ПРОЦЕСУ: {SafeGet(() => process.ProcessName, "Немає доступу")}");
        builder.AppendLine($"PID: {SafeGet(() => process.Id.ToString(), "Немає доступу")}");
        builder.AppendLine(new string('=', 90));
        builder.AppendLine();

        ProcessThreadCollection? threads = SafeGet(() => process.Threads, null);

        if (threads is null)
        {
            builder.AppendLine("Немає доступу до колекції потоків.");
            return builder.ToString();
        }

        foreach (ProcessThread thread in threads)
        {
            builder.AppendLine($"Thread Id: {SafeGet(() => thread.Id.ToString(), "Немає доступу")}");
            builder.AppendLine($"CurrentPriority: {SafeGet(() => thread.CurrentPriority.ToString(), "Немає доступу")}");
            builder.AppendLine($"PriorityLevel: {SafeGet(() => thread.PriorityLevel.ToString(), "Немає доступу")}");
            builder.AppendLine($"ThreadState: {SafeGet(() => thread.ThreadState.ToString(), "Немає доступу")}");
            builder.AppendLine($"StartTime: {SafeGet(() => thread.StartTime.ToString("yyyy-MM-dd HH:mm:ss"), "Немає доступу")}");
            builder.AppendLine($"StartAddress: {SafeGet(() => thread.StartAddress.ToString(), "Немає доступу")}");
            builder.AppendLine(new string('-', 90));
        }

        return builder.ToString();
    }

    private void ModulesButton_Click(object? sender, EventArgs e)
    {
        ProcessRow? row = GetSelectedProcessRow();

        if (row is null)
        {
            return;
        }

        try
        {
            using Process process = Process.GetProcessById(row.Id);
            string text = BuildModulesInfo(process);

            using var form = new TextViewerForm($"Модулі процесу {row.ProcessName} ({row.Id})", text);
            form.ShowDialog(this);

            Log($"Виведено модулі процесу PID={row.Id}.");
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося отримати модулі процесу. Для системних процесів Windows часто блокує доступ.", ex);
        }
    }

    private static string BuildModulesInfo(Process process)
    {
        var builder = new StringBuilder();

        builder.AppendLine($"МОДУЛІ ПРОЦЕСУ: {SafeGet(() => process.ProcessName, "Немає доступу")}");
        builder.AppendLine($"PID: {SafeGet(() => process.Id.ToString(), "Немає доступу")}");
        builder.AppendLine(new string('=', 100));
        builder.AppendLine();

        ProcessModuleCollection? modules = SafeGet(() => process.Modules, null);

        if (modules is null)
        {
            builder.AppendLine("Немає доступу до модулів процесу.");
            builder.AppendLine("Спробуйте вибрати звичайний користувацький процес, наприклад notepad або chrome.");
            return builder.ToString();
        }

        foreach (ProcessModule module in modules)
        {
            builder.AppendLine($"ModuleName: {SafeGet(() => module.ModuleName, "Немає доступу")}");
            builder.AppendLine($"FileName: {SafeGet(() => module.FileName, "Немає доступу")}");
            builder.AppendLine($"BaseAddress: {SafeGet(() => module.BaseAddress.ToString(), "Немає доступу")}");
            builder.AppendLine($"EntryPointAddress: {SafeGet(() => module.EntryPointAddress.ToString(), "Немає доступу")}");
            builder.AppendLine($"ModuleMemorySize: {SafeGet(() => module.ModuleMemorySize.ToString(), "Немає доступу")} bytes");
            builder.AppendLine(new string('-', 100));
        }

        return builder.ToString();
    }

    private void KillButton_Click(object? sender, EventArgs e)
    {
        ProcessRow? row = GetSelectedProcessRow();

        if (row is null)
        {
            return;
        }

        int currentProcessId = Process.GetCurrentProcess().Id;

        if (row.Id == currentProcessId)
        {
            MessageBox.Show(
                "Не можна зупиняти саму програму Process Manager через цю кнопку.",
                "Захист",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        DialogResult result = MessageBox.Show(
            $"Зупинити процес?\n\nPID: {row.Id}\nName: {row.ProcessName}\n\nУвага: незбережені дані в цій програмі можуть бути втрачені.",
            "Підтвердження зупинки процесу",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
        {
            return;
        }

        try
        {
            using Process process = Process.GetProcessById(row.Id);

            bool closedNormally = false;

            if (process.MainWindowHandle != IntPtr.Zero)
            {
                closedNormally = process.CloseMainWindow();
                process.WaitForExit(3000);
            }

            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                process.WaitForExit(5000);
            }

            if (closedNormally)
            {
                Log($"Процес PID={row.Id}, Name={row.ProcessName} закрито через CloseMainWindow.");
            }
            else
            {
                Log($"Процес PID={row.Id}, Name={row.ProcessName} примусово зупинено через Kill.");
            }

            RefreshProcesses();
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося зупинити процес. Можливо, потрібні права адміністратора або процес уже завершився.", ex);
        }
    }

    private void ExportButton_Click(object? sender, EventArgs e)
    {
        if (processesBindingSource.DataSource is not List<ProcessRow> rows || rows.Count == 0)
        {
            MessageBox.Show(
                "Немає даних для експорту.",
                "Експорт",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Експорт списку процесів",
            Filter = "Текстові файли (*.txt)|*.txt|CSV файли (*.csv)|*.csv|Усі файли (*.*)|*.*",
            FileName = $"process-list-{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var builder = new StringBuilder();

            builder.AppendLine("PID\tName\tMachine\tThreads\tWorkingSetMB\tVirtualMemoryMB\tStartTime\tWindowTitle\tFileName");

            foreach (ProcessRow row in rows)
            {
                builder.AppendLine(
                    $"{row.Id}\t{row.ProcessName}\t{row.MachineName}\t{row.ThreadsCount}\t{row.WorkingSetMb:N2}\t{row.VirtualMemoryMb:N2}\t{row.StartTime}\t{row.MainWindowTitle}\t{row.FileName}");
            }

            File.WriteAllText(dialog.FileName, builder.ToString(), Encoding.UTF8);

            Log($"Список процесів експортовано у файл: {dialog.FileName}");

            MessageBox.Show(
                "Список процесів успішно експортовано.",
                "Експорт",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося експортувати список процесів.", ex);
        }
    }

    private void StartProcessButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Оберіть програму для запуску",
            Filter = "Виконувані файли (*.exe)|*.exe|Усі файли (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = dialog.FileName,
                UseShellExecute = true
            };

            Process.Start(startInfo);

            Log($"Запущено новий процес: {dialog.FileName}");

            RefreshProcesses();
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося запустити процес.", ex);
        }
    }

    private void ProcessesGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            InfoButton_Click(sender, e);
        }
    }

    private void ProcessesGridView_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right)
        {
            return;
        }

        DataGridView.HitTestInfo hit = processesGridView.HitTest(e.X, e.Y);

        if (hit.RowIndex >= 0)
        {
            processesGridView.ClearSelection();
            processesGridView.Rows[hit.RowIndex].Selected = true;
            processesGridView.CurrentCell = processesGridView.Rows[hit.RowIndex].Cells[0];
        }
    }

    private void Log(string message)
    {
        logListBox.Items.Insert(0, $"{DateTime.Now:HH:mm:ss}  {message}");
    }

    private void ShowError(string message, Exception ex)
    {
        Log($"{message} {ex.Message}");

        MessageBox.Show(
            $"{message}\n\n{ex.Message}",
            "Помилка",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}