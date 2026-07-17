using AirlineReservation.Models;
using AirlineReservation.Reports;

namespace AirlineReservation.Manager
{
    // Phần B - LINQ: Q5 (5 truy vấn cơ bản) + Q6 (4 kỹ thuật tổng hợp nâng cao)
    // Toàn bộ dùng LINQ thuần, không dùng vòng lặp for/foreach thủ công
    public partial class SkyLinkManager
    {
        /// <summary>Q5.1 - Booking Confirmed của 1 chuyến bay, sắp xếp theo SeatNumber.</summary>
        public List<BookingSummaryDto> GetConfirmedBookingsByFlight(int theiFlightId)
        {
            GetFlightByIdOrThrow(theiFlightId); // validate FlightId tồn tại trước khi query

            return myoBookings
                .Where(b => b.FlightId == theiFlightId && b.Status == BookingStatus.Confirmed)
                .OrderBy(b => b.SeatNumber)
                .Select(b => new BookingSummaryDto(b.PassengerName, b.PassportNumber, b.SeatNumber, b.BookingFee))
                .ToList();
        }

        /// <summary>Q5.2 - Top 5 chuyến bay đắt nhất còn chỗ trống (Confirmed &lt; TotalSeats).</summary>
        public List<ExpensiveFlightDto> GetTop5MostExpensiveAvailableFlights()
        {
            return myoFlights
                .Select(f => new
                {
                    Flight = f,
                    Airline = myoAirlines.First(a => a.Id == f.AirlineId),
                    ConfirmedCount = myoBookings.Count(b => b.FlightId == f.Id && b.Status == BookingStatus.Confirmed)
                })
                .Where(x => x.ConfirmedCount < x.Flight.TotalSeats)
                .OrderByDescending(x => x.Flight.PricePerSeat)
                .Take(5)
                .Select(x => new ExpensiveFlightDto(
                    x.Airline.AirlineName, x.Flight.FlightCode, x.Flight.Origin, x.Flight.Destination,
                    x.Flight.PricePerSeat, x.Flight.TotalSeats - x.ConfirmedCount))
                .ToList();
        }

        /// <summary>Q5.3 - Doanh thu từng hãng: số chuyến, số booking, số Confirmed, tổng doanh thu.</summary>
        public List<AirlineRevenueDto> GetAirlineRevenueReport()
        {
            return myoAirlines
                .Select(a => new
                {
                    a.AirlineName,
                    TotalFlights = myoFlights.Count(f => f.AirlineId == a.Id),
                    BookingsOfAirline = myoBookings.Where(b =>
                        myoFlights.Any(f => f.Id == b.FlightId && f.AirlineId == a.Id))
                })
                .Select(x => new AirlineRevenueDto(
                    x.AirlineName,
                    x.TotalFlights,
                    x.BookingsOfAirline.Count(),
                    x.BookingsOfAirline.Count(b => b.Status == BookingStatus.Confirmed),
                    x.BookingsOfAirline.Where(b => b.Status == BookingStatus.Confirmed).Sum(b => b.BookingFee)))
                .OrderByDescending(x => x.TotalRevenue)
                .ToList();
        }

        /// <summary>Q5.4 - Hành khách (theo PassportNumber) đã đặt nhiều hơn 1 chuyến bay.</summary>
        public List<FrequentPassengerDto> GetPassengersWithMultipleBookings()
        {
            return myoBookings
                .GroupBy(b => new { b.PassportNumber, b.PassengerName })
                .Select(g => new FrequentPassengerDto(
                    g.Key.PassengerName, g.Key.PassportNumber, g.Select(b => b.FlightId).Distinct().Count()))
                .Where(x => x.FlightCount > 1)
                .OrderByDescending(x => x.FlightCount)
                .ToList();
        }

