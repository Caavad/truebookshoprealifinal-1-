using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using backend.Data;

namespace backend.Tests
{
    public class DatabaseConnectionTester
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<DatabaseConnectionTester> _logger;

        public DatabaseConnectionTester(IConfiguration configuration, ILogger<DatabaseConnectionTester> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                _logger.LogInformation("Testing connection to: {ConnectionString}", 
                    connectionString?.Replace("Password=YourPassword", "Password=***"));

                var optionsBuilder = new DbContextOptionsBuilder<BookShopDbContext>();
                optionsBuilder.UseSqlServer(connectionString);

                using var context = new BookShopDbContext(optionsBuilder.Options);
                
                // Пробуем подключиться к базе данных
                var canConnect = await context.Database.CanConnectAsync();
                
                if (canConnect)
                {
                    _logger.LogInformation("✅ Successfully connected to database!");
                    
                    // Проверяем, существует ли база данных
                    var databaseExists = await context.Database.EnsureCreatedAsync();
                    if (databaseExists)
                    {
                        _logger.LogInformation("✅ Database created/verified successfully!");
                    }
                    
                    return true;
                }
                else
                {
                    _logger.LogError("❌ Cannot connect to database");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error testing database connection");
                return false;
            }
        }

        public void LogConnectionInfo()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            _logger.LogInformation("Current connection string: {ConnectionString}", 
                connectionString?.Replace("Password=YourPassword", "Password=***"));
            
            _logger.LogInformation("Environment: {Environment}", 
                Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production");
        }
    }
}
