using Microsoft.EntityFrameworkCore;
using PP_ERP.Application.Common;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;

namespace PP_ERP.Application.Organization.Purchase
{
    /// <summary>
    /// อัปเดตจำนวนที่ถูกดึงไปของเอกสารต้นทาง แล้วปิด/เปิดเอกสารต้นทางอัตโนมัติ
    /// <list type="bullet">
    /// <item>PR: ORDERED_QTY = ผลรวมจำนวนใน PO ที่ยังไม่ถูกยกเลิก/ลบ (รวมฉบับร่าง เพื่อกันดึงเกิน)</item>
    /// <item>PO: RECEIVED_QTY = ผลรวมจำนวนใน GR ที่ยังไม่ถูกยกเลิก/ลบ</item>
    /// </list>
    /// ครบทุกรายการ → อนุมัติแล้ว เปลี่ยนเป็น ปิดแล้ว; ไม่ครบอีก (เช่นยกเลิก PO) → ปิดแล้ว (ที่ระบบปิดเอง) กลับเป็น อนุมัติแล้ว
    /// เรียกหลัง SaveChanges ของเอกสารปลายทาง ภายใน transaction เดียวกัน
    /// </summary>
    internal static class PurchaseLinkSync
    {
        public static async Task SyncPurchaseRequestAsync(IUnitOfWork unitOfWork, int? purchaseRequestId, int userId)
        {
            if (purchaseRequestId is not int id) return;

            var request = await unitOfWork.PurchaseRequest.GetAsync(
                x => x.PURCHASE_REQUEST_ID == id, q => q.Include(x => x.LINES), asNoTracking: false);
            if (request == null) return;

            var lineIds = request.LINES.Select(l => l.PURCHASE_REQUEST_LINE_ID).ToList();
            var used = (await unitOfWork.PurchaseOrderLine.GetManyAsync(
                    x => x.PURCHASE_REQUEST_LINE_ID != null && lineIds.Contains(x.PURCHASE_REQUEST_LINE_ID.Value)
                         && !x.IS_DELETE && !x.PURCHASE_ORDER.IS_DELETE
                         && x.PURCHASE_ORDER.DOCUMENT_STATUS_CODE != DocumentStatus.Cancelled,
                    x => new { LineId = x.PURCHASE_REQUEST_LINE_ID!.Value, x.QTY }))
                .GroupBy(x => x.LineId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.QTY));

            var now = DateTime.Now;
            foreach (var line in request.LINES)
            {
                var ordered = used.GetValueOrDefault(line.PURCHASE_REQUEST_LINE_ID);
                if (line.ORDERED_QTY == ordered) continue;
                line.ORDERED_QTY = ordered;
                line.LAST_UPDATE_ID = userId;
                line.LAST_UPDATE_DATE = now;
            }

            var activeLines = request.LINES.Where(l => !l.IS_DELETE).ToList();
            var complete = activeLines.Count > 0 && activeLines.All(l => l.ORDERED_QTY >= l.QTY);
            await ApplyAutoCloseAsync(unitOfWork, request, complete, request.IS_CLOSED_MANUALLY, userId);

            await unitOfWork.SaveChangesAsync();
        }

        public static async Task SyncPurchaseOrderAsync(IUnitOfWork unitOfWork, int? purchaseOrderId, int userId)
        {
            if (purchaseOrderId is not int id) return;

            var order = await unitOfWork.PurchaseOrder.GetAsync(
                x => x.PURCHASE_ORDER_ID == id, q => q.Include(x => x.LINES), asNoTracking: false);
            if (order == null) return;

            var lineIds = order.LINES.Select(l => l.PURCHASE_ORDER_LINE_ID).ToList();
            var used = (await unitOfWork.GoodsReceiptLine.GetManyAsync(
                    x => x.PURCHASE_ORDER_LINE_ID != null && lineIds.Contains(x.PURCHASE_ORDER_LINE_ID.Value)
                         && !x.IS_DELETE && !x.GOODS_RECEIPT.IS_DELETE
                         && x.GOODS_RECEIPT.DOCUMENT_STATUS_CODE != DocumentStatus.Cancelled,
                    x => new { LineId = x.PURCHASE_ORDER_LINE_ID!.Value, x.QTY }))
                .GroupBy(x => x.LineId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.QTY));

            var now = DateTime.Now;
            foreach (var line in order.LINES)
            {
                var received = used.GetValueOrDefault(line.PURCHASE_ORDER_LINE_ID);
                if (line.RECEIVED_QTY == received) continue;
                line.RECEIVED_QTY = received;
                line.LAST_UPDATE_ID = userId;
                line.LAST_UPDATE_DATE = now;
            }

            var activeLines = order.LINES.Where(l => !l.IS_DELETE).ToList();
            var complete = activeLines.Count > 0 && activeLines.All(l => l.RECEIVED_QTY >= l.QTY);
            await ApplyAutoCloseAsync(unitOfWork, order, complete, order.IS_CLOSED_MANUALLY, userId);

            await unitOfWork.SaveChangesAsync();
        }

        private static async Task ApplyAutoCloseAsync(IUnitOfWork unitOfWork, IDOCUMENT_STATUS_ENTITY document, bool complete,
                                                      bool closedManually, int userId)
        {
            if (complete && document.DOCUMENT_STATUS_CODE == DocumentStatus.Approved)
            {
                await PurchaseCommon.SetStatusAsync(unitOfWork, document, DocumentStatus.Closed, userId);
            }
            else if (!complete && document.DOCUMENT_STATUS_CODE == DocumentStatus.Closed && !closedManually)
            {
                await PurchaseCommon.SetStatusAsync(unitOfWork, document, DocumentStatus.Approved, userId);
            }
        }
    }
}
