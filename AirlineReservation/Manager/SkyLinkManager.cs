using AirlineReservation.Models;

namespace AirlineReservation.Manager
{
    /// <summary>
    /// Lớp quản lý trung tâm của hệ thống SkyLink.
    /// Chịu trách nhiệm thêm/xoá và validate toàn bộ Airlines, Flights, Bookings.
    /// </summary>
    public partial class SkyLinkManager
    {
        // ─── Private Storage ─────────────────────────────────────────────────
        private List<Airline> myoAirlines;
        private List<Flight>  myoFlights;
        private List<Booking> myoBookings;

        // ═════════════════════════════════════════════════════════════════════
        // // Part C: Quản lý lịch sử thao tác booking để đáp ứng tính năng hoàn tác (Q7)
        // ═════════════════════════════════════════════════════════════════════
        private SkyStack<Booking> myoBookingHistory = new SkyStack<Booking>();

        // ─── Auto-increment counters ──────────────────────────────────────────
        private int myiNextAirlineId = 1;
        private int myiNextFlightId  = 1;
        private int myiNextBookingId = 1;

        // ─── Constructor ─────────────────────────────────────────────────────

        /// <summary>
        /// Khởi tạo SkyLinkManager với các danh sách rỗng.
        /// </summary>
        public SkyLinkManager()
        {
            myoAirlines = new List<Airline>();
            myoFlights  = new List<Flight>();
            myoBookings = new List<Booking>();
        }

        // ─── Read-only Views ─────────────────────────────────────────────────

        /// <summary>Danh sách hãng bay (read-only view).</summary>
        public IReadOnlyList<Airline> Airlines => myoAirlines.AsReadOnly();

        /// <summary>Danh sách chuyến bay (read-only view).</summary>
        public IReadOnlyList<Flight> Flights => myoFlights.AsReadOnly();

        /// <summary>Danh sách booking (read-only view).</summary>
        public IReadOnlyList<Booking> Bookings => myoBookings.AsReadOnly();

