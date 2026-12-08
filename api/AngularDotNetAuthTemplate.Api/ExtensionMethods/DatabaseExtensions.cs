using AngularDotNetAuthTemplate.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace AngularDotNetAuthTemplate.Api.ExtensionMethods
{
    /// <summary>Database registration for the app.</summary>
    public static class DatabaseExtensions
    {
        /// <summary>Registers <see cref="ApplicationDbContext"/> using the <c>DefaultConnection</c> connection string.</summary>
        public static IServiceCollection AddAppDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            return services.AddDbContext<ApplicationDbContext>(options => options.UseAppDatabase(connectionString));
        }

        /// <summary>Selects the EF Core database provider.</summary>
        // TODO(template): change the provider here, then regenerate the migrations.
        public static DbContextOptionsBuilder UseAppDatabase(this DbContextOptionsBuilder options, string connectionString)
        {
            return options.UseNpgsql(connectionString);
        }
    }
}
