using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Shop.Management.DBContext.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Attribute> Attributes { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductAttributeValue> ProductAttributeValues { get; set; }

    public virtual DbSet<Shop> Shops { get; set; }

    public virtual DbSet<ShopType> ShopTypes { get; set; }

    public virtual DbSet<ShopTypeAttribute> ShopTypeAttributes { get; set; }

    public virtual DbSet<SubProductCategory> SubProductCategories { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<UnitType> UnitTypes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Page> Pages { get; set; }

    public virtual DbSet<UserPagePermission> UserPagePermissions { get; set; }
    public virtual DbSet<UserShopMapping> UserShopMappings { get; set; }
    public virtual DbSet<RoleTemplate> RoleTemplates { get; set; }
    public virtual DbSet<RoleTemplatePermission> RoleTemplatePermissions { get; set; }
    public virtual DbSet<SubUserDetail> SubUserDetails { get; set; }
    public virtual DbSet<AuditLog> AuditLogs { get; set; }
    public virtual DbSet<Bill> Bills { get; set; }
    public virtual DbSet<BillItem> BillItems { get; set; }
    public virtual DbSet<Expense> Expenses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attribute>(entity =>
        {
            entity.HasKey(e => e.AttributeId).HasName("PK__Attribut__C18929EAC024258C");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Categori__D54EE9B4C8FF885F");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.SortOrder).HasDefaultValue(0);

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasConstraintName("FK_Categories_Parent");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__Products__47027DF5FCA8D30E");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ReorderLevel).HasDefaultValue(10);
            entity.Property(e => e.StockQty).HasDefaultValue(0);

            entity.HasOne(d => d.SubCategory).WithMany(p => p.Products).HasConstraintName("FK__Products__SubCategory");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Products).HasConstraintName("FK__Products__suppli__4222D4EF");
        });

        modelBuilder.Entity<ProductAttributeValue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProductA__3214EC074C638542");
        });

        modelBuilder.Entity<Shop>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<ShopType>(entity =>
        {
            entity.HasKey(e => e.ShopTypeId).HasName("PK_Config_ShopTypes");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<ShopTypeAttribute>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ShopType__3214EC0722AAD2F6");

            entity.Property(e => e.IsRequired).HasDefaultValue(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<SubProductCategory>(entity =>
        {
            entity.HasKey(e => e.SubCategoryId).HasName("PK__SubProdu__F7A5CC26B0720306");

            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Category).WithMany(p => p.SubProductCategories).HasConstraintName("FK_SubProduct_Categories_Parent");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PK__Supplier__6EE594E8ADCCD9B2");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<UnitType>(entity =>
        {
            entity.HasKey(e => e.UnitTypeId).HasName("PK__UnitType__1B7AB934C88E9895");

            entity.Property(e => e.IsActive)
                .HasColumnName("IsActive")
                .HasDefaultValue(true);

            entity.Property(e => e.IsDeleted)
                .HasColumnName("IsDeleted")
                .HasDefaultValue(false);

            entity.Property(e => e.CreatedBy)
                .HasColumnName("CreatedBy")
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.CreatedDate)
                .HasColumnName("CreatedDate")
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.UpdateBy)
                .HasColumnName("UpdateBy")
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.UpdateDate)
                .HasColumnName("UpdateDate")
                .HasColumnType("datetime");

            entity.Property(e => e.DeletedBy)
                .HasColumnName("DeletedBy")
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.DeletedDate)
                .HasColumnName("DeletedDate")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK_Roles");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK_Users");

            entity.HasIndex(e => e.Email).IsUnique().HasDatabaseName("UQ_Users_Email");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_Users_Roles");

            entity.HasOne(d => d.ParentUser).WithMany(p => p.SubUsers)
                .HasForeignKey(d => d.ParentUserId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_Users_Parent");
        });

        modelBuilder.Entity<Page>(entity =>
        {
            entity.HasKey(e => e.PageId).HasName("PK_Pages");

            entity.HasIndex(e => e.PageKey).IsUnique().HasDatabaseName("UQ_Pages_PageKey");

            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<UserPagePermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_UserPagePermissions");

            entity.HasIndex(e => new { e.UserId, e.PageId }).IsUnique().HasDatabaseName("UQ_UPP_UserPage");

            entity.Property(e => e.CanView).HasDefaultValue(true);
            entity.Property(e => e.CanAdd).HasDefaultValue(false);
            entity.Property(e => e.CanEdit).HasDefaultValue(false);
            entity.Property(e => e.CanDelete).HasDefaultValue(false);
            entity.Property(e => e.AssignedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User).WithMany(p => p.UserPagePermissions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_UPP_Users");

            entity.HasOne(d => d.Page).WithMany(p => p.UserPagePermissions)
                .HasForeignKey(d => d.PageId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_UPP_Pages");
        });

        modelBuilder.Entity<UserShopMapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_UserShopMapping");
            entity.Property(e => e.AssignedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.User).WithMany(p => p.UserShopMappings)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_UserShopMapping_Users");

            entity.HasOne(d => d.Shop).WithMany(p => p.UserShopMappings)
                .HasForeignKey(d => d.ShopId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_UserShopMapping_Shops");
        });

        modelBuilder.Entity<RoleTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_RoleTemplates");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.ParentUser).WithMany(p => p.RoleTemplates)
                .HasForeignKey(d => d.ParentUserId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_RoleTemplates_Users");
        });

        modelBuilder.Entity<RoleTemplatePermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_RoleTemplatePermissions");

            entity.HasOne(d => d.RoleTemplate).WithMany(p => p.RoleTemplatePermissions)
                .HasForeignKey(d => d.TemplateId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_RTP_RoleTemplates");

            entity.HasOne(d => d.Page).WithMany(p => p.RoleTemplatePermissions)
                .HasForeignKey(d => d.PageId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_RTP_Pages");
        });

        modelBuilder.Entity<SubUserDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SubUserDetails");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User).WithOne(p => p.SubUserDetail)
                .HasForeignKey<SubUserDetail>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_SubUserDetails_Users");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_AuditLogs");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_AuditLogs_Users");
        });

        modelBuilder.Entity<Bill>(entity =>
        {
            entity.HasKey(e => e.BillId).HasName("PK_Bills");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Date).HasDefaultValueSql("(getdate())");
            entity.HasIndex(e => e.BillNumber).IsUnique();

            entity.HasOne(d => d.Shop).WithMany()
                .HasForeignKey(d => d.ShopId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_Bills_Shops");
        });

        modelBuilder.Entity<BillItem>(entity =>
        {
            entity.HasKey(e => e.BillItemId).HasName("PK_BillItems");

            entity.HasOne(d => d.Bill).WithMany(p => p.BillItems)
                .HasForeignKey(d => d.BillId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_BillItems_Bills");

            entity.HasOne(d => d.Product).WithMany()
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_BillItems_Products");
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.HasKey(e => e.ExpenseId).HasName("PK_Expenses");
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Date).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Shop).WithMany()
                .HasForeignKey(d => d.ShopId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_Expenses_Shops");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
