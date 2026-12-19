using PP_ERP.Application.Repositories;
using PP_ERP.Application.UnitOfWork;
using PP_ERP.Domain.Entities;
using PP_ERP.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PP_ERP.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction _transaction;
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        #region [Repository Instances]
        private IRepositories<BRANCH> _branch;
        private IRepositories<COMPANY> _company;
        private IRepositories<DOCUMENT_RUNNING> _documentRunning;
        private IRepositories<DOCUMENT_RUNNING_SETTING> _documentRunningSetting;
        private IRepositories<DOCUMENT_RUNNING_SETTING_BRANCH> _documentRunningSettingBranch;
        private IRepositories<FLEX> _flex;
        private IRepositories<FLEX_ITEM> _flexItem;
        private IRepositories<SYS_USER> _user;
        private IRepositories<ROLE> _role;
        private IRepositories<ROLE_PERMISSION> _rolePermission;
        private IRepositories<USER_ROLE> _userRole;
        private IRepositories<VENDOR> _vendor;
        private IRepositories<CUSTOMER> _customer;
        private IRepositories<UOM> _uom;
        private IRepositories<PAYMENT_TERM> _paymentTerm;
        private IRepositories<PRODUCT> _product;
        private IRepositories<PURCHASE_REQUEST> _purchaseRequest;
        private IRepositories<PURCHASE_REQUEST_LINE> _purchaseRequestLine;
        private IRepositories<PURCHASE_ORDER> _purchaseOrder;
        private IRepositories<PURCHASE_ORDER_LINE> _purchaseOrderLine;
        private IRepositories<GOODS_RECEIPT> _goodsReceipt;
        private IRepositories<GOODS_RECEIPT_LINE> _goodsReceiptLine;
        private IRepositories<STOCK_TRANSACTION>? _stockTransaction;
        private IRepositories<STOCK_COST_ALLOCATION>? _stockCostAllocation;
        private IRepositories<STOCK_ADJUSTMENT>? _stockAdjustment;
        private IRepositories<STOCK_ADJUSTMENT_LINE>? _stockAdjustmentLine;

        #endregion [Repository instances]

        #region [Repository Properties]
        public IRepositories<BRANCH> Branch
        {
            get { return _branch ??= new Repositories<BRANCH>(_context); }
        }

        public IRepositories<COMPANY> Company
        {
            get { return _company ??= new Repositories<COMPANY>(_context); }
        }

        public IRepositories<DOCUMENT_RUNNING> DocumentRunning
        {
            get { return _documentRunning ??= new Repositories<DOCUMENT_RUNNING>(_context); }
        }

        public IRepositories<DOCUMENT_RUNNING_SETTING> DocumentRunningSetting
        {
            get { return _documentRunningSetting ??= new Repositories<DOCUMENT_RUNNING_SETTING>(_context); }
        }

        public IRepositories<DOCUMENT_RUNNING_SETTING_BRANCH> DocumentRunningSettingBranch
        {
            get { return _documentRunningSettingBranch ??= new Repositories<DOCUMENT_RUNNING_SETTING_BRANCH>(_context); }
        }

        public IRepositories<FLEX> Flex
        {
            get { return _flex ??= new Repositories<FLEX>(_context); }
        }

        public IRepositories<FLEX_ITEM> FlexItem
        {
            get { return _flexItem ??= new Repositories<FLEX_ITEM>(_context); }
        }

        public IRepositories<SYS_USER> User
        {
            get { return _user ??= new Repositories<SYS_USER>(_context); }
        }

        public IRepositories<ROLE> Role
        {
            get { return _role ??= new Repositories<ROLE>(_context); }
        }

        public IRepositories<ROLE_PERMISSION> RolePermission
        {
            get { return _rolePermission ??= new Repositories<ROLE_PERMISSION>(_context); }
        }

        public IRepositories<USER_ROLE> UserRole
        {
            get { return _userRole ??= new Repositories<USER_ROLE>(_context); }
        }

        public IRepositories<VENDOR> Vendor
        {
            get { return _vendor ??= new Repositories<VENDOR>(_context); }
        }

        public IRepositories<CUSTOMER> Customer
        {
            get { return _customer ??= new Repositories<CUSTOMER>(_context); }
        }

        public IRepositories<UOM> Uom
        {
            get { return _uom ??= new Repositories<UOM>(_context); }
        }

        public IRepositories<PAYMENT_TERM> PaymentTerm
        {
            get { return _paymentTerm ??= new Repositories<PAYMENT_TERM>(_context); }
        }

        public IRepositories<PRODUCT> Product
        {
            get { return _product ??= new Repositories<PRODUCT>(_context); }
        }

        public IRepositories<PURCHASE_REQUEST> PurchaseRequest
        {
            get { return _purchaseRequest ??= new Repositories<PURCHASE_REQUEST>(_context); }
        }

        public IRepositories<PURCHASE_REQUEST_LINE> PurchaseRequestLine
        {
            get { return _purchaseRequestLine ??= new Repositories<PURCHASE_REQUEST_LINE>(_context); }
        }

        public IRepositories<PURCHASE_ORDER> PurchaseOrder
        {
            get { return _purchaseOrder ??= new Repositories<PURCHASE_ORDER>(_context); }
        }

        public IRepositories<PURCHASE_ORDER_LINE> PurchaseOrderLine
        {
            get { return _purchaseOrderLine ??= new Repositories<PURCHASE_ORDER_LINE>(_context); }
        }

        public IRepositories<GOODS_RECEIPT> GoodsReceipt
        {
            get { return _goodsReceipt ??= new Repositories<GOODS_RECEIPT>(_context); }
        }

        public IRepositories<GOODS_RECEIPT_LINE> GoodsReceiptLine
        {
            get { return _goodsReceiptLine ??= new Repositories<GOODS_RECEIPT_LINE>(_context); }
        }
        public IRepositories<STOCK_TRANSACTION> StockTransaction
        {
            get { return _stockTransaction ??= new Repositories<STOCK_TRANSACTION>(_context); }
        }

        public IRepositories<STOCK_COST_ALLOCATION> StockCostAllocation
        {
            get { return _stockCostAllocation ??= new Repositories<STOCK_COST_ALLOCATION>(_context); }
        }

        public IRepositories<STOCK_ADJUSTMENT> StockAdjustment
        {
            get { return _stockAdjustment ??= new Repositories<STOCK_ADJUSTMENT>(_context); }
        }

        public IRepositories<STOCK_ADJUSTMENT_LINE> StockAdjustmentLine
        {
            get { return _stockAdjustmentLine ??= new Repositories<STOCK_ADJUSTMENT_LINE>(_context); }
        }
        #endregion [Repository Properties]

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            if (_transaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress.");
            }

            _transaction = await _context.Database.BeginTransactionAsync();
            return _transaction;
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("No transaction in progress.");
            }

            try
            {
                await SaveChangesAsync();
                await _transaction.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("No transaction in progress.");
            }

            try
            {
                await _transaction.RollbackAsync();
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // Log exception here
                throw new Exception("An error occurred while saving changes to the database.", ex);
            }
        }

        public async Task ExecuteInTransactionAsync(Func<Task> operation)
        {
            if (_transaction != null)
            {
                // ถ้ามี transaction อยู่แล้ว ใช้ transaction เดิม (Nested Transaction)
                await operation();
                return;
            }

            using var transaction = await BeginTransactionAsync();

            try
            {
                await operation();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
            finally
            {
                _transaction = null;
            }
        }

        public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation)
        {
            if (_transaction != null)
            {
                return await operation();
            }

            using var transaction = await BeginTransactionAsync();

            try
            {
                var result = await operation();
                await transaction.CommitAsync();
                return result;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
            finally
            {
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }
    }
}
