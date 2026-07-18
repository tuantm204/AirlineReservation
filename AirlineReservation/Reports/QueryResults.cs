namespace AirlineReservation.Reports
{
    // Kết quả Q5.1: booking đã Confirmed trên 1 chuyến bay
    public record BookingSummaryDto(string PassengerName, string PassportNumber, string SeatNumber, decimal BookingFee);

    // Kết quả Q5.2: chuyến bay đắt nhất còn chỗ trống
    public record ExpensiveFlightDto(string AirlineName, string FlightCode, string Origin, string Destination, decimal PricePerSeat, int AvailableSeats);

    // Kết quả Q5.3: báo cáo doanh thu theo hãng
    public record AirlineRevenueDto(string AirlineName, int TotalFlights, int TotalBookings, int ConfirmedBookings, decimal TotalRevenue);

    // Kết quả Q5.4: hành khách đặt nhiều chuyến bay
    public record FrequentPassengerDto(string PassengerName, string PassportNumber, int FlightCount);

    // Kết quả Q5.5: lịch trình bay theo tuyến
    public record RouteScheduleDto(string FlightCode, DateTime DepartureTime, int DurationMinutes, decimal PricePerSeat, int AvailableSeats);

    // Kết quả Q6.1: ngày bận rộn nhất trong tuần
    public record BusiestDayDto(string DayName, int DepartureCount);

    // Kết quả Q6.2: load factor trung bình theo hãng
    public record AirlineLoadFactorDto(string AirlineName, decimal AvgLoadFactor);

    // Kết quả Q6.3: thống kê theo tuyến bay
    public record RouteStatsDto(string Route, int FlightCount, decimal MinPrice, decimal MaxPrice, decimal AvgPrice);

    // Kết quả Q6.4: hành khách đã hủy toàn bộ booking
    public record CancelledPassengerDto(string PassengerName, string PassportNumber, int CancelledCount);
}
