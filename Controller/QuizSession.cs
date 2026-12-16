internal sealed record QuizQuestion(string Prompt, string[] Options, int Correct, string Explanation);

internal sealed class QuizSession
{
    private static readonly QuizQuestion[] Questions =
    [
        new("Як дочекатися завершення дочірнього процесу в C#?",
            ["Thread.Join()", "Process.WaitForExit()", "Process.Start()"], 1,
            "WaitForExit очікує завершення процесу, після чого доступний ExitCode."),
        new("Який механізм обмежує кількість потоків, що одночасно мають доступ до ресурсу?",
            ["Семафор", "Mutex", "Thread.Sleep"], 0,
            "Семафор пропускає до ресурсу задану кількість потоків."),
        new("Для чого використовують Mutex?",
            ["Для завантаження DLL", "Для створення процесу", "Для взаємного виключення"], 2,
            "М'ютекс дозволяє одному потоку володіти ресурсом у конкретний момент."),
        new("Що робить ManualResetEvent після виклику Set()?",
            ["Пропускає потоки, доки не викличуть Reset()", "Скидається після першого потоку", "Перериває всі потоки"], 0,
            "Подія залишається у сигнальному стані до Reset()."),
        new("Як коректно попросити Task припинити роботу?",
            ["Викликати Task.Wait()", "Подати сигнал через CancellationTokenSource", "Змінити ID завдання"], 1,
            "Завдання має перевіряти CancellationToken і завершуватися після сигналу."),
        new("Що дозволяє завантажити .NET DLL за шляхом під час виконання?",
            ["File.ReadAllText()", "Thread.Start()", "Assembly.LoadFrom()"], 2,
            "Assembly.LoadFrom завантажує керовану збірку за вказаним шляхом."),
        new("Для чого в C# використовують DllImport?",
            ["Для виклику функцій із нативної DLL", "Для запуску Task", "Для створення події"], 0,
            "DllImport оголошує зовнішню функцію для виклику через P/Invoke."),
        new("Яке повідомлення Windows змінює заголовок вікна?",
            ["WM_CLOSE", "WM_SETTEXT", "WM_PAINT"], 1,
            "WM_SETTEXT передає вікну новий текст заголовка."),
        new("Як передати оновлення елемента WinForms із фонового потоку?",
            ["Записати значення прямо з потоку", "Призупинити потік інтерфейсу", "Використати Invoke або BeginInvoke"], 2,
            "Invoke або BeginInvoke передає виконання потоку інтерфейсу."),
        new("Що повертає FindWindow, якщо відповідне вікно відсутнє?",
            ["Нульовий дескриптор", "Код завершення процесу", "Дескриптор активного вікна"], 0,
            "Нульовий HWND означає, що відповідне вікно не знайдено.")
    ];

    private bool answered;
    public int Position { get; private set; }
    public int Score { get; private set; }
    public int Total => Questions.Length;
    public bool Finished => Position == Total;
    public QuizQuestion Current => Questions[Position];

    public bool Answer(int selected)
    {
        if (Finished || answered)
            throw new InvalidOperationException("Відповідь уже врахована або тест завершено.");

        if (selected < 0 || selected >= Current.Options.Length)
            throw new ArgumentOutOfRangeException(nameof(selected));

        answered = true;
        var correct = selected == Current.Correct;
        if (correct)
            Score++;
        return correct;
    }

    public void Next()
    {
        if (!answered)
            throw new InvalidOperationException("Спочатку дайте відповідь.");

        Position++;
        answered = false;
    }

    public void Restart()
    {
        Position = 0;
        Score = 0;
        answered = false;
    }
}
