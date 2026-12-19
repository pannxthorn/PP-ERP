using PP_ERP.Application.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using PP_ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PP_ERP.Application.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        #region [Repository]

        IRepositories<BRANCH> Branch { get; }
        IRepositories<COMPANY> Company { get; }
        IRepositories<DOCUMENT_RUNNING> DocumentRunning { get; }
        IRepositories<DOCUMENT_RUNNING_SETTING> DocumentRunningSetting { get; }
        IRepositories<DOCUMENT_RUNNING_SETTING_BRANCH> DocumentRunningSettingBranch { get; }
        IRepositories<FLEX> Flex { get; }
        IRepositories<FLEX_ITEM> FlexItem { get; }
        IRepositories<SYS_USER> User { get; }
        IRepositories<ROLE> Role { get; }
        IRepositories<ROLE_PERMISSION> RolePermission { get; }
        IRepositories<USER_ROLE> UserRole { get; }
        IRepositories<VENDOR> Vendor { get; }
        IRepositories<CUSTOMER> Customer { get; }
        IRepositories<UOM> Uom { get; }
        IRepositories<PAYMENT_TERM> PaymentTerm { get; }
        IRepositories<PRODUCT> Product { get; }
        IRepositories<PURCHASE_REQUEST> PurchaseRequest { get; }
        IRepositories<PURCHASE_REQUEST_LINE> PurchaseRequestLine { get; }
        IRepositories<PURCHASE_ORDER> PurchaseOrder { get; }
        IRepositories<PURCHASE_ORDER_LINE> PurchaseOrderLine { get; }
        IRepositories<GOODS_RECEIPT> GoodsReceipt { get; }
        IRepositories<GOODS_RECEIPT_LINE> GoodsReceiptLine { get; }
        IRepositories<STOCK_TRANSACTION> StockTransaction { get; }
        IRepositories<STOCK_COST_ALLOCATION> StockCostAllocation { get; }
        IRepositories<STOCK_ADJUSTMENT> StockAdjustment { get; }
        IRepositories<STOCK_ADJUSTMENT_LINE> StockAdjustmentLine { get; }

        #endregion [Repository]

        Task SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task ExecuteInTransactionAsync(Func<Task> operation);
        Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation);
    }
}
