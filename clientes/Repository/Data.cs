using clientes.Models;
using Microsoft.EntityFrameworkCore;

namespace clientes.Repository
{
    public class Data : DbContext
    {
        public Data(DbContextOptions<Data> data) : base(data)
        { 
        }

        public DbSet<User> Users { get; set; }


    }
}
