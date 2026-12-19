using Microsoft.EntityFrameworkCore;
using PP_ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PP_ERP.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        #region [Entities]

        public DbSet<BRANCH> BRANCH { get; set; }
        public DbSet<COMPANY> COMPANY { get; set; }
        public DbSet<SYS_USER> USER { get; set; }
        public DbSet<FLEX> FLEX { get; set; }
        public DbSet<FLEX_ITEM> FLEX_ITEM { get; set; }
        public DbSet<PURCHASE_ORDER> PURCHASE_ORDER { get; set; }
        public DbSet<PURCHASE_ORDER_LINE> PURCHASE_ORDER_LINE { get; set; }
        public DbSet<PURCHASE_REQUEST> PURCHASE_REQUEST { get; set; }
        public DbSet<PURCHASE_REQUEST_LINE> PURCHASE_REQUEST_LINE { get; set; }
        public DbSet<GOODS_RECEIPT> GOODS_RECEIPT { get; set; }
        public DbSet<GOODS_RECEIPT_LINE> GOODS_RECEIPT_LINE { get; set; }
        public DbSet<VENDOR> VENDOR { get; set; }
        public DbSet<DOCUMENT_RUNNING> DOCUMENT_RUNNING { get; set; }
        public DbSet<DOCUMENT_RUNNING_SETTING> DOCUMENT_RUNNING_SETTING { get; set; }
        public DbSet<DOCUMENT_RUNNING_SETTING_BRANCH> DOCUMENT_RUNNING_SETTING_BRANCH { get; set; }
        public DbSet<ROLE> ROLE { get; set; }
        public DbSet<ROLE_PERMISSION> ROLE_PERMISSION { get; set; }
        public DbSet<USER_ROLE> USER_ROLE { get; set; }
        public DbSet<CUSTOMER> CUSTOMER { get; set; }
        public DbSet<UOM> UOM { get; set; }
        public DbSet<PAYMENT_TERM> PAYMENT_TERM { get; set; }
        public DbSet<PRODUCT> PRODUCT { get; set; }
        public DbSet<STOCK_TRANSACTION> STOCK_TRANSACTION { get; set; }
        public DbSet<STOCK_COST_ALLOCATION> STOCK_COST_ALLOCATION { get; set; }
        public DbSet<STOCK_ADJUSTMENT> STOCK_ADJUSTMENT { get; set; }
        public DbSet<STOCK_ADJUSTMENT_LINE> STOCK_ADJUSTMENT_LINE { get; set; }

        #endregion [Entities]


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
