using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Context.Mappings
{
    public class ClientConfig : IEntityTypeConfiguration<Domain.Entities.Client>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Client> builder)
        {
            builder
                .ToTable("Clients");

            builder
                .HasKey(c => c.Id);

            builder
                .Property(c => c.Id)
                .HasComment("Chave primária");

            builder
                .Property(c => c.ClientName)
                .HasColumnType("varchar(200)")
                .HasComment("Nome do cliente");
            
            builder
                .HasMany(a => a.ApiKeys)
                .WithOne(u => u.Client)
                .HasForeignKey(u => u.ClientId);
        }
    }
}
