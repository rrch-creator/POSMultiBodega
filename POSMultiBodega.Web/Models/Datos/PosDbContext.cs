using System.Data.Entity;
using POSMultiBodega.Entidades;

namespace POSMultiBodega.DAL
{
    // Contexto EF6 demostrativo para consultas de catálogo; operaciones críticas usan ADO.NET transaccional.
    public class PosDbContext : DbContext
    {
        public PosDbContext() : base("name=POSDB")
        {
            Database.SetInitializer<PosDbContext>(null);
        }

        public DbSet<Bodega> Bodegas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(DbModelBuilder m)
        {
            m.Entity<Bodega>().ToTable("Bodegas").HasKey(x => x.BodegaId);
            m.Entity<Categoria>().ToTable("Categorias").HasKey(x => x.CategoriaId);
            m.Entity<Producto>().ToTable("Productos").HasKey(x => x.ProductoId);
            base.OnModelCreating(m);
        }
    }
}
