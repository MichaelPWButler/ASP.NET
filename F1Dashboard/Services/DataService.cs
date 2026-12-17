using F1Dashboard.Models;
using System.Buffers.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;
using File = System.IO.File;

namespace F1Dashboard.Services
{
    public class DataService : IDataService
    {
        private readonly HttpClient _Client;
        private IEnumerable<RaceModel>? _Races;
        private IWebHostEnvironment WebHostEnvironment { get; }

        private int? _LastRound;

        public DataService(HttpClient client, IWebHostEnvironment webHostEnvironment) 
        { 
            _Client = client;
            WebHostEnvironment = webHostEnvironment;
        }

        private string JsonFileName
        {
            get { return Path.Combine(WebHostEnvironment.ContentRootPath, "Data", "Races.json"); }
        }

        public RaceModel GetNextRace()
        {
            RaceModel _NextRace;

            StreamReader _Reader = File.OpenText(JsonFileName);
            
            _Races = JsonSerializer.Deserialize<RaceModel[]>(_Reader.ReadToEnd(),
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                });

            _NextRace = _Races?.Where(race => race.Date > DateTime.Now)
                .OrderBy(race => race.Date).FirstOrDefault() ?? new RaceModel();

            return _NextRace;
        }

        public async Task<DriverModel> GetDriversLeaderAsync()
        {
            var json = await _Client.GetStringAsync("https://api.jolpi.ca/ergast/f1/2026/driverstandings/");

            using var doc = JsonDocument.Parse(json);

            var root = doc.RootElement;

            var standings = root
                .GetProperty("MRData")
                .GetProperty("StandingsTable")
                .GetProperty("StandingsLists")[0]
                .GetProperty("DriverStandings")
                .EnumerateArray()
                .FirstOrDefault();

            DriverModel Driver = new DriverModel()
            {
                FamilyName = standings.GetProperty("Driver").GetProperty("familyName").GetString()?.ToLower() ?? "",
                GivenName = standings.GetProperty("Driver").GetProperty("givenName").GetString()?.ToLower() ?? ""
            };

            return Driver;
        }

        public async Task<ConstructorModel> GetConstructorsLeaderAsync()
        {
            var json = await _Client.GetStringAsync("https://api.jolpi.ca/ergast/f1/2026/constructorstandings/");

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var standings = root
                .GetProperty("MRData")
                .GetProperty("StandingsTable")
                .GetProperty("StandingsLists")[0]
                .GetProperty("ConstructorStandings")
                .EnumerateArray()
                .FirstOrDefault();
            ConstructorModel Constructor = new ConstructorModel()
            {
                Name = standings.GetProperty("Constructor").GetProperty("name").GetString()?.ToLower() ?? ""
            };
            return Constructor;
        }

        public async Task<int> GetNumberOfRaces()
        {
            return _Races?.Where(race => race.Date > DateTime.Now).Count() ?? 0;
        }

        public async Task<TopDriverLast5Races> GetMostPointsInLastFiveRaces()
        {

            var races = await GetLastFiveRaceResultsAsync();

            var driverPoints = CalculateDriverPoints(races);

            var topDriver = driverPoints
                .OrderByDescending(d => d.Value.Points)
                .FirstOrDefault();


            return new TopDriverLast5Races
            {
                GivenName = topDriver.Value.GivenName,
                FamilyName = topDriver.Value.FamilyName,
                Points = topDriver.Value.Points
            };
        }

        private async Task<int> GetLastRoundAsync()
        {
            if (_LastRound is not null)
                return _LastRound.Value;

            var json = await _Client.GetStringAsync($"https://api.jolpi.ca/ergast/f1/2026/last/results/");
            using var doc = JsonDocument.Parse(json);

            _LastRound = int.Parse(doc.RootElement
                .GetProperty("MRData").GetProperty("RaceTable")
                .GetProperty("Races")[0].GetProperty("round").GetString()!);

            return _LastRound.Value;
        }

