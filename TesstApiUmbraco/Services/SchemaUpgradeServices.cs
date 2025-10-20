//using Data.Dapper;
//using Data.Data;
//using System.Reflection;
//namespace TesstApiUmbraco.Services
//{
//    public class SchemaUpgradeServices
//    {
//        public void ConfigureServices()
//        {
//            var builder = WebApplication.CreateBuilder(args);
//            var app = builder.Build();
//            app.UseCors("AllowWeb");
//            var asm = typeof(Data.Data.SchemaUpgrade).Assembly;
//            Data.Data.SchemaUpgrade.Run(app.Configuration, app.Environment, asm, "Data.Migrations.DbUp.");
//        }
//    }
//}
