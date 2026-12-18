using System.Linq.Expressions;
using PP_ERP.Application.Exceptions;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.DTO.Product;

namespace PP_ERP.Application.Organization.Product
{
    /// <summary>
    /// งานที่ใช้ร่วมกันระหว่าง handler ของ PRODUCT: ตรวจข้อมูล, คัดลอกค่าจาก PARAM และ map เป็น DTO
    /// </summary>
    internal static class ProductHelper
    {
        public static readonly Expression<Func<PRODUCT, RESULT_PRODUCT_DTO>> Projection = x => new RESULT_PRODUCT_DTO
        {
            PRODUCT_ID = x.PRODUCT_ID,
            PRODUCT_CODE = x.PRODUCT_CODE,
            PRODUCT_NAME = x.PRODUCT_NAME,
            PRODUCT_NAME_ENG = x.PRODUCT_NAME_ENG,
            BARCODE = x.BARCODE,
            UOM_ID = x.UOM_ID,
            IS_STOCK_ITEM = x.IS_STOCK_ITEM,
            PURCHASE_PRICE = x.PURCHASE_PRICE,
            SALE_PRICE = x.SALE_PRICE,
            COMMENTS = x.COMMENTS,
            UOM_NAME = x.UOM.UOM_NAME,
            IS_ACTIVE = x.IS_ACTIVE,
            IS_DELETE = x.IS_DELETE,
            CREATED_BY_ID = x.CREATED_BY_ID,
            CREATED_DATE = x.CREATED_DATE,
            LAST_UPDATE_ID = x.LAST_UPDATE_ID,
            LAST_UPDATE_DATE = x.LAST_UPDATE_DATE,
            ROW_UN = x.ROW_UN
        };

        public static async Task ValidateAsync(IUnitOfWork unitOfWork, PARAM_PRODUCT_DTO data, int? excludeId)
        {
            if (string.IsNullOrWhiteSpace(data.PRODUCT_CODE))
                throw new ValidationException("กรุณาระบุรหัสสินค้า");

            if (string.IsNullOrWhiteSpace(data.PRODUCT_NAME))
                throw new ValidationException("กรุณาระบุชื่อสินค้า");

            if (data.PURCHASE_PRICE < 0)
                throw new ValidationException("ราคาซื้อต้องไม่ติดลบ");

            if (data.SALE_PRICE < 0)
                throw new ValidationException("ราคาขายต้องไม่ติดลบ");

            var code = data.PRODUCT_CODE!.Trim();
            var duplicated = await unitOfWork.Product.AnyAsync(x =>
                x.PRODUCT_CODE == code && !x.IS_DELETE && (excludeId == null || x.PRODUCT_ID != excludeId));
            if (duplicated)
                throw new ConflictException($"รหัสสินค้า '{code}' มีอยู่แล้ว");

            if (!await unitOfWork.Uom.AnyAsync(x => x.UOM_ID == data.UOM_ID && x.IS_ACTIVE && !x.IS_DELETE))
                throw new ValidationException("ไม่พบหน่วยนับที่เลือก");
        }

        public static async Task EnsureCanDeleteAsync(IUnitOfWork unitOfWork, int id)
        {
            var used = await unitOfWork.PurchaseRequestLine.AnyAsync(x => x.PRODUCT_ID == id && !x.IS_DELETE && !x.PURCHASE_REQUEST.IS_DELETE)
                       || await unitOfWork.PurchaseOrderLine.AnyAsync(x => x.PRODUCT_ID == id && !x.IS_DELETE && !x.PURCHASE_ORDER.IS_DELETE)
                       || await unitOfWork.GoodsReceiptLine.AnyAsync(x => x.PRODUCT_ID == id && !x.IS_DELETE && !x.GOODS_RECEIPT.IS_DELETE);
            if (used)
                throw new ConflictException("ลบสินค้าไม่ได้ เพราะมีเอกสารจัดซื้อใช้งานอยู่ (ปิดใช้งานแทนได้)");

            var usedInStock = await unitOfWork.StockAdjustmentLine.AnyAsync(x => x.PRODUCT_ID == id && !x.IS_DELETE && !x.STOCK_ADJUSTMENT.IS_DELETE)
                              || await unitOfWork.StockTransaction.AnyAsync(x => x.PRODUCT_ID == id && !x.IS_DELETE);
            if (usedInStock)
                throw new ConflictException("ลบสินค้าไม่ได้ เพราะมีรายการสต็อกหรือใบปรับปรุงสต็อกใช้งานอยู่ (ปิดใช้งานแทนได้)");
        }

        /// <summary>
        /// สินค้าที่มีความเคลื่อนไหวสต็อกแล้ว เปลี่ยนหน่วยนับหรือเลิกติดตามสต็อกไม่ได้ (จำนวนและต้นทุนเดิมจะผิด)
        /// </summary>
        public static async Task EnsureStockSettingsUnchangedAsync(IUnitOfWork unitOfWork, PRODUCT entity, PARAM_PRODUCT_DTO data)
        {
            if (entity.UOM_ID == data.UOM_ID && entity.IS_STOCK_ITEM == data.IS_STOCK_ITEM) return;

            var hasStock = await unitOfWork.StockTransaction.AnyAsync(x => x.PRODUCT_ID == entity.PRODUCT_ID && !x.IS_DELETE);
            if (!hasStock) return;

            if (entity.UOM_ID != data.UOM_ID)
                throw new ConflictException("เปลี่ยนหน่วยนับไม่ได้ เพราะสินค้านี้มีความเคลื่อนไหวสต็อกแล้ว");
            throw new ConflictException("เลิกติดตามสต็อกไม่ได้ เพราะสินค้านี้มีความเคลื่อนไหวสต็อกแล้ว");
        }

        public static void Apply(PRODUCT entity, PARAM_PRODUCT_DTO data)
        {
            entity.PRODUCT_CODE = data.PRODUCT_CODE!.Trim();
            entity.PRODUCT_NAME = data.PRODUCT_NAME!.Trim();
            entity.PRODUCT_NAME_ENG = string.IsNullOrWhiteSpace(data.PRODUCT_NAME_ENG) ? null : data.PRODUCT_NAME_ENG.Trim();
            entity.BARCODE = string.IsNullOrWhiteSpace(data.BARCODE) ? null : data.BARCODE.Trim();
            entity.UOM_ID = data.UOM_ID;
            entity.IS_STOCK_ITEM = data.IS_STOCK_ITEM;
            entity.PURCHASE_PRICE = data.PURCHASE_PRICE;
            entity.SALE_PRICE = data.SALE_PRICE;
            entity.COMMENTS = string.IsNullOrWhiteSpace(data.COMMENTS) ? null : data.COMMENTS.Trim();
            entity.IS_ACTIVE = data.IS_ACTIVE;
        }

        public static async Task<RESULT_PRODUCT_DTO?> GetResultAsync(IUnitOfWork unitOfWork, int id)
        {
            var rows = await unitOfWork.Product.GetManyAsync(x => x.PRODUCT_ID == id && !x.IS_DELETE, Projection);
            return rows.FirstOrDefault();
        }
    }
}
