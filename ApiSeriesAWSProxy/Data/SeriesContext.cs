using ApiSeriesAWSProxy.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiSeriesAWSProxy.Data
{
    public class SeriesContext : DbContext
    {
        public SeriesContext(DbContextOptions<SeriesContext> options) : base(options)
        {
        }
        public DbSet<Serie> Series { get; set; }
    }
}
