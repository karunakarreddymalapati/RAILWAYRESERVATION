using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;

namespace RailwayReservation.Pages
{
    public class SearchModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public SearchModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================================================
        // SEARCH INPUTS
        // =========================================================

        [BindProperty(SupportsGet = true)]
        public string FromStation { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string ToStation { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public DateTime JourneyDate { get; set; } = DateTime.Today;

        // =========================================================
        // RESULTS
        // =========================================================

        public List<TrainSearchResult> Trains { get; set; } = new();

        public string Message { get; set; } = "";

        public decimal AdminBalance { get; set; }

        // =========================================================
        // GET
        // =========================================================

        public async Task<IActionResult> OnGetAsync()
        {
            // -----------------------------------------------------
            // CHECK ADMIN LOGIN
            // -----------------------------------------------------

            int? adminId =
                HttpContext.Session.GetInt32("AdminId");

            if (adminId == null)
            {
                return RedirectToPage("/Admin/Login");
            }

            var admin =
                await _context.AdminUsers
                    .FirstOrDefaultAsync(
                        a => a.AdminUserId == adminId.Value);

            if (admin == null)
            {
                HttpContext.Session.Clear();

                return RedirectToPage("/Admin/Login");
            }

            AdminBalance = admin.Balance;

            // -----------------------------------------------------
            // CHECK JOURNEY DATE
            // -----------------------------------------------------

            if (JourneyDate.Date < DateTime.Today ||
                JourneyDate.Date > DateTime.Today.AddDays(45))
            {
                Message =
                    "Select a journey date between today and the next 45 days.";

                return Page();
            }

            // -----------------------------------------------------
            // EMPTY SEARCH
            // -----------------------------------------------------

            if (string.IsNullOrWhiteSpace(FromStation) ||
                string.IsNullOrWhiteSpace(ToStation))
            {
                return Page();
            }

            string fromSearch =
                Normalize(FromStation);

            string toSearch =
                Normalize(ToStation);

            // -----------------------------------------------------
            // SAME LOCATION
            // -----------------------------------------------------

            if (fromSearch == toSearch)
            {
                Message =
                    "From and To locations must be different.";

                return Page();
            }

            // =====================================================
            // LOAD SEARCH LOCATIONS
            // =====================================================

            var searchLocations =
                await _context.SearchLocations
                    .AsNoTracking()
                    .ToListAsync();

            if (searchLocations.Count == 0)
            {
                Message =
                    "Search location data is not available.";

                return Page();
            }

            // =====================================================
            // FIND USER'S FROM LOCATION
            // =====================================================

            var fromLocation =
                FindSearchLocation(
                    fromSearch,
                    searchLocations);

            if (fromLocation == null)
            {
                Message =
                    $"Location '{FromStation}' was not found.";

                return Page();
            }

            // =====================================================
            // FIND USER'S TO LOCATION
            // =====================================================

            var toLocation =
                FindSearchLocation(
                    toSearch,
                    searchLocations);

            if (toLocation == null)
            {
                Message =
                    $"Location '{ToStation}' was not found.";

                return Page();
            }

            // =====================================================
            // LOAD STATION LOCATIONS
            // =====================================================

            var stationLocations =
                await _context.StationLocations
                    .AsNoTracking()
                    .ToListAsync();

            if (stationLocations.Count == 0)
            {
                Message =
                    "Station location data is not available.";

                return Page();
            }

            // =====================================================
            // FIND STATIONS WITHIN 30 KM OF FROM LOCATION
            // =====================================================

            var fromStations =
                stationLocations
                    .Select(station => new StationCandidate
                    {
                        Station = station,

                        DistanceFromSearch =
                            CalculateDistance(
                                fromLocation.Latitude,
                                fromLocation.Longitude,
                                station.Latitude,
                                station.Longitude)
                    })
                    .Where(x =>
                        x.DistanceFromSearch <= 30.0)
                    .OrderBy(x => x.DistanceFromSearch)
                    .ToList();

            // =====================================================
            // FIND STATIONS WITHIN 30 KM OF TO LOCATION
            // =====================================================

            var toStations =
                stationLocations
                    .Select(station => new StationCandidate
                    {
                        Station = station,

                        DistanceFromSearch =
                            CalculateDistance(
                                toLocation.Latitude,
                                toLocation.Longitude,
                                station.Latitude,
                                station.Longitude)
                    })
                    .Where(x =>
                        x.DistanceFromSearch <= 30.0)
                    .OrderBy(x => x.DistanceFromSearch)
                    .ToList();

            if (fromStations.Count == 0)
            {
                Message =
                    $"No station was found within 30 km of {FromStation}.";

                return Page();
            }

            if (toStations.Count == 0)
            {
                Message =
                    $"No station was found within 30 km of {ToStation}.";

                return Page();
            }

            // =====================================================
            // LOAD TRAIN ROUTE DATA
            // =====================================================

            var allRows =
                await _context.TrainDataImport
                    .AsNoTracking()
                    .ToListAsync();

            if (allRows.Count == 0)
            {
                Message =
                    "No train data was found.";

                return Page();
            }

            // =====================================================
            // CREATE CODE LOOKUP
            // =====================================================

            var fromCodes =
                new HashSet<string>(
                    fromStations
                        .Select(x =>
                            Normalize(x.Station.StationCode)));

            var toCodes =
                new HashSet<string>(
                    toStations
                        .Select(x =>
                            Normalize(x.Station.StationCode)));

            // =====================================================
            // GROUP TRAIN ROUTES
            // =====================================================

            var trainGroups =
                allRows
                    .Where(x =>
                        !string.IsNullOrWhiteSpace(x.Train_No))
                    .GroupBy(x => x.Train_No);

            var results =
                new List<BestTrainMatch>();

            // =====================================================
            // CHECK EVERY TRAIN
            // =====================================================

            foreach (var trainGroup in trainGroups)
            {
                var route =
                    trainGroup
                        .OrderBy(x => x.islno)
                        .ToList();

                // -------------------------------------------------
                // SOURCE STATIONS ON THIS TRAIN
                // -------------------------------------------------

                var sourceRows =
                    route
                        .Where(row =>
                            !string.IsNullOrWhiteSpace(
                                row.station_Code) &&
                            fromCodes.Contains(
                                Normalize(row.station_Code)))
                        .ToList();

                if (sourceRows.Count == 0)
                {
                    continue;
                }

                // -------------------------------------------------
                // DESTINATION STATIONS ON THIS TRAIN
                // -------------------------------------------------

                var destinationRows =
                    route
                        .Where(row =>
                            !string.IsNullOrWhiteSpace(
                                row.station_Code) &&
                            toCodes.Contains(
                                Normalize(row.station_Code)))
                        .ToList();

                if (destinationRows.Count == 0)
                {
                    continue;
                }

                BestTrainMatch? bestMatch = null;

                // =================================================
                // FIND CORRECT SOURCE → DESTINATION ORDER
                // =================================================

                foreach (var source in sourceRows)
                {
                    foreach (var destination in destinationRows)
                    {
                        // Destination must come AFTER source
                        if (destination.islno <= source.islno)
                        {
                            continue;
                        }

                        // -----------------------------------------
                        // ROUTE DISTANCE
                        // -----------------------------------------

                        double journeyDistance =
                            destination.Distance -
                            source.Distance;

                        if (journeyDistance <= 0)
                        {
                            continue;
                        }

                        // -----------------------------------------
                        // FIND DISTANCE OF SOURCE STATION
                        // -----------------------------------------

                        var sourceStation =
                            fromStations.FirstOrDefault(
                                x =>
                                    Normalize(
                                        x.Station.StationCode)
                                    ==
                                    Normalize(
                                        source.station_Code));

                        if (sourceStation == null)
                        {
                            continue;
                        }

                        // -----------------------------------------
                        // FIND DISTANCE OF DESTINATION STATION
                        // -----------------------------------------

                        var destinationStation =
                            toStations.FirstOrDefault(
                                x =>
                                    Normalize(
                                        x.Station.StationCode)
                                    ==
                                    Normalize(
                                        destination.station_Code));

                        if (destinationStation == null)
                        {
                            continue;
                        }

                        // -----------------------------------------
                        // EXACT MATCH CHECK
                        // -----------------------------------------

                        bool exactSource =
                            IsExactStationMatch(
                                fromSearch,
                                source);

                        bool exactDestination =
                            IsExactStationMatch(
                                toSearch,
                                destination);

                        // -----------------------------------------
                        // SCORE
                        // -----------------------------------------

                        double score =
                            sourceStation.DistanceFromSearch +
                            destinationStation.DistanceFromSearch;

                        // Exact station gets strong priority
                        if (exactSource)
                        {
                            score -= 10000;
                        }

                        if (exactDestination)
                        {
                            score -= 10000;
                        }

                        var match =
                            new BestTrainMatch
                            {
                                TrainNumber =
                                    source.Train_No ?? "",

                                TrainName =
                                    source.train_Name ?? "",

                                FromStation =
                                    source.Station_Name ?? "",

                                ToStation =
                                    destination.Station_Name ?? "",

                                DepartureTime =
                                    source.Departure_time,

                                ArrivalTime =
                                    destination.Arrival_time,

                                Distance =
                                    journeyDistance,

                                Score =
                                    score
                            };

                        if (bestMatch == null ||
                            match.Score < bestMatch.Score)
                        {
                            bestMatch = match;
                        }
                    }
                }

                if (bestMatch != null)
                {
                    results.Add(bestMatch);
                }
            }

            // =====================================================
            // REMOVE DUPLICATE TRAIN NUMBERS
            // =====================================================

            Trains =
                results
                    .GroupBy(x => x.TrainNumber)
                    .Select(group =>
                        group
                            .OrderBy(x => x.Score)
                            .First())
                    .OrderBy(x => x.DepartureTime)
                    .Select(x =>
                        new TrainSearchResult
                        {
                            TrainNumber =
                                x.TrainNumber,

                            TrainName =
                                x.TrainName,

                            FromStation =
                                x.FromStation,

                            ToStation =
                                x.ToStation,

                            DepartureTime =
                                x.DepartureTime.HasValue
                                    ? x.DepartureTime.Value
                                        .ToString(@"hh\:mm")
                                    : "",

                            ArrivalTime =
                                x.ArrivalTime.HasValue
                                    ? x.ArrivalTime.Value
                                        .ToString(@"hh\:mm")
                                    : "",

                            Distance =
                                x.Distance
                        })
                    .ToList();

            // =====================================================
            // NO RESULTS
            // =====================================================

            if (Trains.Count == 0)
            {
                Message =
                    $"No trains found from {FromStation} to {ToStation} within 30 km.";
            }

            return Page();
        }

        // =========================================================
        // FIND SEARCH LOCATION
        // =========================================================

        private static SearchLocation? FindSearchLocation(
            string search,
            List<SearchLocation> locations)
        {
            // Exact match first
            var exact =
                locations.FirstOrDefault(
                    x =>
                        Normalize(x.LocationName)
                        == search);

            if (exact != null)
            {
                return exact;
            }

            // Partial match second
            return locations.FirstOrDefault(
                x =>
                    Normalize(x.LocationName)
                        .Contains(search));
        }

        // =========================================================
        // EXACT STATION MATCH
        // =========================================================

        private static bool IsExactStationMatch(
            string search,
            TrainDataImport station)
        {
            string stationName =
                Normalize(station.Station_Name);

            string stationCode =
                Normalize(station.station_Code);

            return
                stationName == search ||
                stationName.Contains(search) ||
                stationCode == search;
        }

        // =========================================================
        // NORMALIZE
        // =========================================================

        private static string Normalize(
            string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "";
            }

            return new string(
                value
                    .Trim()
                    .ToLowerInvariant()
                    .Where(char.IsLetterOrDigit)
                    .ToArray());
        }

        // =========================================================
        // HAVERSINE DISTANCE
        // =========================================================

        private static double CalculateDistance(
            decimal latitude1,
            decimal longitude1,
            decimal latitude2,
            decimal longitude2)
        {
            const double earthRadiusKm = 6371.0;

            double lat1 =
                (double)latitude1 *
                Math.PI / 180.0;

            double lat2 =
                (double)latitude2 *
                Math.PI / 180.0;

            double deltaLat =
                ((double)latitude2 -
                 (double)latitude1) *
                Math.PI / 180.0;

            double deltaLon =
                ((double)longitude2 -
                 (double)longitude1) *
                Math.PI / 180.0;

            double a =
                Math.Sin(deltaLat / 2) *
                Math.Sin(deltaLat / 2)
                +
                Math.Cos(lat1) *
                Math.Cos(lat2) *
                Math.Sin(deltaLon / 2) *
                Math.Sin(deltaLon / 2);

            double c =
                2 *
                Math.Atan2(
                    Math.Sqrt(a),
                    Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }
    }

    // =============================================================
    // INTERNAL TRAIN MATCH
    // =============================================================

    public class BestTrainMatch
    {
        public string TrainNumber { get; set; } = "";

        public string TrainName { get; set; } = "";

        public string FromStation { get; set; } = "";

        public string ToStation { get; set; } = "";

        public TimeSpan? DepartureTime { get; set; }

        public TimeSpan? ArrivalTime { get; set; }

        public double Distance { get; set; }

        public double Score { get; set; }
    }

    // =============================================================
    // SEARCH RESULT
    // =============================================================

    public class TrainSearchResult
    {
        public string TrainNumber { get; set; } = "";

        public string TrainName { get; set; } = "";

        public string FromStation { get; set; } = "";

        public string ToStation { get; set; } = "";

        public string DepartureTime { get; set; } = "";

        public string ArrivalTime { get; set; } = "";

        public double Distance { get; set; }
    }

    // =============================================================
    // STATION CANDIDATE
    // =============================================================

    public class StationCandidate
    {
        public StationLocation Station { get; set; } = null!;

        public double DistanceFromSearch { get; set; }
    }
}