        // ═════════════════════════════════════════════════════════════════════
        // AIRLINE METHODS
        // ═════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Thêm một hãng hàng không mới vào hệ thống.
        /// Kiểm tra AirlineName và IATACode phải unique toàn hệ thống.
        /// </summary>
        /// <param name="thesAirlineName">Tên hãng bay — phải unique.</param>
        /// <param name="thesIATACode">Mã IATA 2 chữ HOA — phải unique.</param>
        /// <param name="thesCountry">Quốc gia.</param>
        /// <param name="theiFoundedYear">Năm thành lập.</param>
        /// <returns>Đối tượng Airline vừa được thêm.</returns>
        public Airline AddAirline(string thesAirlineName, string thesIATACode,
                                  string thesCountry, int theiFoundedYear)
        {
            // Kiểm tra trùng AirlineName
            if (myoAirlines.Any(a => a.AirlineName.Equals(
                    thesAirlineName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(
                    $"AirlineName '{thesAirlineName}' đã tồn tại trong hệ thống.");

            // Kiểm tra trùng IATACode
            if (myoAirlines.Any(a => a.IATACode.Equals(
                    thesIATACode, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(
                    $"IATACode '{thesIATACode}' đã tồn tại trong hệ thống.");

            var aoNewAirline = new Airline(myiNextAirlineId++, thesAirlineName,
                                           thesIATACode, thesCountry, theiFoundedYear);
            myoAirlines.Add(aoNewAirline);
            Console.WriteLine($"  ✅ Thêm hãng bay thành công: {aoNewAirline.GetSummary()}");
            return aoNewAirline;
        }

        // ═════════════════════════════════════════════════════════════════════
        // FLIGHT METHODS
        // ═════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Thêm một chuyến bay thường mới vào hệ thống.
        /// Kiểm tra AirlineId tồn tại; FlightCode được tự động sinh.
        /// </summary>
        /// <param name="theiAirlineId">FK — ID hãng bay.</param>
        /// <param name="thesOrigin">Sân bay xuất phát (3 chữ HOA).</param>
        /// <param name="thesDestination">Sân bay đích (3 chữ HOA, khác Origin).</param>
        /// <param name="theoDepartureTime">Giờ khởi hành (phải là tương lai).</param>
        /// <param name="theiDurationMinutes">Thời gian bay (phút).</param>
        /// <param name="theiTotalSeats">Tổng số ghế.</param>
        /// <param name="thedPricePerSeat">Giá mỗi ghế.</param>
        /// <returns>Đối tượng Flight vừa được thêm.</returns>
        public Flight AddFlight(int theiAirlineId, string thesOrigin,
                                string thesDestination, DateTime theoDepartureTime,
                                int theiDurationMinutes, int theiTotalSeats,
                                decimal thedPricePerSeat)
        {
            Airline aoAirline = GetAirlineByIdOrThrow(theiAirlineId);

            int    aiFlightId   = myiNextFlightId++;
            string asFlightCode = GenerateFlightCode(aoAirline.IATACode, thesOrigin, aiFlightId);

            var aoFlight = new Flight(aiFlightId, theiAirlineId, asFlightCode,
                                      thesOrigin, thesDestination, theoDepartureTime,
                                      theiDurationMinutes, theiTotalSeats, thedPricePerSeat);
            myoFlights.Add(aoFlight);
            Console.WriteLine($"  ✅ Thêm chuyến bay thành công: {aoFlight.GetSummary()}");
            return aoFlight;
        }

        /// <summary>
        /// Thêm một chuyến bay hạng thương gia (BusinessFlight) vào hệ thống.
        /// Kiểm tra AirlineId tồn tại; FlightCode được tự động sinh.
        /// </summary>
        /// <param name="theiAirlineId">FK — ID hãng bay.</param>
        /// <param name="thesOrigin">Sân bay xuất phát (3 chữ HOA).</param>
        /// <param name="thesDestination">Sân bay đích (3 chữ HOA, khác Origin).</param>
        /// <param name="theoDepartureTime">Giờ khởi hành (phải là tương lai).</param>
        /// <param name="theiDurationMinutes">Thời gian bay (phút).</param>
        /// <param name="theiTotalSeats">Tổng số ghế.</param>
        /// <param name="thedPricePerSeat">Giá mỗi ghế.</param>
        /// <param name="thebLoungeAccess">Có phòng chờ VIP không.</param>
        /// <param name="thebMealIncluded">Có bữa ăn không.</param>
        /// <param name="thedPremiumSurcharge">Phụ phí hạng thương gia.</param>
        /// <returns>Đối tượng BusinessFlight vừa được thêm.</returns>
        public BusinessFlight AddBusinessFlight(int theiAirlineId, string thesOrigin,
                                                string thesDestination, DateTime theoDepartureTime,
                                                int theiDurationMinutes, int theiTotalSeats,
                                                decimal thedPricePerSeat,
                                                bool thebLoungeAccess, bool thebMealIncluded,
                                                decimal thedPremiumSurcharge)
        {
            Airline aoAirline = GetAirlineByIdOrThrow(theiAirlineId);

            int    aiFlightId   = myiNextFlightId++;
            string asFlightCode = GenerateFlightCode(aoAirline.IATACode, thesOrigin, aiFlightId);

            var aoFlight = new BusinessFlight(aiFlightId, theiAirlineId, asFlightCode,
                                              thesOrigin, thesDestination, theoDepartureTime,
                                              theiDurationMinutes, theiTotalSeats, thedPricePerSeat,
                                              thebLoungeAccess, thebMealIncluded, thedPremiumSurcharge);
            myoFlights.Add(aoFlight);
            Console.WriteLine($"  ✅ Thêm BusinessFlight thành công: {aoFlight.GetSummary()}");
            return aoFlight;
        }

        // ═════════════════════════════════════════════════════════════════════
        // BOOKING METHODS
        // ═════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Thêm một booking mới vào hệ thống.
        /// Kiểm tra FlightId tồn tại, trùng ghế, trùng passport, và hết chỗ.
        /// </summary>
        /// <param name="theiFlightId">FK — ID chuyến bay.</param>
        /// <param name="thesPassengerName">Họ tên đầy đủ hành khách.</param>
        /// <param name="thesPassportNumber">Số hộ chiếu — unique toàn hệ thống.</param>
        /// <param name="thesSeatNumber">Số ghế — unique trong chuyến bay.</param>
        /// <param name="theoStatus">Trạng thái booking (mặc định Pending).</param>
        /// <returns>Đối tượng Booking vừa được thêm.</returns>
        public Booking AddBooking(int theiFlightId, string thesPassengerName,
                                  string thesPassportNumber, string thesSeatNumber,
                                  BookingStatus theoStatus = BookingStatus.Pending)
        {
            Flight aoFlight = GetFlightByIdOrThrow(theiFlightId);

            // Kiểm tra trùng PassportNumber trong cùng chuyến bay, bỏ qua booking đã Cancelled
            // (1 hộ chiếu vẫn được đặt nhiều chuyến khác nhau — chỉ chặn trùng active booking trên cùng 1 chuyến)
            if (myoBookings.Any(b => b.FlightId == theiFlightId &&
                    b.PassportNumber.Equals(thesPassportNumber, StringComparison.OrdinalIgnoreCase) &&
                    b.Status != BookingStatus.Cancelled))
                throw new InvalidOperationException(
                    $"Hộ chiếu '{thesPassportNumber}' đã có booking trên chuyến bay #{theiFlightId}.");

            // Kiểm tra trùng SeatNumber trong cùng chuyến bay
            if (myoBookings.Any(b => b.FlightId == theiFlightId &&
                    b.SeatNumber.Equals(thesSeatNumber, StringComparison.OrdinalIgnoreCase) &&
                    b.Status != BookingStatus.Cancelled))
                throw new InvalidOperationException(
                    $"Ghế '{thesSeatNumber}' đã được đặt trên chuyến bay #{theiFlightId}.");

            // Kiểm tra sức chứa (chỉ đếm Confirmed)
            int aiConfirmedCount = myoBookings.Count(
                b => b.FlightId == theiFlightId && b.Status == BookingStatus.Confirmed);

            if (theoStatus == BookingStatus.Confirmed && aiConfirmedCount >= aoFlight.TotalSeats)
                throw new InvalidOperationException(
                    $"Chuyến bay #{theiFlightId} ({aoFlight.FlightCode}) đã hết chỗ " +
                    $"({aoFlight.TotalSeats}/{aoFlight.TotalSeats} ghế đã được xác nhận).");

            var aoBooking = new Booking(myiNextBookingId++, theiFlightId,
                                        aoFlight.PricePerSeat,
                                        thesPassengerName, thesPassportNumber,
                                        thesSeatNumber, theoStatus);
            myoBookings.Add(aoBooking);
            Console.WriteLine($"  ✅ Thêm booking thành công: {aoBooking.GetSummary()}");

            // ═════════════════════════════════════════════════════════════════
            // // Part C: Push đối tượng vừa tạo vào Stack lịch sử trước khi trả về
            // ═════════════════════════════════════════════════════════════════
            myoBookingHistory.Push(aoBooking);

            return aoBooking;
        }

        // ═════════════════════════════════════════════════════════════════════
        // Q4 — AUTO-GENERATE FLIGHT CODE
        // ═════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Tự động sinh mã chuyến bay theo quy tắc:
        /// IATACode (2 ký tự) + Origin (3 ký tự) + FlightId (3 chữ số, thêm 0 đầu).
        /// Ví dụ: IATACode="VJ", Origin="HAN", FlightId=7 → "VJHAN007".
        /// Nếu trùng mã → thêm hậu tố số: "VJHAN007" → "VJHAN0071" → "VJHAN0072"...
        /// </summary>
        /// <param name="thesIATACode">Mã IATA 2 ký tự của hãng bay.</param>
        /// <param name="thesOrigin">Mã sân bay xuất phát 3 ký tự.</param>
        /// <param name="theiFlightId">ID chuyến bay để tạo phần cuối mã.</param>
        /// <returns>Mã chuyến bay duy nhất trong hệ thống.</returns>
        public string GenerateFlightCode(string thesIATACode, string thesOrigin, int theiFlightId)
        {
            string asBaseCode = $"{thesIATACode}{thesOrigin}{theiFlightId:D3}";

            // Nếu không trùng → trả về luôn
            if (!myoFlights.Any(f => f.FlightCode.Equals(asBaseCode, StringComparison.OrdinalIgnoreCase)))
                return asBaseCode;

            // Nếu trùng → thêm hậu tố số tăng dần
            int aiSuffix = 1;
            string asCandidate;
            do
            {
                asCandidate = $"{asBaseCode}{aiSuffix}";
                aiSuffix++;
            }
            while (myoFlights.Any(f => f.FlightCode.Equals(
                       asCandidate, StringComparison.OrdinalIgnoreCase)));

            return asCandidate;
        }

        // ═════════════════════════════════════════════════════════════════════
        // PRIVATE HELPERS
        // ═════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Tìm hãng bay theo ID, throw nếu không tồn tại.
        /// </summary>
        /// <param name="theiAirlineId">ID cần tìm.</param>
        /// <returns>Đối tượng Airline tương ứng.</returns>
        private Airline GetAirlineByIdOrThrow(int theiAirlineId)
        {
            Airline? aoAirline = myoAirlines.FirstOrDefault(a => a.Id == theiAirlineId);
            if (aoAirline == null)
                throw new InvalidOperationException(
                    $"Không tìm thấy hãng bay với ID={theiAirlineId}.");
            return aoAirline;
        }

        /// <summary>
        /// Tìm chuyến bay theo ID, throw nếu không tồn tại.
        /// </summary>
        /// <param name="theiFlightId">ID cần tìm.</param>
        /// <returns>Đối tượng Flight tương ứng.</returns>
        private Flight GetFlightByIdOrThrow(int theiFlightId)
        {
            Flight? aoFlight = myoFlights.FirstOrDefault(f => f.Id == theiFlightId);
            if (aoFlight == null)
                throw new InvalidOperationException(
                    $"Không tìm thấy chuyến bay với ID={theiFlightId}.");
            return aoFlight;
        }

        // ═════════════════════════════════════════════════════════════════════
        // // Part C: CÁC PHƯƠNG THỨC BỔ SUNG CHO CÂU Q7
        // ═════════════════════════════════════════════════════════════════════

        /// <summary>
        /// // Part C: Thực hiện huỷ trạng thái của Booking và lưu vào Stack phục vụ Undo.
        /// </summary>
        public void CancelBooking(int theiBookingId)
        {
            Booking aoBooking = myoBookings.FirstOrDefault(b => b.Id == theiBookingId);
            if (aoBooking == null)
                throw new InvalidOperationException($"Không tồn tại thực thể Booking với mã số ID = {theiBookingId}");

            if (aoBooking.Status == BookingStatus.Cancelled)
            {
                Console.WriteLine("  ⚠️ Bản ghi này vốn dĩ đã ở trạng thái huỷ bỏ.");
                return;
            }

            aoBooking.Status = BookingStatus.Cancelled;
            myoBookingHistory.Push(aoBooking);
            Console.WriteLine($"  ❌ Hệ thống ghi nhận huỷ thành công: {aoBooking.GetSummary()}");
        }

        /// <summary>
        /// // Part C: Khôi phục trạng thái tác vụ Booking gần nhất (Hoàn tác thêm mới hoặc Hoàn tác huỷ).
        /// </summary>
        public void UndoLastBookingAction()
        {
            if (myoBookingHistory.IsEmpty())
            {
                Console.WriteLine("  ⚠️ Bộ nhớ lịch sử rỗng. Không có thao tác nào để tiến hành hoàn tác.");
                return;
            }

            Booking aoLastActionItem = myoBookingHistory.Pop();

            if (aoLastActionItem.Status == BookingStatus.Cancelled)
            {
                // Thao tác trước đó là HUỶ -> Hoàn tác bằng cách đặt lại thành Confirmed
                aoLastActionItem.Status = BookingStatus.Confirmed;
                Console.WriteLine($"  🔄 Hoàn tác thành công: Phục hồi trạng thái huỷ -> {aoLastActionItem.GetSummary()}");
            }
            else
            {
                // Thao tác trước đó là THÊM MỚI -> Hoàn tác bằng cách gỡ bỏ hẳn khỏi danh sách tổng
                myoBookings.Remove(aoLastActionItem);
                Console.WriteLine($"  🔄 Hoàn tác thành công: Thu hồi bản ghi vừa được tạo -> {aoLastActionItem.GetSummary()}");
            }
        }
    }
}
