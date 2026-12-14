using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;

namespace RailwayReservation.Pages
{
    public class CheckSeatsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CheckSeatsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string TrainNumber { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string TrainName { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string FromStation { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string ToStation { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string DepartureTime { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string ArrivalTime { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public DateTime JourneyDate { get; set; }

        public List<SeatInventory> Seats { get; set; } = new();

        public int Distance { get; set; }

        public string Message { get; set; } = "";

        public async Task<IActionResult> OnGetAsync()
        {
            TrainNumber = TrainNumber
                .Trim()
                .Trim('\'');

            FromStation = FromStation.Trim();
            ToStation = ToStation.Trim();

            // =========================================
            // FIND SOURCE STATION
            // =========================================

            var source = await _context.TrainDataImport
                .AsNoTracking()
                .Where(x =>
                    x.Train_No != null &&
                    x.Train_No
                        .Replace("'", "")
                        .Trim() == TrainNumber &&
                    x.Station_Name != null &&
                    x.Station_Name
                        .Trim()
                        .ToUpper() ==
                    FromStation
                        .ToUpper())
                .OrderBy(x => x.islno)
                .FirstOrDefaultAsync();

            // =========================================
            // FIND DESTINATION STATION
            // =========================================

            var destination = await _context.TrainDataImport
                .AsNoTracking()
                .Where(x =>
                    x.Train_No != null &&
                    x.Train_No
                        .Replace("'", "")
                        .Trim() == TrainNumber &&
                    x.Station_Name != null &&
                    x.Station_Name
                        .Trim()
                        .ToUpper() ==
                    ToStation
                        .ToUpper())
                .OrderBy(x => x.islno)
                .FirstOrDefaultAsync();

            // =========================================
            // CHECK STATIONS
            // =========================================

            if (source == null)
            {
                Message =
                    $"Source station '{FromStation}' was not found for this train.";

                return Page();
            }

            if (destination == null)
            {
                Message =
                    $"Destination station '{ToStation}' was not found for this train.";

                return Page();
            }

            // =========================================
            // CHECK STATION ORDER
            // =========================================

            if (source.islno >= destination.islno)
            {
                Message =
                    "Destination station must come after source station.";

                return Page();
            }

            // =========================================
            // CALCULATE DISTANCE
            // =========================================

            Distance =
                destination.Distance -
                source.Distance;

            if (Distance <= 0)
            {
                Message =
                    "Invalid journey distance found in database.";

                return Page();
            }

            // =========================================
            // CHECK INVENTORY
            // =========================================

            bool inventoryExists =
                await _context.SeatInventories
                    .AnyAsync(s =>
                        s.TrainNumber == TrainNumber);

            if (!inventoryExists)
            {
                var newInventory =
                    new List<SeatInventory>
                    {
                        new SeatInventory
                        {
                            TrainNumber = TrainNumber,
                            TravelClass = "Sleeper",
                            TotalSeats = 72,
                            BookedSeats = 0,
                            Fare = 0
                        },

                        new SeatInventory
                        {
                            TrainNumber = TrainNumber,
                            TravelClass = "3AC",
                            TotalSeats = 64,
                            BookedSeats = 0,
                            Fare = 0
                        },

                        new SeatInventory
                        {
                            TrainNumber = TrainNumber,
                            TravelClass = "2AC",
                            TotalSeats = 48,
                            BookedSeats = 0,
                            Fare = 0
                        }
                    };

                _context.SeatInventories
                    .AddRange(newInventory);

                await _context.SaveChangesAsync();
            }

            // =========================================
            // GET INVENTORY
            // =========================================

            Seats = await _context.SeatInventories
                .AsNoTracking()
                .Where(s =>
                    s.TrainNumber == TrainNumber)
                .OrderBy(s => s.Id)
                .ToListAsync();

            // =========================================
            // CALCULATE FARE FROM DISTANCE
            // =========================================

            foreach (var seat in Seats)
            {
                decimal ratePerKm;

                if (seat.TravelClass.Equals(
                    "Sleeper",
                    StringComparison.OrdinalIgnoreCase))
                {
                    ratePerKm = 1.00m;
                }
                else if (seat.TravelClass.Equals(
                    "3AC",
                    StringComparison.OrdinalIgnoreCase))
                {
                    ratePerKm = 2.00m;
                }
                else if (seat.TravelClass.Equals(
                    "2AC",
                    StringComparison.OrdinalIgnoreCase))
                {
                    ratePerKm = 2.50m;
                }
                else
                {
                    ratePerKm = 0;
                }

                seat.Fare =
                    Distance * ratePerKm;
            }

            return Page();
        }
    }
}