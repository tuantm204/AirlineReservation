namespace AirlineReservation.Models
{
    /// <summary>
    /// Đại diện cho chuyến bay hạng thương gia (Business Class) trong hệ thống SkyLink.
    /// Kế thừa từ <see cref="Flight"/> và bổ sung các tiện ích hạng thương gia.
    /// </summary>
    public class BusinessFlight : Flight
    {
        // ─── Private Fields ──────────────────────────────────────────────────
        private bool    mybLoungeAccess;
        private bool    mybMealIncluded;
        private decimal mydPremiumSurcharge;

        // ─── Constructor ─────────────────────────────────────────────────────

        /// <summary>
        /// Khởi tạo chuyến bay hạng thương gia.
        /// </summary>
        /// <param name="theiId">ID tự tăng.</param>
        /// <param name="theiAirlineId">FK — ID hãng bay (read-only).</param>
        /// <param name="thesFlightCode">Mã chuyến bay (read-only, tự sinh).</param>
        /// <param name="thesOrigin">Mã sân bay xuất phát (3 chữ HOA).</param>
        /// <param name="thesDestination">Mã sân bay đích (3 chữ HOA, khác Origin).</param>
        /// <param name="theoDepartureTime">Giờ khởi hành (phải là tương lai).</param>
        /// <param name="theiDurationMinutes">Thời gian bay (phút, > 0).</param>
        /// <param name="theiTotalSeats">Tổng số ghế (> 0).</param>
        /// <param name="thedPricePerSeat">Giá mỗi ghế (> 0).</param>
        /// <param name="thebLoungeAccess">Có phòng chờ VIP không.</param>
        /// <param name="thebMealIncluded">Có bữa ăn không.</param>
        /// <param name="thedPremiumSurcharge">Phụ phí hạng thương gia (>= 0).</param>
        public BusinessFlight(int theiId, int theiAirlineId, string thesFlightCode,
                               string thesOrigin, string thesDestination,
                               DateTime theoDepartureTime, int theiDurationMinutes,
                               int theiTotalSeats, decimal thedPricePerSeat,
                               bool thebLoungeAccess, bool thebMealIncluded,
                               decimal thedPremiumSurcharge)
            : base(theiId, theiAirlineId, thesFlightCode, thesOrigin, thesDestination,
                   theoDepartureTime, theiDurationMinutes, theiTotalSeats, thedPricePerSeat)
        {
            if (thedPremiumSurcharge < 0)
                throw new ArgumentException("PremiumSurcharge phải >= 0.");

            mybLoungeAccess     = thebLoungeAccess;
            mybMealIncluded     = thebMealIncluded;
            mydPremiumSurcharge = thedPremiumSurcharge;
        }

        // ─── Public Properties ───────────────────────────────────────────────

        /// <summary>Hành khách có được sử dụng phòng chờ VIP (Lounge) không.</summary>
        public bool LoungeAccess
        {
            get => mybLoungeAccess;
            set => mybLoungeAccess = value;
        }

        /// <summary>Chuyến bay có bao gồm bữa ăn không.</summary>
        public bool MealIncluded
        {
            get => mybMealIncluded;
            set => mybMealIncluded = value;
        }

        /// <summary>Phụ phí hạng thương gia (cộng thêm vào PricePerSeat) — phải >= 0.</summary>
        public decimal PremiumSurcharge
        {
            get => mydPremiumSurcharge;
            set
            {
                if (value < 0)
                    throw new ArgumentException("PremiumSurcharge phải >= 0.");
                mydPremiumSurcharge = value;
            }
        }

        /// <summary>Tổng giá thực tế = PricePerSeat + PremiumSurcharge.</summary>
        public decimal TotalPrice => PricePerSeat + mydPremiumSurcharge;

        // ─── SkyEntity Overrides ─────────────────────────────────────────────

        /// <summary>Loại thực thể — trả về "BusinessFlight".</summary>
        public override string EntityType => "BusinessFlight";

        /// <summary>
        /// Trả về thông tin chi tiết của chuyến bay hạng thương gia,
        /// gồm thông tin từ lớp cha + chi tiết business class.
        /// </summary>
        /// <returns>Chuỗi mô tả chi tiết BusinessFlight.</returns>
        public override string GetInfo()
        {
            string asBaseInfo = base.GetInfo();
            return $"{asBaseInfo} " +
                   $"| [Business] Phòng VIP: {(mybLoungeAccess ? "Có" : "Không")} " +
                   $"| Bữa ăn: {(mybMealIncluded ? "Có" : "Không")} " +
                   $"| Phụ phí: {mydPremiumSurcharge:C} " +
                   $"| Tổng giá: {TotalPrice:C}";
        }

        /// <summary>
        /// Tóm tắt ngắn gọn về chuyến bay hạng thương gia.
        /// </summary>
        /// <returns>Chuỗi tóm tắt BusinessFlight.</returns>
        public override string GetSummary()
        {
            return $"[BusinessFlight] {FlightCode}: {Origin}→{Destination} " +
                   $"({DepartureTime:dd/MM/yyyy HH:mm}) — Tổng giá: {TotalPrice:C}/ghế";
        }
    }
}
