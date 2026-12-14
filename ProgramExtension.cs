using GymProject.Context;
using GymProject.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymProject
{
    public static class ProgramExtension
    {

        public static async Task<WebApplication> MigrateAndSeed(this WebApplication app)
        {
            // after build Container Already Created
            // call DataSeeding

            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            // this if condition checks if there is any pending migrations if there is he confirm it first and then after the if check seeds the tables
            if((await dbContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync(); // equlas to Update-Database
            }

            await GymDataSeeding.SeedAsync(dbContext, folderPath);
            //SeedAsync Needs Two Things 1- DbContext  2-SeedPath

            return app;
        }

    }
}
