using Microsoft.EntityFrameworkCore;
using RentACar.API.Models;

namespace RentACar.API.Data
{
    public class KorisnikDbContext(DbContextOptions<KorisnikDbContext> options) : DbContext(options)
    {
        public DbSet<Korisnik> Korisnici{ get; set; }
    }
}
