using Domain.Entities;

public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options)
        : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ClientApiKey> ClientApiKeys => Set<ClientApiKey>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.ApplyConfigurationsFromAssembly(typeof(AppDb).Assembly);

        base.OnModelCreating(mb);
    }
}
