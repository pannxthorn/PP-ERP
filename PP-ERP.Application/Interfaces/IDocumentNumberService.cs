namespace PP_ERP.Application.Interfaces
{
    /// <summary>
    /// ออกเลขที่เอกสาร / รหัส master data อัตโนมัติจากตาราง DOCUMENT_RUNNING
    /// รูปแบบ (PREFIX / FORMAT / RUNNING_LENGTH / RESET_TYPE) มาจาก DOCUMENT_RUNNING_SETTING
    /// ถ้ายังไม่ได้ตั้งค่า ใช้ค่า default ใน DocumentRunningCatalog
    /// </summary>
    public interface IDocumentNumberService
    {
        /// <summary>
        /// จองเลขที่เอกสารถัดไป (row-locked) ของ (บริษัท, สาขา, ประเภทเอกสาร, งวด)
        /// <para>
        /// ถ้ามี transaction เปิดอยู่แล้ว (เช่นเรียกใน IUnitOfWork.ExecuteInTransactionAsync)
        /// จะใช้ transaction เดิม เลขจะถูกจองไปพร้อมกับการบันทึกเอกสาร และถ้า rollback เลขก็จะไม่ถูกใช้
        /// ถ้าไม่มี จะเปิด transaction ของตัวเองแล้ว commit ทันที
        /// </para>
        /// </summary>
        /// <param name="companyId">COMPANY_ID</param>
        /// <param name="branchId">BRANCH_ID</param>
        /// <param name="documentType">รหัสประเภทเอกสาร ดู <see cref="Common.DocumentTypes"/></param>
        /// <param name="documentDate">วันที่เอกสาร ใช้กำหนดงวดและ token {YYYY}/{YY}/{MM}/{DD}</param>
        /// <param name="userId">ผู้ทำรายการ</param>
        Task<string> GenerateAsync(int companyId, int branchId, string documentType, DateTime documentDate, int userId,
                                   CancellationToken cancellationToken = default);

        /// <summary>
        /// จองรหัสถัดไปแบบใช้ร่วมทั้งระบบ (ไม่แยกบริษัท/สาขา) สำหรับ master data เช่น VENDOR, CUSTOMER
        /// branchId ใช้เลือกรูปแบบของสาขาผู้ทำรายการ แต่ละรูปแบบนับเลขแยกกัน
        /// </summary>
        Task<string> GenerateAsync(string documentType, int? branchId, DateTime documentDate, int userId,
                                   CancellationToken cancellationToken = default);

        /// <summary>
        /// true = ประเภทนี้ตั้งให้ระบบสร้างรหัสเอง สำหรับสาขานี้ (หน้าจอปิดช่อง Code และ API ไม่รับรหัสจากผู้ใช้)
        /// ตั้งไว้ "ทุกสาขา" = true เสมอ, ตั้งไว้เฉพาะบางสาขา = true เมื่อ branchId อยู่ในรายการ (null = false)
        /// </summary>
        Task<bool> IsAutoAsync(string documentType, int? branchId, CancellationToken cancellationToken = default);
    }
}
