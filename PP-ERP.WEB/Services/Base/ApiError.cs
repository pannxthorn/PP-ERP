namespace PP_ERP.WEB.Services.Base
{
    /// <summary>
    /// อ่านข้อความ error ที่ API ส่งกลับมา (400/409) เพื่อแสดงบนหน้าจอ
    /// </summary>
    public static class ApiError
    {
        public static async Task<string> ReadAsync(HttpContent? content, string fallback)
        {
            if (content == null) return fallback;

            try
            {
                var raw = await content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(raw)) return fallback;

                // API ส่งข้อความเป็น JSON string (ภาษาไทยถูก escape เป็น \uXXXX)
                return raw.TrimStart().StartsWith("\"")
                    ? Newtonsoft.Json.JsonConvert.DeserializeObject<string>(raw) ?? fallback
                    : raw;
            }
            catch
            {
                return fallback;
            }
        }
    }
}
