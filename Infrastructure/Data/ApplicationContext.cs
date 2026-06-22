using Domain;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Data;

    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) 
            : base(options)
        {}
        public DbSet<Departamento> Departamentos { get; set; }
    }
