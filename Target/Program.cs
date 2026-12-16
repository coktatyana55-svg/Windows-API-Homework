internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new TargetForm());
    }
}

// Завдання 4. Створіть віконний додаток із кількома елементами керування.
internal sealed class TargetForm : Form
{
    private readonly TextBox input = new() { Text = "Текст для перевірки стилів", Width = 320 };
    private readonly Button button = new() { Text = "Показати стан", AutoSize = true, FlatStyle = FlatStyle.System };
    private readonly Label status = new() { Text = "Очікування повідомлення", AutoSize = true };

    public TargetForm()
    {
        Text = "WinAPI — вікно для вправ";
        ClientSize = new Size(420, 220);
        var controls = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(20)
        };
        controls.Controls.AddRange([input, button, status]);
        Controls.Add(controls);
        button.Click += (_, _) => status.Text = "Кнопку натиснуто";
    }

    protected override void WndProc(ref Message message)
    {
        switch (message.Msg)
        {
            case 0x8031:
                status.Text = "Отримано повідомлення з іншого додатка";
                message.Result = 1;
                return;
            case 0x8032:
                message.Result = input.Handle;
                return;
            case 0x8033:
                message.Result = button.Handle;
                return;
        }
        base.WndProc(ref message);
    }
}
