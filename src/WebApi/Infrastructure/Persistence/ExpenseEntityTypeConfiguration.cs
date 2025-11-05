using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApi.Domain.Entities;

namespace WebApi.Infrastructure.Persistence;

internal sealed class ExpenseEntityTypeConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("expenses");
        builder.HasKey(p => p.Id);
  
        builder.Property(p => p.Id)
   .HasColumnName("ID")
       .IsRequired();
      
        builder.Property(p => p.Description)
            .HasColumnName("description")
        .HasMaxLength(500);
        
        builder.Property(p => p.Amount)
        .HasColumnName("amount")
          .HasPrecision(18, 2)
        .IsRequired();
        
        builder.Property(p => p.Category)
          .HasColumnName("category")
            .HasMaxLength(100)
    .IsRequired();
        
 builder.Property(p => p.Date)
  .HasColumnName("date")
            .IsRequired();
        
 builder.Property(p => p.CreatedAt)
     .HasColumnName("created_at")
            .IsRequired();
        
   builder.Property(p => p.UpdatedAt)
    .HasColumnName("updated_at")
            .IsRequired();
    }
}