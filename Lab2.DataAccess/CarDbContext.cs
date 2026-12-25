using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace Lab2.DataAccess
{
    public class CarDbContext : DbContext
    {
        public DbSet<Car> Cars { get; set; }
        public DbSet<Owner> Owners { get; set; }

        public CarDbContext()
        {
        }

        public CarDbContext(DbContextOptions<CarDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured)
            {
                return;
            }

            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__CarDb");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = new SqlConnectionStringBuilder
                {
                    DataSource = @"(LocalDB)\MSSQLLocalDB",
                    AttachDBFilename = GetDatabasePath(),
                    IntegratedSecurity = true
                }.ConnectionString;
            }

            optionsBuilder.UseSqlServer(connectionString);
        }

        private static string GetDatabasePath()
        {
            for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            {
                var projectDirectory = Path.Combine(directory.FullName, "Lab2.DataAccess");
                if (File.Exists(Path.Combine(projectDirectory, "Lab2.DataAccess.csproj")))
                {
                    return PrepareDatabase(projectDirectory);
                }
            }

            return PrepareDatabase(AppContext.BaseDirectory);
        }

        private static string PrepareDatabase(string directory)
        {
            var databasePath = Path.Combine(directory, "CarDb.mdf");
            if (File.Exists(databasePath))
            {
                return databasePath;
            }

            var samplePath = Path.Combine(AppContext.BaseDirectory, "SampleData", "CarDb.mdf");
            var temporaryPath = Path.Combine(directory, $"CarDb.{Guid.NewGuid():N}.mdf");
            try
            {
                File.Copy(samplePath, temporaryPath);
                File.Move(temporaryPath, databasePath);
            }
            catch (IOException) when (File.Exists(databasePath))
            {
                
            }
            finally
            {
                File.Delete(temporaryPath);
            }

            return databasePath;
        }
    }
}
