using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Mozaika.Model.Database;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<MaterialProduct> MaterialProducts { get; set; }

    public virtual DbSet<MaterialSupplier> MaterialSuppliers { get; set; }

    public virtual DbSet<MaterialType> MaterialTypes { get; set; }

    public virtual DbSet<PcsType> PcsTypes { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductType> ProductTypes { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplierType> SupplierTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Product;Username=postgres;Password=123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("material_pkey");

            entity.ToTable("Material");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('material_id_seq'::regclass)");
            entity.Property(e => e.CostPerUnit).HasPrecision(18, 2);
            entity.Property(e => e.MinQuantity).HasPrecision(18, 2);
            entity.Property(e => e.Name).HasColumnType("character varying");
            entity.Property(e => e.StockQuantity).HasPrecision(18, 2);

            entity.HasOne(d => d.MaterialType).WithMany(p => p.Materials)
                .HasForeignKey(d => d.MaterialTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_material_material_type");

            entity.HasOne(d => d.PcsType).WithMany(p => p.Materials)
                .HasForeignKey(d => d.PcsTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_material_pcs_type");
        });

        modelBuilder.Entity<MaterialProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Material_Product_pkey");

            entity.ToTable("Material_Product");

            entity.HasOne(d => d.Material).WithMany(p => p.MaterialProducts)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_material");

            entity.HasOne(d => d.Product).WithMany(p => p.MaterialProducts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_product");
        });

        modelBuilder.Entity<MaterialSupplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("material_supplier_pkey");

            entity.ToTable("MaterialSupplier");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('material_supplier_id_seq'::regclass)")
                .HasColumnName("id");

            entity.HasOne(d => d.Material).WithMany(p => p.MaterialSuppliers)
                .HasForeignKey(d => d.MaterialId)
                .HasConstraintName("fk_mat_sup_material");

            entity.HasOne(d => d.Supplier).WithMany(p => p.MaterialSuppliers)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("fk_mat_sup_supplier");
        });

        modelBuilder.Entity<MaterialType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("material_type_pkey");

            entity.ToTable("MaterialType");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('material_type_id_seq'::regclass)");
            entity.Property(e => e.LosePercentage).HasPrecision(6, 3);
            entity.Property(e => e.Name).HasColumnType("character varying");
        });

        modelBuilder.Entity<PcsType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pcs_type_pkey");

            entity.ToTable("PcsType");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('pcs_type_id_seq'::regclass)");
            entity.Property(e => e.Name).HasColumnType("character varying");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Product_pkey");

            entity.ToTable("Product");

            entity.Property(e => e.Name).HasColumnType("character varying");

            entity.HasOne(d => d.ProductType).WithMany(p => p.Products)
                .HasForeignKey(d => d.ProductTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_product_product_type");
        });

        modelBuilder.Entity<ProductType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("product_type_pkey");

            entity.ToTable("ProductType");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('product_type_id_seq'::regclass)");
            entity.Property(e => e.Name).HasColumnType("character varying");
            entity.Property(e => e.Ratio).HasPrecision(10, 4);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("supplier_pkey");

            entity.ToTable("Supplier");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('supplier_id_seq'::regclass)");
            entity.Property(e => e.Inn)
                .HasColumnType("character varying")
                .HasColumnName("INN");
            entity.Property(e => e.Name).HasColumnType("character varying");

            entity.HasOne(d => d.SupplierType).WithMany(p => p.Suppliers)
                .HasForeignKey(d => d.SupplierTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_supplier_supplier_type");
        });

        modelBuilder.Entity<SupplierType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("supplier_type_pkey");

            entity.ToTable("SupplierType");

            entity.Property(e => e.Id).HasDefaultValueSql("nextval('supplier_type_id_seq'::regclass)");
            entity.Property(e => e.Name).HasColumnType("character varying");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
