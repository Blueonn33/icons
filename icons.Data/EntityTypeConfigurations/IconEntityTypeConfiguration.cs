using icons.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace icons.Data.EntityTypeConfigurations
{
    public class IconEntityTypeConfiguration : IEntityTypeConfiguration<Icon>
    {
        public void Configure(EntityTypeBuilder<Icon> builder)
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.AverageRating)
                .HasPrecision(2, 1);

            builder.HasMany(i => i.Reviews)
                .WithOne(r => r.Icon)
                .HasForeignKey(r => r.IconId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.Sources)
                .WithOne(s => s.Icon)
                .HasForeignKey(s => s.IconId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(i => i.PublishedTime)
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
