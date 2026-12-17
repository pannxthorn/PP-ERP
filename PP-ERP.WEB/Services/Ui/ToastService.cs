namespace PP_ERP.WEB.Services.Ui
{
    public enum ToastKind { Success, Error, Info }

    public class ToastMessage
    {
        public Guid Id { get; } = Guid.NewGuid();
        public ToastKind Kind { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? Text { get; init; }
    }

    /// <summary>
    /// Short notifications shown at the top-right (rendered by PpToaster in MainLayout).
    /// Scoped = one per user circuit, so toasts survive page navigation.
    /// </summary>
    public class ToastService
    {
        private readonly List<ToastMessage> _items = new();

        public IReadOnlyList<ToastMessage> Items => _items;
        public event Action? OnChange;

        public void Success(string title, string? text = null) => Show(ToastKind.Success, title, text);
        public void Error(string title, string? text = null) => Show(ToastKind.Error, title, text);
        public void Info(string title, string? text = null) => Show(ToastKind.Info, title, text);

        public void Show(ToastKind kind, string title, string? text = null)
        {
            var toast = new ToastMessage { Kind = kind, Title = title, Text = text };
            _items.Add(toast);
            OnChange?.Invoke();

            // Errors stay longer so there is time to read the reason
            var delay = kind == ToastKind.Error ? 7000 : 4000;
            _ = Task.Delay(delay).ContinueWith(_ => Dismiss(toast.Id));
        }

        public void Dismiss(Guid id)
        {
            if (_items.RemoveAll(x => x.Id == id) > 0) OnChange?.Invoke();
        }
    }
}
