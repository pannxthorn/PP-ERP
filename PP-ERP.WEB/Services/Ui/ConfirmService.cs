namespace PP_ERP.WEB.Services.Ui
{
    public class ConfirmRequest
    {
        public string Title { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public string ConfirmText { get; init; } = "ยืนยัน";
        public string CancelText { get; init; } = "ยกเลิก";
        public bool Danger { get; init; }
        /// <summary>Shows a trash icon instead of a warning icon.</summary>
        public bool IsDelete { get; init; }
        /// <summary>Shows a text box for a reason (e.g. why a document is cancelled).</summary>
        public bool AskReason { get; init; }
        public string? ReasonLabel { get; init; }
        public string? Reason { get; set; }
        internal TaskCompletionSource<bool> Result { get; } = new();
    }

    /// <summary>Confirmation dialog (rendered by PpConfirm in MainLayout). <c>await ConfirmAsync(...)</c> returns true on confirm.</summary>
    public class ConfirmService
    {
        public ConfirmRequest? Current { get; private set; }
        public event Action? OnChange;

        public Task<bool> ConfirmAsync(string title, string message, string confirmText = "ยืนยัน", bool danger = false, bool isDelete = false)
        {
            Current?.Result.TrySetResult(false);
            Current = new ConfirmRequest { Title = title, Message = message, ConfirmText = confirmText, Danger = danger, IsDelete = isDelete };
            OnChange?.Invoke();
            return Current.Result.Task;
        }

        /// <summary>
        /// Confirmation with a reason box. Returns null when the user backs out, otherwise the typed reason ("" when left empty).
        /// </summary>
        public async Task<string?> PromptReasonAsync(string title, string message, string confirmText, string reasonLabel = "เหตุผล", bool danger = true)
        {
            Current?.Result.TrySetResult(false);
            var request = new ConfirmRequest
            {
                Title = title, Message = message, ConfirmText = confirmText, Danger = danger,
                AskReason = true, ReasonLabel = reasonLabel
            };
            Current = request;
            OnChange?.Invoke();
            return await request.Result.Task ? (request.Reason ?? string.Empty).Trim() : null;
        }

        public Task<bool> ConfirmDeleteAsync(string? itemName = null) => ConfirmAsync(
            "ลบข้อมูล",
            string.IsNullOrWhiteSpace(itemName)
                ? "ต้องการลบรายการนี้ใช่ไหม รายการที่ลบจะไม่แสดงในระบบอีก"
                : $"ต้องการลบ \"{itemName}\" ใช่ไหม รายการที่ลบจะไม่แสดงในระบบอีก",
            "ลบ",
            danger: true,
            isDelete: true);

        public void Resolve(bool confirmed)
        {
            var current = Current;
            Current = null;
            OnChange?.Invoke();
            current?.Result.TrySetResult(confirmed);
        }
    }
}
