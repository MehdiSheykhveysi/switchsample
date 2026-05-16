using Microsoft.EntityFrameworkCore;
using TopUpService.Domain.Entities;

namespace TopUpService.Infrastrructure.Storages;

public class TopUpDbContext : DbContext
{
    public TopUpDbContext(DbContextOptions<TopUpDbContext> options)
        : base(options)
    {
    }

    public DbSet<TopUpRequest> TopUpRequests { get; set; }
    public DbSet<TopUpResponse> TopUpResponse { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TopUpRequest>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.RequestId)
                    .IsRequired()
                    .HasMaxLength(100);

            builder.Property(x => x.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.ChargeAmount)
                 .IsRequired();
        });

        modelBuilder.Entity<TopUpResponse>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.RequestId)
                    .IsRequired()
                    .HasMaxLength(100);

            builder.Property(x => x.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.ChargeAmount)
                 .IsRequired();
        });
    }
}
