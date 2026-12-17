using Newtonsoft.Json.Linq;
using PP_ERP.DTO.BaseDTO;
using System.Net;

namespace PP_ERP.WEB.Services.Ui
{
    /// <summary>Turns a failed API response into a message a user can act on.</summary>
    public static class ApiError
    {
        public static async Task<string> DescribeAsync<T>(RESULT_REST_RESPONSE<T> response)
        {
            if ((int)response.STATUS_CODE == 0)
                return "เชื่อมต่อระบบไม่ได้ ตรวจสอบว่า API ทำงานอยู่ แล้วลองอีกครั้ง";

            var body = await _readBodyAsync(response);

            return response.STATUS_CODE switch
            {
                // API returns the business reason as plain text for these
                HttpStatusCode.BadRequest or HttpStatusCode.Conflict when !string.IsNullOrWhiteSpace(body) => body!,
                HttpStatusCode.BadRequest => "ข้อมูลไม่ถูกต้อง ตรวจสอบช่องที่กรอกแล้วลองอีกครั้ง",
                HttpStatusCode.Conflict => "ข้อมูลนี้มีอยู่ในระบบแล้ว",
                HttpStatusCode.Forbidden => "คุณไม่มีสิทธิ์ทำรายการนี้",
                HttpStatusCode.Unauthorized => "หมดเวลาการเข้าสู่ระบบ กรุณาเข้าสู่ระบบใหม่",
                HttpStatusCode.NotFound => "ไม่พบข้อมูลนี้ อาจถูกลบไปแล้ว",
                _ => "ระบบทำรายการไม่สำเร็จ ลองอีกครั้ง ถ้ายังไม่ได้ให้แจ้งผู้ดูแลระบบ"
            };
        }

        private static async Task<string?> _readBodyAsync<T>(RESULT_REST_RESPONSE<T> response)
        {
            try
            {
                if (response.RESULT_CONTENT == null) return null;
                var text = (await response.RESULT_CONTENT.ReadAsStringAsync()).Trim();
                if (string.IsNullOrEmpty(text)) return null;

                // ProblemDetails / JSON string → pull out a readable part
                if (text.StartsWith("{"))
                {
                    var json = JObject.Parse(text);
                    return json.Value<string>("detail") ?? null;
                }
                if (text.StartsWith("\"")) return JToken.Parse(text).Value<string>();
                return text.Length > 300 ? null : text;
            }
            catch
            {
                return null;
            }
        }
    }
}
