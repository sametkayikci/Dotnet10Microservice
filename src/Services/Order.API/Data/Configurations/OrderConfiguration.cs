namespace Order.API.Data.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Entities.Order>
{
    public void Configure(EntityTypeBuilder<Entities.Order> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.UserName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.TotalPrice)
            .HasPrecision(18, 2);

        builder.Property(o => o.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.CreatedDate)
            .IsRequired();
    }
}