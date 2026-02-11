using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Hishab360.Web.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity.Module_Builder;
using Hishab360.DTO.Entity;
using Microsoft.AspNetCore.Identity;

namespace Hishab360.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Company_Entity> Company { get; set; }
        public DbSet<Employee_Entity> Employee { get; set; }
        public DbSet<Item_Entity> Item { get; set; }
        public DbSet<Customer_Entity> Customer { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<DailyExpense_Entity> DailyExpense { get; set; }
        public DbSet<Store_Entity> Store { get; set; }
        public DbSet<Supplier_Entity> Supplier { get; set; }
        public DbSet<Season_Entity> Season { get; set; }
        public DbSet<PurchaseItem_Entity> PurchaseItem { get; set; }
        public DbSet<StoreWiseItems_Entity> StoreWiseItems { get; set; }
        public DbSet<Purchase_Entity> Purchase { get; set; }
        public DbSet<ProductionExpense_Entity> ProductionExpense { get; set; }
        public DbSet<ProductionCollection_Entity> ProductionCollection { get; set; }
        public DbSet<ProductionExpensePayment_Entity> ProductionExpensePayment { get; set; }
        public DbSet<DailyMaterialUsage_Entity> DailyMaterialUsage { get; set; }
        public DbSet<HajiraExpense_Entity> HajiraExpense { get; set; }
        public DbSet<GovtExpense_Entity> GovtExpense { get; set; }
        public DbSet<ProductionItem_Entity> ProductionItem { get; set; }
        public DbSet<AddProductionItemHistory_Entity> AddProductionItemHistory { get; set; }
        public DbSet<ProductConvertHistory_Entity> ProductConvertHistory { get; set; }
        public DbSet<Order_Entity> Order { get; set; }
        public DbSet<Delivery_Entity> Delivery { get; set; }
        public DbSet<SalesPayments_Entity> SalesPayments { get; set; }
    }
}