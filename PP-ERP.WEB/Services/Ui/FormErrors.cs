namespace PP_ERP.WEB.Services.Ui
{
    /// <summary>
    /// Field-level validation messages for an Info page.
    /// Markup: <c>&lt;div class="pp-field @_errors.Css("CODE")"&gt;</c> + <c>&lt;FieldError Errors="_errors" Key="CODE" /&gt;</c>.
    /// </summary>
    public class FormErrors
    {
        private readonly Dictionary<string, string> _messages = new();

        public bool Any => _messages.Count > 0;
        public string? this[string key] => _messages.TryGetValue(key, out var msg) ? msg : null;

        public void Clear() => _messages.Clear();
        public void Set(string key, string message) => _messages[key] = message;
        public string Css(string key) => _messages.ContainsKey(key) ? "invalid" : string.Empty;

        public void Require(string key, string? value, string label)
        {
            if (string.IsNullOrWhiteSpace(value)) _messages[key] = $"กรุณากรอก {label}";
        }

        public void Require(string key, int? value, string label)
        {
            if (value is null or <= 0) _messages[key] = $"กรุณาเลือก {label}";
        }
    }
}
