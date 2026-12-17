using F1Dashboard.Models;

namespace F1Dashboard.Services
{
    public interface IDataService
    {
        RaceModel GetNextRace();

        Task<DriverModel> GetDriversLeaderAsync();

        Task<ConstructorModel> GetConstructorsLeaderAsync();

        Task<int> GetNumberOfRaces();

        Task<TopDriverLast5Races> GetMostPointsInLastFiveRaces();

        Task<double> GetLastRaceFastestPitStop();

        Task<List<PodiumDriver>> GetLastRacePodiumAsync();

        Task<FastestLapModel> GetLastRaceFastestLapAsync();
    }
}