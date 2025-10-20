using DbUp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Data.Data
{
    public static class SchemaUpgrade
    {
        public static void Run(IConfiguration cfg, IHostEnvironment env, System.Reflection.Assembly asm, string v)
        {
            if (!cfg.GetValue<bool>("DbUp:RunOnStartup")) return;

            var cs = cfg.GetConnectionString("AppDb")
                     ?? throw new InvalidOperationException("Missing ConnectionStrings:AppDb");
            var journalSchema = cfg["DbUp:JournalSchema"] ?? "dbo";
            var journalTable = cfg["DbUp:JournalTable"] ?? "SchemaVersions";

            // Skapa DB om den saknas
            DbUp.EnsureDatabase.For.SqlDatabase(cs);

            // Välj rätt prefix: <DefaultNamespace>.Migrations.DbUp.
            var resourcePrefix = "Data.Migrations.DbUp."; // ändra om ditt namespace skiljer sig

            var upgrader = DeployChanges.To
                .SqlDatabase(cs)
                .WithTransaction()
                .LogToConsole()
                .JournalToSqlTable(journalSchema, journalTable)
                .WithScriptsEmbeddedInAssembly(asm, name => name.StartsWith(resourcePrefix))
                .Build();

            var result = upgrader.PerformUpgrade();
            if (!result.Successful)
            {
                Environment.ExitCode = -1;
                throw new ApplicationException("DbUp failed", result.Error);
            }
        }

    }
}