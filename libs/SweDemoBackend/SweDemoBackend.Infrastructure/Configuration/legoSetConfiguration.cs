using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SweDemoBackend.Domain.entities;
public class LegoSetConfiguration : IEntityTypeConfiguration<LegoSet>
{
  public void Configure(EntityTypeBuilder<LegoSet> b)
  {
    b.ToTable("LegoSet");
  }
}
