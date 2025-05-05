using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace LetsCook.Data
{
    public class LetsCookContextFactory : IDesignTimeDbContextFactory<LetsCookContext>
    {
        public LetsCookContext CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<LetsCookContext>();
            optionsBuilder.UseSqlite(config.GetConnectionString("LetsCookContext"));

            return new LetsCookContext(optionsBuilder.Options);
        }
    }
}