        /// <summary>Q5.5 - Lịch trình bay theo tuyến Origin-Destination, sắp xếp tăng dần theo DepartureTime.</summary>
        public List<RouteScheduleDto> GetFlightScheduleByRoute(string thesOrigin, string thesDestination)
        {
            // validate định dạng trước khi query, cùng quy tắc với Flight (3 chữ HOA, không trùng nhau)
            if (string.IsNullOrWhiteSpace(thesOrigin) || thesOrigin.Length != 3 || !thesOrigin.All(char.IsUpper))
                throw new ArgumentException("Origin phải đúng 3 chữ cái HOA (ví dụ: 'HAN').", nameof(thesOrigin));

            if (string.IsNullOrWhiteSpace(thesDestination) || thesDestination.Length != 3 || !thesDestination.All(char.IsUpper))
                throw new ArgumentException("Destination phải đúng 3 chữ cái HOA (ví dụ: 'SGN').", nameof(thesDestination));

            if (thesOrigin.Equals(thesDestination, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Origin không được trùng Destination.");

            return myoFlights
                .Where(f => f.Origin.Equals(thesOrigin, StringComparison.OrdinalIgnoreCase)
                         && f.Destination.Equals(thesDestination, StringComparison.OrdinalIgnoreCase))
                .OrderBy(f => f.DepartureTime)
                .Select(f => new RouteScheduleDto(
                    f.FlightCode, f.DepartureTime, f.DurationMinutes, f.PricePerSeat,
                    f.TotalSeats - myoBookings.Count(b => b.FlightId == f.Id && b.Status == BookingStatus.Confirmed)))
                .ToList();
        }

        /// <summary>Q6.1 - Ngày trong tuần có nhiều chuyến khởi hành nhất.</summary>
        public BusiestDayDto? GetBusiestDayOfWeek()
        {
            return myoFlights
                .GroupBy(f => f.DepartureTime.DayOfWeek)
                .Select(g => new BusiestDayDto(g.Key.ToString(), g.Count()))
                .OrderByDescending(x => x.DepartureCount)
                .FirstOrDefault();
        }

        /// <summary>Q6.2 - Load factor trung bình từng hãng (trung bình load factor của từng chuyến), làm tròn 2 số lẻ.</summary>
        public List<AirlineLoadFactorDto> GetAverageLoadFactorByAirline()
        {
            return myoAirlines
                .Select(a => new
                {
                    a.AirlineName,
                    LoadFactors = myoFlights
                        .Where(f => f.AirlineId == a.Id)
                        .Select(f => myoBookings.Count(b => b.FlightId == f.Id && b.Status == BookingStatus.Confirmed) * 100m / f.TotalSeats)
                })
                .Where(x => x.LoadFactors.Any())
                .Select(x => new AirlineLoadFactorDto(x.AirlineName, Math.Round(x.LoadFactors.Average(), 2)))
                .ToList();
        }

        /// <summary>Q6.3 - Gom nhóm theo tuyến bay: số chuyến, giá thấp/cao/trung bình, sắp xếp giảm dần theo số chuyến.</summary>
        public List<RouteStatsDto> GetRouteStatistics()
        {
            return myoFlights
                .GroupBy(f => $"{f.Origin}→{f.Destination}")
                .Select(g => new RouteStatsDto(
                    g.Key, g.Count(), g.Min(f => f.PricePerSeat), g.Max(f => f.PricePerSeat),
                    Math.Round(g.Average(f => f.PricePerSeat), 2)))
                .OrderByDescending(x => x.FlightCount)
                .ToList();
        }

        /// <summary>Q6.4 - Hành khách có tất cả booking đều ở trạng thái Cancelled.</summary>
        public List<CancelledPassengerDto> GetPassengersWhoCancelledAll()
        {
            return myoBookings
                .GroupBy(b => new { b.PassportNumber, b.PassengerName })
                .Where(g => g.All(b => b.Status == BookingStatus.Cancelled))
                .Select(g => new CancelledPassengerDto(g.Key.PassengerName, g.Key.PassportNumber, g.Count()))
                .ToList();
        }
    }
}
