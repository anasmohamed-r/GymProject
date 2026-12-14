using GymProject.Context;
using GymProject.Entites;
using System.Text.Json;

namespace GymProject.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext , string seedPath , CancellationToken ct = default)
        {
            // only execute when Plan Table is Emptyyyy
            if (!dbContext.Plans.Any())
            {
                try
                {
                    // load data from json file to the database
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);

                    dbContext.AddRange(plans);

                    await dbContext.SaveChangesAsync(ct);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);

                }
            }

            
           

        }

        // Load Data from Json File
        public static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        {
            // C:\Users\Ali\source\repos\anasmohamed-r\GymProject\wwwroot\Files\plans.json // Folder Path

            var filePath = Path.Combine(folderPath, fileName);

            if (!Path.Exists(filePath))
            {
                throw new FileNotFoundException("Seeding Failed");
            }

            // Read FIle
            var jsonData = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            // Need To Convert From Json -> Collection (IEnumerable)
           return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];


        }
    }
}
