namespace PP_ERP.Application.Interfaces
{
    /// <summary>
    /// ออกเลขที่เอกสารอัตโนมัติจากตาราง DOCUMENT_RUNNING
    /// </summary>
    public interface IDocumentNumberService
    {
        /// <summary>
        /// จองเลขที่เอกสารถัดไป (row-locked) แล้วคืนเลขที่ตาม FORMAT ของงวดนั้น
        /// <para>
        /// ถ้ามี transaction เปิดอยู่แล้ว (เช่นเรียกใน IUnitOfWork.ExecuteInTransactionAsync)
        /// จะใช้ transaction เดิม เลขจะถูกจองไปพร้อมกับการบันทึกเอกสาร และถ้า rollback เลขก็จะไม่ถูกใช้
        /// ถ้าไม่มี จะเปิด transaction ของตัวเองแล้ว commit ทันที
        /// </para>
        /// <para>
        /// งวดแรกของ (บริษัท, สาขา, ประเภทเอกสาร) จะใช้ค่า default ของประเภทนั้น
        /// งวดถัดไปจะคัดลอก PREFIX / FORMAT / RUNNING_LENGTH / RESET_TYPE จากงวดล่าสุด
        /// </para>
        /// </summary>
        /// <param name="companyId">COMPANY_ID</param>
        /// <param name="branchId">BRANCH_ID</param>
        /// <param name="documentType">รหัสประเภทเอกสาร ดู <see cref="Common.DocumentTypes"/></param>
        /// <param name="documentDate">วันที่เอกสาร ใช้กำหนดงวดและ token {YYYY}/{YY}/{MM}/{DD}</param>
        /// <param name="userId">ผู้ทำรายการ</param>
        Task<string> GenerateAsync(int companyId, int branchId, string documentType, DateTime documentDate, int userId,
                                   CancellationToken cancellationToken = default);
    }
}
