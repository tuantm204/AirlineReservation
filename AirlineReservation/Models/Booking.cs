namespace AirlineReservation.Models
{
    /// <summary>
    /// Đại diện cho một booking (đặt chỗ) của hành khách trên chuyến bay trong hệ thống SkyLink.
    /// Kế thừa từ <see cref="SkyEntity"/>.
    /// BookingFee được tính tự động = PricePerSeat × 1.05 (phụ phí 5%).
    /// </summary>
    public class Booking : SkyEntity
    {
        // ─── Private Fields ──────────────────────────────────────────────────
        private int           myiFlightId;
        private string        mysPassengerName;
        private string        mysPassportNumber;
        private string        mysSeatNumber;
        private BookingStatus myoStatus;
        private decimal       mydFlightPricePerSeat;   // lưu giá gốc để tính BookingFee

        // ─── Constructor ─────────────────────────────────────────────────────

        /// <summary>
        /// Khởi tạo một booking mới.
        /// </summary>
        /// <param name="theiId">ID tự tăng của booking.</param>
        /// <param name="theiFlightId">FK — ID chuyến bay (read-only).</param>
        /// <param name="thedFlightPricePerSeat">Giá ghế của chuyến bay để tính BookingFee.</param>
        /// <param name="thesPassengerName">Họ tên đầy đủ hành khách — không được rỗng.</param>
        /// <param name="thesPassportNumber">Số hộ chiếu — unique toàn hệ thống.</param>
        /// <param name="thesSeatNumber">Số ghế (ví dụ: "12A") — unique trong chuyến bay.</param>
        /// <param name="theoStatus">Trạng thái booking ban đầu.</param>
        public Booking(int theiId, int theiFlightId, decimal thedFlightPricePerSeat,
                       string thesPassengerName, string thesPassportNumber,
                       string thesSeatNumber, BookingStatus theoStatus = BookingStatus.Pending)
            : base(theiId)
        {
            if (string.IsNullOrWhiteSpace(thesPassengerName))
                throw new ArgumentException("PassengerName không được để trống.", nameof(thesPassengerName));

            if (string.IsNullOrWhiteSpace(thesPassportNumber))
                throw new ArgumentException("PassportNumber không được để trống.", nameof(thesPassportNumber));

            if (string.IsNullOrWhiteSpace(thesSeatNumber))
                throw new ArgumentException("SeatNumber không được để trống.", nameof(thesSeatNumber));

            if (thedFlightPricePerSeat <= 0)
                throw new ArgumentException("FlightPricePerSeat phải > 0.", nameof(thedFlightPricePerSeat));

            myiFlightId          = theiFlightId;
            mydFlightPricePerSeat = thedFlightPricePerSeat;
            mysPassengerName     = thesPassengerName;
            mysPassportNumber    = thesPassportNumber;
            mysSeatNumber        = thesSeatNumber;
            myoStatus            = theoStatus;
        }

        // ─── Public Properties ───────────────────────────────────────────────

        /// <summary>FK — ID chuyến bay chủ quản (read-only).</summary>
        public int FlightId => myiFlightId;

        /// <summary>Họ tên đầy đủ của hành khách — không được rỗng.</summary>
        public string PassengerName
        {
            get => mysPassengerName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("PassengerName không được để trống.");
                mysPassengerName = value;
            }
        }

        /// <summary>Số hộ chiếu — unique toàn hệ thống (read-only sau khi tạo).</summary>
        public string PassportNumber => mysPassportNumber;

        /// <summary>Số ghế (ví dụ: "12A") — unique trong cùng chuyến bay (read-only sau khi tạo).</summary>
        public string SeatNumber => mysSeatNumber;

        /// <summary>Trạng thái booking (Confirmed / Pending / Cancelled).</summary>
        public BookingStatus Status
        {
            get => myoStatus;
            set => myoStatus = value;
        }

        /// <summary>
        /// Phí booking — tự động tính = PricePerSeat × 1.05 (phụ phí 5%).
        /// Chỉ có getter, không thể set thủ công.
        /// </summary>
        public decimal BookingFee => mydFlightPricePerSeat * 1.05m;

        // ─── SkyEntity Overrides ─────────────────────────────────────────────

        /// <summary>Loại thực thể — luôn trả về "Booking".</summary>
        public override string EntityType => "Booking";

        /// <summary>
        /// Trả về thông tin chi tiết của booking.
        /// </summary>
        /// <returns>Chuỗi mô tả chi tiết booking.</returns>
        public override string GetInfo()
        {
            return $"[Booking] ID={Id} | FlightId={myiFlightId} " +
                   $"| Hành khách: {mysPassengerName} | Hộ chiếu: {mysPassportNumber} " +
                   $"| Ghế: {mysSeatNumber} | Trạng thái: {myoStatus} " +
                   $"| Phí: {BookingFee:C}";
        }

        /// <summary>
        /// Tóm tắt ngắn gọn về booking.
        /// </summary>
        /// <returns>Chuỗi tóm tắt booking.</returns>
        public override string GetSummary()
        {
            return $"[Booking] {mysPassengerName} — Ghế {mysSeatNumber} " +
                   $"(Flight #{myiFlightId}) — {myoStatus}";
        }
    }
}
