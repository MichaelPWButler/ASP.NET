using System.Text.Json;

namespace F1TicTacToe.Game.Driver
{
    public class DriverService
    {
        public List<Driver> GetDrivers(IWebHostEnvironment WebHostEnvironment)
        {
            var path = Path.Combine(WebHostEnvironment.ContentRootPath, "Data", "Drivers.json");
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Driver>>(json, JsonSerializerOptions.Web) ?? [];
        }
    }
}