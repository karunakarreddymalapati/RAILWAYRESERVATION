using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace RailwayReservation.Pages
{
    public class PassengerDetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public PassengerDetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================================
        // JOURNEY INFORMATION
        // =========================================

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
        public string TravelClass { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public DateTime JourneyDate { get; set; }

        // =========================================
        // NUMBER OF PASSENGERS
        // =========================================

        [BindProperty]
        public int PassengerCount { get; set; } = 1;

        // =========================================
        // CONTACT
        // =========================================

        [BindProperty]
        [Required]
        [EmailAddress]
        public string PassengerEmail { get; set; } = "";

        [BindProperty]
        [Required]
        [Phone]
        public string PassengerPhone { get; set; } = "";

        // =========================================
        // PASSENGERS
        // =========================================

        [BindProperty]
        public List<PassengerInput> Passengers { get; set; } = new();

        // =========================================
        // BERTH CONFIRMATION
        // =========================================

        [BindProperty]
        public bool UseAnyAvailable { get; set; }

        public string Message { get; set; } = "";

        public bool ShowAnyAvailableConfirmation { get; set; }

        // =========================================
        // GET
        // =========================================

        public void OnGet()
        {
            TrainNumber = TrainNumber?.Trim() ?? "";
            TrainName = TrainName?.Trim() ?? "";
            FromStation = FromStation?.Trim() ?? "";
            ToStation = ToStation?.Trim() ?? "";
            DepartureTime = DepartureTime?.Trim() ?? "";
            ArrivalTime = ArrivalTime?.Trim() ?? "";
            TravelClass = TravelClass?.Trim() ?? "";

            if (PassengerCount < 1)
            {
                PassengerCount = 1;
            }

            if (PassengerCount > 6)
            {
                PassengerCount = 6;
            }

            LoadPassengers();
        }

        // =========================================
        // LOAD PASSENGERS
        // =========================================

        private void LoadPassengers()
        {
            Passengers = new List<PassengerInput>();

            for (int i = 0; i < PassengerCount; i++)
            {
                Passengers.Add(new PassengerInput());
            }
        }

        // =========================================
        // POST
        // =========================================

        public async Task<IActionResult> OnPostAsync()
        {
            TrainNumber = TrainNumber?.Trim() ?? "";
            TrainName = TrainName?.Trim() ?? "";
            FromStation = FromStation?.Trim() ?? "";
            ToStation = ToStation?.Trim() ?? "";
            DepartureTime = DepartureTime?.Trim() ?? "";
            ArrivalTime = ArrivalTime?.Trim() ?? "";
            TravelClass = TravelClass?.Trim() ?? "";

            PassengerEmail = PassengerEmail?.Trim() ?? "";
            PassengerPhone = PassengerPhone?.Trim() ?? "";

            // =====================================
            // 1. VALIDATE JOURNEY
            // =====================================

            if (string.IsNullOrWhiteSpace(TrainNumber) ||
                string.IsNullOrWhiteSpace(TravelClass) ||
                string.IsNullOrWhiteSpace(FromStation) ||
                string.IsNullOrWhiteSpace(ToStation))
            {
                ModelState.AddModelError(
                    "",
                    "Train journey information is missing.");
            }

            if (JourneyDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "",
                    "Journey date cannot be in the past.");
            }

            if (PassengerCount < 1 || PassengerCount > 6)
            {
                ModelState.AddModelError(
                    "",
                    "You can book maximum 6 passengers.");
            }

            // =====================================
            // 2. VALIDATE PASSENGERS
            // =====================================

            if (Passengers == null ||
                Passengers.Count != PassengerCount)
            {
                ModelState.AddModelError(
                    "",
                    "Passenger information is incomplete.");
            }
            else
            {
                for (int i = 0; i < Passengers.Count; i++)
                {
                    if (string.IsNullOrWhiteSpace(
                        Passengers[i].PassengerName))
                    {
                        ModelState.AddModelError(
                            "",
                            $"Enter passenger {i + 1} name.");
                    }

                    if (Passengers[i].Age < 1 ||
                        Passengers[i].Age > 120)
                    {
                        ModelState.AddModelError(
                            "",
                            $"Enter valid age for passenger {i + 1}.");
                    }

                    if (!new[]
                    {
                        "Male",
                        "Female",
                        "Other"
                    }.Contains(Passengers[i].Gender))
                    {
                        ModelState.AddModelError(
                            "",
                            $"Select gender for passenger {i + 1}.");
                    }

                    if (!new[]
                    {
                        "Lower",
                        "Middle",
                        "Upper",
                        "Side Lower",
                        "Side Upper",
                        "Any"
                    }.Contains(Passengers[i].BerthPreference))
                    {
                        ModelState.AddModelError(
                            "",
                            $"Select berth preference for passenger {i + 1}.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // =====================================
            // 3. FIND TRAIN IN IMPORT DATA
            // =====================================

            string searchTrainNumber =
                TrainNumber.Trim();

            var importedTrain =
                await _context.TrainDataImport
                    .AsNoTracking()
                    .Where(t =>
                        t.Train_No != null &&
                        t.Train_No
                            .Replace("'", "")
                            .Trim() == searchTrainNumber)
                    .OrderBy(t => t.islno)
                    .FirstOrDefaultAsync();

            if (importedTrain == null)
            {
                ModelState.AddModelError(
                    "",
                    $"Train {TrainNumber} was not found.");

                return Page();
            }

            // =====================================
            // 4. FIND SOURCE STATION DISTANCE
            // =====================================

            var sourceData =
                await _context.TrainDataImport
                    .AsNoTracking()
                    .Where(x =>
                        x.Train_No != null &&
                        x.Train_No
                            .Replace("'", "")
                            .Trim() == searchTrainNumber &&
                        x.Station_Name != null &&
                        x.Station_Name.Trim()
                            .ToUpper() ==
                        FromStation.Trim().ToUpper())
                    .FirstOrDefaultAsync();

            if (sourceData == null)
            {
                ModelState.AddModelError(
                    "",
                    $"Source station '{FromStation}' was not found for this train.");

                return Page();
            }

            // =====================================
            // 5. FIND DESTINATION DISTANCE
            // =====================================

            var destinationData =
                await _context.TrainDataImport
                    .AsNoTracking()
                    .Where(x =>
                        x.Train_No != null &&
                        x.Train_No
                            .Replace("'", "")
                            .Trim() == searchTrainNumber &&
                        x.Station_Name != null &&
                        x.Station_Name.Trim()
                            .ToUpper() ==
                        ToStation.Trim().ToUpper())
                    .FirstOrDefaultAsync();

            if (destinationData == null)
            {
                ModelState.AddModelError(
                    "",
                    $"Destination station '{ToStation}' was not found for this train.");

                return Page();
            }

            // =====================================
            // 6. CALCULATE JOURNEY DISTANCE
            // =====================================

            int distance =
                destinationData.Distance -
                sourceData.Distance;

            if (distance <= 0)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid journey distance.");

                return Page();
            }

            // =====================================
            // 7. CHECK STATION ORDER
            // =====================================

            if (sourceData.islno >= destinationData.islno)
            {
                ModelState.AddModelError(
                    "",
                    "Destination station must come after source station.");

                return Page();
            }

            // =====================================
            // 8. GET FARE PER KM
            // =====================================

            decimal farePerKm;

            if (TravelClass.Equals(
                    "Sleeper",
                    StringComparison.OrdinalIgnoreCase))
            {
                farePerKm = 1.00m;
            }
            else if (TravelClass.Equals(
                         "3AC",
                         StringComparison.OrdinalIgnoreCase))
            {
                farePerKm = 2.00m;
            }
            else if (TravelClass.Equals(
                         "2AC",
                         StringComparison.OrdinalIgnoreCase))
            {
                farePerKm = 2.50m;
            }
            else
            {
                ModelState.AddModelError(
                    "",
                    "Invalid travel class.");

                return Page();
            }

            // =====================================
            // 9. CALCULATE FARE
            // =====================================

            decimal farePerPassenger =
                distance * farePerKm;

            decimal totalAmount =
                farePerPassenger * Passengers.Count;

            // =====================================
            // 10. FIND TRAIN MASTER
            // =====================================

            var train =
                await _context.Trains
                    .FirstOrDefaultAsync(t =>
                        t.TrainNumber ==
                        searchTrainNumber);

            // =====================================
            // 11. CREATE TRAIN IF NOT EXISTS
            // =====================================

            if (train == null)
            {
                train = new Train
                {
                    TrainNumber =
                        importedTrain.Train_No!
                            .Replace("'", "")
                            .Trim(),

                    TrainName =
                        importedTrain.train_Name ?? "",

                    FromStation =
                        importedTrain.source_Station_Name ?? "",

                    ToStation =
                        importedTrain.Destination_Station_Name ?? "",

                    DepartureTime =
                        importedTrain.Departure_time?
                            .ToString(@"hh\:mm") ?? "",

                    ArrivalTime =
                        importedTrain.Arrival_time?
                            .ToString(@"hh\:mm") ?? ""
                };

                _context.Trains.Add(train);

                await _context.SaveChangesAsync();
            }

            // =====================================
            // 12. FIND AVAILABLE SEATS
            // =====================================

            var occupiedSeats =
                await _context.BookingPassengers
                    .Where(bp =>
                        bp.Booking.TrainId == train.TrainId &&
                        bp.Booking.JourneyDate.Date ==
                            JourneyDate.Date &&
                        bp.Booking.TravelClass ==
                            TravelClass &&
                        bp.Booking.Status != "Cancelled")
                    .Select(bp => bp.SeatNumber)
                    .ToListAsync();

            // =====================================
            // 13. DETERMINE SEATS PER COACH
            // =====================================

            int seatsPerCoach;

            if (TravelClass.Equals(
                    "2AC",
                    StringComparison.OrdinalIgnoreCase))
            {
                seatsPerCoach = 54;
            }
            else
            {
                seatsPerCoach = 72;
            }

            // =====================================
            // 14. FIND AVAILABLE SEATS
            // =====================================

            var availableSeats =
                Enumerable
                    .Range(1, seatsPerCoach)
                    .Where(s => !occupiedSeats.Contains(s))
                    .ToList();

            if (availableSeats.Count < Passengers.Count)
            {
                ModelState.AddModelError(
                    "",
                    "Not enough berths are available.");

                return Page();
            }

            // =====================================
            // 15. AUTO ASSIGN BERTHS
            // =====================================

            var assignedPassengers =
                new List<AssignedPassenger>();

            var remainingSeats =
                new List<int>(availableSeats);

            for (int i = 0;
                 i < Passengers.Count;
                 i++)
            {
                var passenger = Passengers[i];

                string preference =
                    passenger.BerthPreference;

                // Age above 60 requires lower berth
                if (passenger.Age > 60)
                {
                    preference = "Lower";
                }

                int? assignedSeat =
                    FindPreferredSeat(
                        remainingSeats,
                        preference,
                        TravelClass);

                // =================================
                // PREFERRED BERTH NOT AVAILABLE
                // =================================

                if (assignedSeat == null)
                {
                    if (!UseAnyAvailable)
                    {
                        string name =
                            string.IsNullOrWhiteSpace(
                                passenger.PassengerName)
                            ? $"Passenger {i + 1}"
                            : passenger.PassengerName;

                        Message =
                            $"{name}: {preference} berth is not available. " +
                            "Would you like any available berth?";

                        ShowAnyAvailableConfirmation = true;

                        return Page();
                    }

                    // Assign any available berth
                    assignedSeat =
                        remainingSeats.FirstOrDefault();

                    if (assignedSeat == 0)
                    {
                        ModelState.AddModelError(
                            "",
                            "No available berth.");

                        return Page();
                    }
                }

                int seatNumber =
                    assignedSeat.Value;

                assignedPassengers.Add(
                    new AssignedPassenger
                    {
                        PassengerName =
                            passenger.PassengerName.Trim(),

                        Age =
                            passenger.Age,

                        Gender =
                            passenger.Gender,

                        SeatNumber =
                            seatNumber,

                        CoachNumber =
                            GetCoachNumber(
                                seatNumber,
                                TravelClass),

                        BerthType =
                            GetBerthType(
                                seatNumber,
                                TravelClass)
                    });

                remainingSeats.Remove(seatNumber);
            }

            // =====================================
            // 16. GENERATE BOOKING REFERENCE
            // =====================================

            string bookingReference;

            do
            {
                bookingReference =
                    RandomNumberGenerator
                        .GetInt32(
                            1000000000,
                            2000000000)
                        .ToString();
            }
            while (await _context.Bookings
                .AnyAsync(b =>
                    b.BookingReference ==
                    bookingReference));

            // =====================================
            // 17. CREATE BOOKING
            // =====================================

            var booking = new Booking
            {
                BookingReference =
                    bookingReference,

                TrainId =
                    train.TrainId,

                FromStation =
                    FromStation.Trim(),

                ToStation =
                    ToStation.Trim(),

                PassengerName =
                    Passengers[0]
                        .PassengerName
                        .Trim(),

                PassengerAge =
                    Passengers[0].Age,

                Gender =
                    Passengers[0].Gender,

                Phone =
                    PassengerPhone.Trim(),

                PhoneNumber =
                    PassengerPhone.Trim(),

                PassengerEmail =
                    PassengerEmail.Trim(),

                JourneyDate =
                    JourneyDate.Date,

                NumberOfPassengers =
                    Passengers.Count,

                TravelClass =
                    TravelClass.Trim(),

                TotalFare =
                    totalAmount,

                BookingDate =
                    DateTime.Now,

                Status =
                    "Pending",

                Passengers =
                    assignedPassengers
                        .Select(p =>
                            new BookingPassenger
                            {
                                PassengerName =
                                    p.PassengerName,

                                Age =
                                    p.Age,

                                Gender =
                                    p.Gender,

                                SeatNumber =
                                    p.SeatNumber,

                                CoachNumber =
                                    p.CoachNumber,

                                BerthPreference =
                                    p.BerthType
                            })
                        .ToList()
            };

            // =====================================
            // 18. SAVE
            // =====================================

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();

            // =====================================
            // 19. BOOKING SUMMARY
            // =====================================

            return RedirectToPage(
                "/BookingSummary",
                new
                {
                    bookingId =
                        booking.BookingId
                });
        }

        // =========================================
        // FIND PREFERRED SEAT
        // =========================================

        private static int? FindPreferredSeat(
            List<int> availableSeats,
            string preference,
            string travelClass)
        {
            foreach (int seat in availableSeats)
            {
                string berth =
                    GetBerthType(
                        seat,
                        travelClass);

                if (preference.Equals(
                        "Any",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return seat;
                }

                if (berth.Equals(
                        preference,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return seat;
                }
            }

            return null;
        }

        // =========================================
        // GET BERTH TYPE
        // =========================================

        private static string GetBerthType(
            int seatNumber,
            string travelClass)
        {
            if (travelClass.Equals(
                    "2AC",
                    StringComparison.OrdinalIgnoreCase))
            {
                int position =
                    ((seatNumber - 1) % 6) + 1;

                return position switch
                {
                    1 => "Lower",
                    2 => "Upper",
                    3 => "Lower",
                    4 => "Upper",
                    5 => "Side Lower",
                    6 => "Side Upper",
                    _ => "Any"
                };
            }

            int sleeperPosition =
                ((seatNumber - 1) % 8) + 1;

            return sleeperPosition switch
            {
                1 => "Lower",
                2 => "Middle",
                3 => "Upper",
                4 => "Lower",
                5 => "Middle",
                6 => "Upper",
                7 => "Side Lower",
                8 => "Side Upper",
                _ => "Any"
            };
        }

        // =========================================
        // GET COACH NUMBER
        // =========================================

        private static string GetCoachNumber(
            int seatNumber,
            string travelClass)
        {
            int seatsPerCoach =
                travelClass.Equals(
                    "2AC",
                    StringComparison.OrdinalIgnoreCase)
                    ? 54
                    : 72;

            int coachIndex =
                ((seatNumber - 1) / seatsPerCoach) + 1;

            if (travelClass.Equals(
                    "Sleeper",
                    StringComparison.OrdinalIgnoreCase))
            {
                return $"S{coachIndex}";
            }

            if (travelClass.Equals(
                    "3AC",
                    StringComparison.OrdinalIgnoreCase))
            {
                return $"B{coachIndex}";
            }

            return $"A{coachIndex}";
        }
    }

    // =============================================
    // PASSENGER INPUT
    // =============================================

    public class PassengerInput
    {
        public string PassengerName { get; set; } = "";

        public int Age { get; set; }

        public string Gender { get; set; } = "";

        public string BerthPreference { get; set; } = "Any";
    }

    // =============================================
    // ASSIGNED PASSENGER
    // =============================================

    public class AssignedPassenger
    {
        public string PassengerName { get; set; } = "";

        public int Age { get; set; }

        public string Gender { get; set; } = "";

        public int SeatNumber { get; set; }

        public string CoachNumber { get; set; } = "";

        public string BerthType { get; set; } = "";
    }
}