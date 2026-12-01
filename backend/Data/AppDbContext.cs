using Microsoft.EntityFrameworkCore;
using AutoLatino.Backend.Models;

namespace AutoLatino.Backend.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleImage> VehicleImages => Set<VehicleImage>();
    public DbSet<CreditApplication> CreditApplications => Set<CreditApplication>();
    public DbSet<CreditApplicationFile> CreditApplicationFiles => Set<CreditApplicationFile>();
    public DbSet<Contact> Contacts => Set<Contact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.ToTable("vehicles");
            entity.HasKey(vehicle => vehicle.Id);
            entity.Property(vehicle => vehicle.Id)
                .HasColumnName("id")
                .HasColumnType("text")
                .HasDefaultValueSql("gen_random_uuid()::text");
            entity.Property(vehicle => vehicle.Brand).HasColumnName("brand").HasColumnType("text").IsRequired();
            entity.Property(vehicle => vehicle.Model).HasColumnName("model").HasColumnType("text").IsRequired();
            entity.Property(vehicle => vehicle.Year).HasColumnName("year");
            entity.Property(vehicle => vehicle.Price).HasColumnName("price").HasPrecision(14, 2);
            entity.Property(vehicle => vehicle.Km).HasColumnName("km");
            entity.Property(vehicle => vehicle.Transmission).HasColumnName("transmission").HasColumnType("text").IsRequired();
            entity.Property(vehicle => vehicle.Features).HasColumnName("features").HasColumnType("text");

            entity.HasMany(vehicle => vehicle.Images)
                .WithOne(image => image.Vehicle)
                .HasForeignKey(image => image.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VehicleImage>(entity =>
        {
            entity.ToTable("vehicle_images", table =>
                table.HasCheckConstraint("CK_vehicle_images_posicion", "posicion BETWEEN 1 AND 5"));
            entity.HasKey(image => image.Id);
            entity.Property(image => image.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(image => image.VehicleId).HasColumnName("vehicle_id").HasColumnType("text").IsRequired();
            entity.Property(image => image.Url).HasColumnName("url").HasColumnType("text").IsRequired();
            entity.Property(image => image.Posicion).HasColumnName("posicion").IsRequired();
            entity.HasIndex(image => new { image.VehicleId, image.Posicion }).IsUnique();
        });

        modelBuilder.Entity<CreditApplication>(entity =>
        {
            entity.ToTable("credit_applications");
            entity.HasKey(application => application.Id);
            entity.Property(application => application.Id)
                .HasColumnName("id")
                .HasColumnType("text")
                .HasDefaultValueSql("gen_random_uuid()::text");
            entity.Property(application => application.Nombres).HasColumnName("nombres").HasColumnType("text").IsRequired();
            entity.Property(application => application.Cedula).HasColumnName("cedula").HasColumnType("text").IsRequired();
            entity.Property(application => application.Celular).HasColumnName("celular").HasColumnType("text").IsRequired();
            entity.Property(application => application.Email).HasColumnName("email").HasColumnType("text").IsRequired();
            entity.Property(application => application.Ocupacion).HasColumnName("ocupacion").HasColumnType("text").IsRequired();
            entity.Property(application => application.Ingresos).HasColumnName("ingresos").HasColumnType("text").IsRequired();
            entity.Property(application => application.RefPersonalNombre).HasColumnName("refPersonalNombre").HasColumnType("text").IsRequired();
            entity.Property(application => application.RefPersonalTel).HasColumnName("refPersonalTel").HasColumnType("text").IsRequired();
            entity.Property(application => application.RefFamiliarNombre).HasColumnName("refFamiliarNombre").HasColumnType("text").IsRequired();
            entity.Property(application => application.RefFamiliarTel).HasColumnName("refFamiliarTel").HasColumnType("text").IsRequired();
            entity.Property(application => application.Estado).HasColumnName("estado").HasColumnType("text").HasDefaultValue("Inicial").IsRequired();
            entity.Property(application => application.RazonNegacion).HasColumnName("razonNegacion").HasColumnType("text");
            entity.Property(application => application.CreatedAt)
                .HasColumnName("createdAt")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(application => application.UpdatedAt)
                .HasColumnName("updatedAt")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasMany(application => application.Files)
                .WithOne(file => file.CreditApplication)
                .HasForeignKey(file => file.CreditApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CreditApplicationFile>(entity =>
        {
            entity.ToTable("credit_application_files", table =>
            {
                table.HasCheckConstraint("CK_credit_application_files_position", "position BETWEEN 1 AND 2");
                table.HasCheckConstraint("CK_credit_application_files_resourceType", "\"resourceType\" IN ('image', 'raw')");
            });
            entity.HasKey(file => file.Id);
            entity.Property(file => file.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(file => file.CreditApplicationId)
                .HasColumnName("credit_application_id")
                .HasColumnType("text")
                .IsRequired();
            entity.Property(file => file.Archivos).HasColumnName("archivos").HasColumnType("text").IsRequired();
            entity.Property(file => file.ResourceType).HasColumnName("resourceType").HasColumnType("text").IsRequired();
            entity.Property(file => file.Position).HasColumnName("position").IsRequired();
            entity.HasIndex(file => new { file.CreditApplicationId, file.Position }).IsUnique();
        });

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.ToTable("contacts");
            entity.HasKey(contact => contact.Id);
            entity.Property(contact => contact.Id)
                .HasColumnName("id")
                .HasColumnType("text")
                .HasDefaultValueSql("gen_random_uuid()::text");
            entity.Property(contact => contact.Nombre).HasColumnName("nombre").HasColumnType("text").IsRequired();
            entity.Property(contact => contact.Celular).HasColumnName("celular").HasColumnType("text").IsRequired();
            entity.Property(contact => contact.Email).HasColumnName("email").HasColumnType("text").IsRequired();
            entity.Property(contact => contact.Asunto).HasColumnName("asunto").HasColumnType("text").IsRequired();
            entity.Property(contact => contact.Mensaje).HasColumnName("mensaje").HasColumnType("text").IsRequired();
            entity.Property(contact => contact.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