        private async Task<List<JsonDocument>> GetLastFiveRaceResultsAsync()
        {
            var races = new List<JsonDocument>();

            int currentRound = await GetLastRoundAsync() - 1;

            for (int i = 0; i < 5; i++)
            {
                int round = currentRound - i;

                if (round < 1)
                    break;

                var url = $"https://api.jolpi.ca/ergast/f1/2026/{round}/results/";

                var json = await _Client.GetStringAsync(url);

                races.Add(JsonDocument.Parse(json));
            }

            return races;
        }

        private Dictionary<string, (string GivenName, string FamilyName, int Points)> CalculateDriverPoints(List<JsonDocument> races)
        {
            var driverPoints = new Dictionary<string, (string GivenName, string FamilyName, int Points)>();

            foreach (var raceDoc in races)
            {
                var racesArray = raceDoc.RootElement
                    .GetProperty("MRData")
                    .GetProperty("RaceTable")
                    .GetProperty("Races");

                var results = racesArray[0].GetProperty("Results");

                foreach (var result in results.EnumerateArray())
                {
                    var driver = result.GetProperty("Driver");

                    string id = driver.GetProperty("driverId").GetString()!;
                    string GivenName = driver.GetProperty("givenName").GetString();
                    string FamilyName = driver.GetProperty("familyName").GetString();

                    int points = int.Parse(result.GetProperty("points").GetString()!);

                    if (driverPoints.TryGetValue(id, out var current))
                    {
                        driverPoints[id] =
                            (GivenName, FamilyName, current.Points + points);
                    }
                    else
                    {
                        driverPoints[id] = (GivenName, FamilyName, points);
                    }
                }
            }

            return driverPoints;
        }

        public async Task<double> GetLastRaceFastestPitStop()
        {
            var url = $"https://api.openf1.org/v1/pit?session_key=latest";

            var response = await _Client.GetStringAsync(url);

            using var document = JsonDocument.Parse(response);

            double fastestPitStop = document.RootElement
                .EnumerateArray()
                .Where(p => p.GetProperty("stop_duration").ValueKind != JsonValueKind.Null)
                .OrderBy(p => p.GetProperty("stop_duration").GetDouble())
                .FirstOrDefault()
                .GetProperty("stop_duration")
                .GetDouble();

            return fastestPitStop;
        }

        public async Task<List<PodiumDriver>> GetLastRacePodiumAsync()
        {
            var json = await _Client.GetStringAsync($"https://api.jolpi.ca/ergast/f1/2026/last/results/");
            using var doc = JsonDocument.Parse(json);

            var results = doc.RootElement
                .GetProperty("MRData").GetProperty("RaceTable")
                .GetProperty("Races")[0].GetProperty("Results");

            var podium = new List<PodiumDriver>();

            foreach (var result in results.EnumerateArray())
            {
                var driver = result.GetProperty("Driver");

                podium.Add(new PodiumDriver
                {
                    Position = int.Parse(result.GetProperty("position").GetString()!),
                    GivenName = driver.GetProperty("givenName").GetString() ?? "",
                    FamilyName = driver.GetProperty("familyName").GetString() ?? ""
                });
            }

            return podium;
        }

        public async Task<FastestLapModel> GetLastRaceFastestLapAsync()
        {
            var json = await _Client.GetStringAsync($"https://api.jolpi.ca/ergast/f1/2026/last/results/");
            using var doc = JsonDocument.Parse(json);

            var results = doc.RootElement
                .GetProperty("MRData").GetProperty("RaceTable")
                .GetProperty("Races")[0].GetProperty("Results");

            var fastest = results.EnumerateArray()
                .First(result => result.TryGetProperty("FastestLap", out var fastestLap)
                         && fastestLap.GetProperty("rank").GetString() == "1");

            var driver = fastest.GetProperty("Driver");

            return new FastestLapModel
            {
                GivenName = driver.GetProperty("givenName").GetString()?.ToLower() ?? "",
                FamilyName = driver.GetProperty("familyName").GetString()?.ToLower() ?? "",
                LapTime = fastest.GetProperty("FastestLap").GetProperty("Time").GetProperty("time").GetString() ?? ""
            };
        }
    }
}
