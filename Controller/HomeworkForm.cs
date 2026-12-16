using System.Diagnostics;

internal sealed class HomeworkForm : Form
{
    private const string DefaultTargetTitle = "WinAPI — вікно для вправ";
    private readonly TextBox currentTitle = new() { Text = DefaultTargetTitle, Width = 340 };
    private readonly TextBox newTitle = new() { Text = "Новий заголовок", Width = 340 };
    private readonly Label status = new() { AutoSize = true };
    private readonly CheckBox useAlternateStyle = new() { Text = "Приховати текст і виділити кнопку", AutoSize = true };
    private Process? target;

    public HomeworkForm()
    {
        Text = "Системне програмування — Windows API";
        ClientSize = new Size(760, 610);
        MinimumSize = new Size(620, 520);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        var homework = new TabPage("Завдання");
        var commands = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true, Padding = new Padding(14)
        };
        homework.Controls.Add(commands);
        tabs.TabPages.Add(homework);
        tabs.TabPages.Add(new TabPage("Тестування") { Controls = { new QuizPanel() } });
        Controls.Add(tabs);

        commands.Controls.Add(new Label { Text = "1. Інформація про мене", AutoSize = true });
        AddButton(commands, "Показати інформацію", (_, _) => ShowProfile());
        commands.Controls.Add(new Label { Text = "2. Повідомлення для іншого вікна", AutoSize = true });
        AddButton(commands, "Відкрити вікно для вправ", (_, _) => StartTarget());
        commands.Controls.Add(new Label { Text = "Поточний заголовок вікна", AutoSize = true });
        commands.Controls.Add(currentTitle);
        commands.Controls.Add(new Label { Text = "Новий заголовок", AutoSize = true });
        commands.Controls.Add(newTitle);
        var actions = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        AddButton(actions, "Змінити заголовок", (_, _) => RenameTarget());
        AddButton(actions, "Закрити вікно", (_, _) => SendToTarget(NativeMethods.Close));
        AddButton(actions, "Надіслати привітання", (_, _) => SendToTarget(NativeMethods.NotifyTarget));
        commands.Controls.Add(actions);
        commands.Controls.Add(new Label { Text = "3. Звукові сигнали", AutoSize = true });
        AddButton(commands, "Відтворити сигнали", async (sender, _) => await PlaySoundsAsync((Button)sender!));
        commands.Controls.Add(new Label { Text = "4. Стилі елементів іншого додатка", AutoSize = true });
        commands.Controls.Add(useAlternateStyle);
        AddButton(commands, "Застосувати стиль", (_, _) => ChangeControlStyles());
        commands.Controls.Add(status);
    }

    // Завдання 1. Відобразіть інформацію про себе в кількох вікнах MessageBox Windows API.
    private void ShowProfile()
    {
        NativeMethods.MessageBox(Handle, "Мене звати Тетяна.", "Про мене", NativeMethods.Information);
        NativeMethods.MessageBox(Handle, "Я вивчаю системне програмування.", "Навчання", NativeMethods.Information);
        NativeMethods.MessageBox(Handle, "Мені цікавий напрям Python та LLM.", "Інтереси", NativeMethods.Information);
    }

    private void StartTarget()
    {
        if (target is { HasExited: false })
        {
            status.Text = "Вікно для вправ уже відкрите.";
            return;
        }

        try
        {
            target?.Dispose();
            target = null;
            var path = Path.Combine(AppContext.BaseDirectory, "TargetApp", "Target.exe");
            target = Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            currentTitle.Text = DefaultTargetTitle;
            status.Text = target is null ? "Не вдалося відкрити вікно." : "Вікно запущено.";
        }
        catch (System.ComponentModel.Win32Exception exception)
        {
            status.Text = $"Не вдалося відкрити вікно. {exception.Message}";
        }
    }

    // Завдання 2. Знайдіть вікно через FindWindow і надішліть через SendMessage
    // команду зміни заголовка, закриття або власне повідомлення.
    private nint FindTarget()
    {
        var window = NativeMethods.FindWindow(null, currentTitle.Text);
        if (window != 0 && target is { HasExited: false })
        {
            NativeMethods.GetWindowThreadProcessId(window, out var processId);
            if (processId == target.Id)
                return window;
        }

        status.Text = "Вікно для вправ не знайдено. Перевірте заголовок або відкрийте його.";
        return 0;
    }

    private void RenameTarget()
    {
        if (string.IsNullOrWhiteSpace(newTitle.Text))
        {
            status.Text = "Введіть новий заголовок.";
            return;
        }

        var window = FindTarget();
        if (window == 0)
            return;

        if (NativeMethods.SendMessage(window, NativeMethods.SetText, 0, newTitle.Text) == 0)
        {
            status.Text = "Змінити заголовок не вдалося.";
            return;
        }

        currentTitle.Text = newTitle.Text;
        status.Text = "Заголовок змінено.";
    }

    private void SendToTarget(uint message)
    {
        var window = FindTarget();
        if (window == 0)
            return;

        NativeMethods.SendMessage(window, message, 0, 0);
        status.Text = message == NativeMethods.Close ? "Надіслано команду закриття." : "Привітання надіслано.";
    }

    // Завдання 3. Використайте Beep і MessageBeep для звукових сигналів із паузами.
    private async Task PlaySoundsAsync(Button start)
    {
        start.Enabled = false;
        try
        {
            var played = await Task.Run(async () =>
            {
                var success = true;
                foreach (uint frequency in new uint[] { 440, 554, 659 })
                {
                    success &= NativeMethods.Beep(frequency, 180);
                    await Task.Delay(220);
                }
                return NativeMethods.MessageBeep(NativeMethods.Information) && success;
            });
            if (!IsDisposed)
                status.Text = played ? "Звукову послідовність відтворено." : "Один або більше сигналів не відтворилися.";
        }
        finally
        {
            if (!start.IsDisposed)
                start.Enabled = true;
        }
    }

    // Завдання 4. Змініть стилі елементів керування іншого віконного додатка через Windows API.
    private void ChangeControlStyles()
    {
        var window = FindTarget();
        if (window == 0)
            return;

        var textBox = NativeMethods.SendMessage(window, NativeMethods.GetTargetTextBox, 0, 0);
        var button = NativeMethods.SendMessage(window, NativeMethods.GetTargetButton, 0, 0);
        if (textBox == 0 || button == 0)
        {
            status.Text = "Елементи керування не знайдено.";
            return;
        }

        bool alternate = useAlternateStyle.Checked;
        NativeMethods.SendMessage(textBox, NativeMethods.SetPasswordCharacter, alternate ? '*' : 0, 0);
        NativeMethods.SendMessage(button, NativeMethods.SetButtonStyle, alternate ? 1 : 0, 1);
        status.Text = alternate ? "Застосовано альтернативний стиль." : "Відновлено початковий стиль.";
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        target?.Dispose();
        base.OnFormClosed(e);
    }

    private static void AddButton(Control parent, string text, EventHandler handler)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += handler;
        parent.Controls.Add(button);
    }
}
