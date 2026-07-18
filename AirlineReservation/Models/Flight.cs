namespace AirlineReservation.Models
{
    /// <summary>
    /// Đại diện cho một chuyến bay thuộc một hãng hàng không trong hệ thống SkyLink.
    /// Kế thừa từ <see cref="SkyEntity"/>.
    /// </summary>
    public class Flight : SkyEntity
    {
        // ─── Private Fields ──────────────────────────────────────────────────
        private int    myiAirlineId;
        private string mysFlightCode;
        private string mysOrigin;
        private string mysDestination;
        private DateTime myoDepartureTime;
        private int    myiDurationMinutes;
        private int    myiTotalSeats;
        private decimal mydPricePerSeat;

        // ─── Constructor ─────────────────────────────────────────────────────

        /// <summary>
        /// Khởi tạo một chuyến bay mới.
        /// </summary>
        /// <param name="theiId">ID tự tăng của chuyến bay.</param>
        /// <param name="theiAirlineId">FK — ID hãng bay chủ quản (read-only).</param>
        /// <param name="thesFlightCode">Mã chuyến bay được tạo tự động (read-only).</param>
        /// <param name="thesOrigin">Mã sân bay xuất phát — 3 chữ cái HOA (ví dụ: "HAN").</param>
        /// <param name="thesDestination">Mã sân bay đích — 3 chữ cái HOA, khác Origin.</param>
        /// <param name="theoDepartureTime">Giờ khởi hành — phải trong tương lai.</param>
        /// <param name="theiDurationMinutes">Thời gian bay (phút) — phải > 0.</param>
        /// <param name="theiTotalSeats">Tổng số ghế — phải > 0.</param>
        /// <param name="thedPricePerSeat">Giá mỗi ghế — phải > 0.</param>
        public Flight(int theiId, int theiAirlineId, string thesFlightCode,
                      string thesOrigin, string thesDestination,
                      DateTime theoDepartureTime, int theiDurationMinutes,
                      int theiTotalSeats, decimal thedPricePerSeat)
            : base(theiId)
        {
            ValidateOriginCode(thesOrigin, nameof(thesOrigin));
            ValidateOriginCode(thesDestination, nameof(thesDestination));

            if (thesOrigin.Equals(thesDestination, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Origin không được trùng với Destination.");

            if (theoDepartureTime <= DateTime.Now)
                throw new ArgumentException("DepartureTime phải là thời điểm trong tương lai.");

            if (theiDurationMinutes <= 0)
                throw new ArgumentException("DurationMinutes phải > 0.");

            if (theiTotalSeats <= 0)
                throw new ArgumentException("TotalSeats phải > 0.");

            if (thedPricePerSeat <= 0)
                throw new ArgumentException("PricePerSeat phải > 0.");

            myiAirlineId       = theiAirlineId;
            mysFlightCode      = thesFlightCode;
            mysOrigin          = thesOrigin;
            mysDestination     = thesDestination;
            myoDepartureTime   = theoDepartureTime;
            myiDurationMinutes = theiDurationMinutes;
            myiTotalSeats      = theiTotalSeats;
            mydPricePerSeat    = thedPricePerSeat;
        }

        // ─── Private Helpers ─────────────────────────────────────────────────

        /// <summary>
        /// Kiểm tra mã IATA sân bay phải đúng 3 chữ cái HOA.
        /// </summary>
        /// <param name="thesCode">Mã cần kiểm tra.</param>
        /// <param name="thesParamName">Tên tham số để hiển thị trong exception.</param>
        private static void ValidateOriginCode(string thesCode, string thesParamName)
        {
            if (string.IsNullOrWhiteSpace(thesCode) || thesCode.Length != 3
                || !thesCode.All(char.IsUpper))
                throw new ArgumentException(
                    $"{thesParamName} phải đúng 3 chữ cái HOA (ví dụ: 'HAN').",
                    thesParamName);
        }

        // ─── Public Properties ───────────────────────────────────────────────

        /// <summary>FK — ID hãng bay chủ quản (read-only).</summary>
        public int AirlineId => myiAirlineId;

        /// <summary>Mã chuyến bay được tạo tự động (read-only).</summary>
        public string FlightCode => mysFlightCode;

        /// <summary>Mã sân bay xuất phát (3 chữ cái HOA).</summary>
        public string Origin
        {
            get => mysOrigin;
            set
            {
                ValidateOriginCode(value, nameof(Origin));
                if (value.Equals(mysDestination, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Origin không được trùng Destination.");
                mysOrigin = value;
            }
        }

        /// <summary>Mã sân bay đích (3 chữ cái HOA, khác Origin).</summary>
        public string Destination
        {
            get => mysDestination;
            set
            {
                ValidateOriginCode(value, nameof(Destination));
                if (value.Equals(mysOrigin, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Destination không được trùng Origin.");
                mysDestination = value;
            }
        }

        /// <summary>Thời điểm khởi hành — phải là tương lai.</summary>
        public DateTime DepartureTime
        {
            get => myoDepartureTime;
            set
            {
                if (value <= DateTime.Now)
                    throw new ArgumentException("DepartureTime phải là thời điểm trong tương lai.");
                myoDepartureTime = value;
            }
        }

        /// <summary>Thời gian bay (phút) — phải > 0.</summary>
        public int DurationMinutes
        {
            get => myiDurationMinutes;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("DurationMinutes phải > 0.");
                myiDurationMinutes = value;
            }
        }

        /// <summary>Tổng số ghế — phải > 0.</summary>
        public int TotalSeats
        {
            get => myiTotalSeats;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("TotalSeats phải > 0.");
                myiTotalSeats = value;
            }
        }

        /// <summary>Giá mỗi ghế (base price) — phải > 0.</summary>
        public decimal PricePerSeat
        {
            get => mydPricePerSeat;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("PricePerSeat phải > 0.");
                mydPricePerSeat = value;
            }
        }

        // ─── SkyEntity Overrides ─────────────────────────────────────────────

        /// <summary>Loại thực thể — luôn trả về "Flight".</summary>
        public override string EntityType => "Flight";

        /// <summary>
        /// Trả về thông tin chi tiết của chuyến bay.
        /// </summary>
        /// <returns>Chuỗi mô tả chuyến bay.</returns>
        public override string GetInfo()
        {
            return $"[Flight] ID={Id} | Mã: {mysFlightCode} | {mysOrigin}→{mysDestination} " +
                   $"| Khởi hành: {myoDepartureTime:dd/MM/yyyy HH:mm} " +
                   $"| Thời gian: {myiDurationMinutes} phút " +
                   $"| Ghế: {myiTotalSeats} | Giá: {mydPricePerSeat:C}";
        }

        /// <summary>
        /// Tóm tắt ngắn gọn về chuyến bay.
        /// </summary>
        /// <returns>Chuỗi tóm tắt chuyến bay.</returns>
        public override string GetSummary()
        {
            return $"[Flight] {mysFlightCode}: {mysOrigin}→{mysDestination} " +
                   $"({myoDepartureTime:dd/MM/yyyy HH:mm}) — {mydPricePerSeat:C}/ghế";
        }
    }
}
