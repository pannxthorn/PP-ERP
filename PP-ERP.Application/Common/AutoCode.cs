using PP_ERP.Application.Interfaces;

namespace PP_ERP.Application.Common
{
    /// <summary>
    /// ออกรหัส master data อัตโนมัติ โดยข้ามเลขที่ชนกับรหัสที่เคยพิมพ์เองไว้แล้ว
    /// เรียกภายใน IUnitOfWork.ExecuteInTransactionAsync เพื่อให้เลขถูกจองพร้อมการบันทึก
    /// </summary>
    public static class AutoCode
    {
        private const int MaxAttempts = 100;

        public static async Task<string> NextAsync(IDocumentNumberService documentNumber, string documentType, int? branchId, int userId,
                                                   Func<string, Task<bool>> isUsed)
        {
            for (var i = 0; i < MaxAttempts; i++)
            {
                var code = await documentNumber.GenerateAsync(documentType, branchId, DateTime.Now, userId);
                if (!await isUsed(code)) return code;
            }

            throw new InvalidOperationException(
                $"ออกรหัส {documentType} อัตโนมัติไม่ได้ เพราะรหัสที่สร้างซ้ำกับข้อมูลเดิม {MaxAttempts} ครั้ง กรุณาตรวจรูปแบบเลขรัน");
        }
    }
}
