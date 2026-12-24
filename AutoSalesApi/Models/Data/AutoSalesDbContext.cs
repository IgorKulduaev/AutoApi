using System;
using System.Collections.Generic;
using AutoSalesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoSalesApi.Models.Data;

public partial class AutoSalesDbContext : DbContext
{
    public AutoSalesDbContext(DbContextOptions<AutoSalesDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Model> Models { get; set; }

    public virtual DbSet<Offer> Offers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<PriceList> PriceLists { get; set; }

    public virtual DbSet<Producer> Producers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("Client_pkey");

            entity.ToTable("Client");

            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .HasDefaultValueSql("''::character varying");
            entity.Property(e => e.FIO)
                .HasMaxLength(100)
                .HasColumnName("FIO");
            entity.Property(e => e.Phone)
                .HasMaxLength(30)
                .HasDefaultValueSql("''::character varying");
        });

        modelBuilder.Entity<Model>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("Model_pkey");

            entity.ToTable("Model");

            entity.Property(e => e.Color)
                .HasMaxLength(50)
                .HasDefaultValueSql("''::character varying");
            entity.Property(e => e.DoorCount).HasDefaultValue(4);
            entity.Property(e => e.ModelCode).HasMaxLength(20);
            entity.Property(e => e.ModelName).HasMaxLength(100);
            entity.Property(e => e.MotorPower)
                .HasMaxLength(50)
                .HasDefaultValueSql("''::character varying");
            entity.Property(e => e.Transmission)
                .HasMaxLength(50)
                .HasDefaultValueSql("''::character varying");
            entity.Property(e => e.Upholstery)
                .HasMaxLength(50)
                .HasDefaultValueSql("''::character varying");
        });

        modelBuilder.Entity<Offer>(entity =>
        {
            entity.HasKey(e => e.OfferId).HasName("Offer_pkey");

            entity.ToTable("Offer");

            entity.HasIndex(e => new { e.ProducerId, e.ModelId }, "Offer_ProducerId_ModelId_key").IsUnique();

            entity.HasOne(d => d.Model).WithMany(p => p.Offers)
                .HasForeignKey(d => d.ModelId)
                .HasConstraintName("Offer_Model_fkey");

            entity.HasOne(d => d.Producer).WithMany(p => p.Offers)
                .HasForeignKey(d => d.ProducerId)
                .HasConstraintName("Offer_Producer_fkey");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("Order_pkey");

            entity.ToTable("Order");

            entity.HasIndex(e => e.OrderNumber, "Order_OrderNumber_key").IsUnique();

            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.OrderNumber).HasMaxLength(20);
            entity.Property(e => e.TotalCost).HasPrecision(12, 2);

            entity.HasOne(d => d.Client).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("Order_Client_fkey");

            entity.HasOne(d => d.Model).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ModelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("Order_Model_fkey");
        });

        modelBuilder.Entity<PriceList>(entity =>
        {
            entity.HasKey(e => e.PriceId).HasName("PriceList_pkey");

            entity.ToTable("PriceList");

            entity.HasIndex(e => e.ModelId, "PriceList_ModelId_key").IsUnique();

            entity.Property(e => e.PrepCost).HasPrecision(12, 2);
            entity.Property(e => e.Price).HasPrecision(12, 2);
            entity.Property(e => e.TransportCost).HasPrecision(12, 2);

            entity.HasOne(d => d.Model).WithOne(p => p.PriceList)
                .HasForeignKey<PriceList>(d => d.ModelId)
                .HasConstraintName("PriceList_Model_fkey");
        });

        modelBuilder.Entity<Producer>(entity =>
        {
            entity.HasKey(e => e.ProducerId).HasName("Producer_pkey");

            entity.ToTable("Producer");

            entity.Property(e => e.CompanyCode).HasMaxLength(20);
            entity.Property(e => e.CompanyName).HasMaxLength(100);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasDefaultValueSql("''::character varying");
            entity.Property(e => e.Phone)
                .HasMaxLength(30)
                .HasDefaultValueSql("''::character varying");
            entity.Property(e => e.Website).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
