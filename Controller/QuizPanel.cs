internal sealed class QuizPanel : UserControl
{
    private readonly Label progress = new() { AutoSize = true };
    private readonly Label question = new() { AutoSize = true, MaximumSize = new Size(540, 0) };
    private readonly FlowLayoutPanel options = VerticalPanel();
    private readonly Label feedback = new() { AutoSize = true, MaximumSize = new Size(540, 0) };
    private readonly Button advance = new() { AutoSize = true };
    private readonly Button restart = new() { AutoSize = true, Text = "Почати заново" };
    private readonly QuizSession session = new();
    private bool answered;

    public QuizPanel()
    {
        Dock = DockStyle.Fill;
        var layout = VerticalPanel();
        layout.AutoSize = false;
        layout.AutoScroll = true;
        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(16);
        layout.Controls.AddRange([progress, question, options, feedback, advance, restart]);
        Controls.Add(layout);

        advance.Click += (_, _) => Advance();
        restart.Click += (_, _) =>
        {
            session.Restart();
            DisplayQuestion();
        };
        DisplayQuestion();
    }

    private void DisplayQuestion()
    {
        answered = false;
        while (options.Controls.Count > 0)
            options.Controls[0].Dispose();

        if (session.Finished)
        {
            progress.Text = "Тест завершено";
            question.Text = $"Правильні відповіді: {session.Score} із {session.Total}";
            feedback.Text = "";
            advance.Visible = false;
            return;
        }

        progress.Text = $"Питання {session.Position + 1} із {session.Total}";
        question.Text = session.Current.Prompt;
        feedback.Text = "";
        advance.Visible = true;
        advance.Text = "Перевірити";
        advance.Enabled = false;
        foreach (var answer in session.Current.Options)
        {
            var choice = new RadioButton { Text = answer, AutoSize = true };
            choice.CheckedChanged += (_, _) => advance.Enabled = true;
            options.Controls.Add(choice);
        }
    }

    private void Advance()
    {
        if (answered)
        {
            session.Next();
            DisplayQuestion();
            return;
        }

        var choices = options.Controls.OfType<RadioButton>().ToArray();
        var selected = Array.FindIndex(choices, choice => choice.Checked);
        if (selected < 0)
            return;

        var correct = session.Answer(selected);
        var item = session.Current;
        feedback.Text = (correct ? "Правильно. " : $"Правильна відповідь — {item.Options[item.Correct]}. ") +
            item.Explanation;
        foreach (var choice in choices)
            choice.Enabled = false;

        answered = true;
        advance.Text = session.Position + 1 == session.Total ? "Показати результат" : "Наступне питання";
    }

    private static FlowLayoutPanel VerticalPanel() => new()
    {
        FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true
    };
}
