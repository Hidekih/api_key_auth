using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Context.Mappings
{
    public class ClientApiKeyConfig : IEntityTypeConfiguration<Domain.Entities.ClientApiKey>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.ClientApiKey> builder)
        {
            builder
                .ToTable("ApiKeys");
                
            builder
                .HasKey(c => c.Id);

            builder
                .Property(c => c.Id)
                .HasComment("Chave primária");

            builder
                .Property(c => c.KeyPrefix)
                .HasColumnType("char(7)")
                .HasComment("Prefixo da chave API");

            builder
                .HasIndex(c => c.KeyPrefix)
                .IsUnique();
                
            builder
                .Property(c => c.KeyHash)
                .HasColumnType("varchar(64)")
                .HasComment("Hash da chave API");
        }
    }
}
