namespace AirlineReservation.Models
{
    /// <summary>
    /// Đại diện cho một hãng hàng không trong hệ thống SkyLink.
    /// Kế thừa từ <see cref="SkyEntity"/>.
    /// </summary>
    public class Airline : SkyEntity
    {
        // ─── Private Fields ──────────────────────────────────────────────────
        private string mysAirlineName;
        private string mysIATACode;
        private string mysCountry;
        private int myiFoundedYear;

        // ─── Constructor ─────────────────────────────────────────────────────

        /// <summary>
        /// Khởi tạo một hãng hàng không mới.
        /// </summary>
        /// <param name="theiId">ID tự tăng của hãng bay.</param>
        /// <param name="thesAirlineName">Tên hãng bay — phải unique toàn hệ thống.</param>
        /// <param name="thesIATACode">Mã IATA — đúng 2 chữ cái HOA (ví dụ: "VJ").</param>
        /// <param name="thesCountry">Quốc gia của hãng bay.</param>
        /// <param name="theiFoundedYear">Năm thành lập.</param>
        public Airline(int theiId, string thesAirlineName, string thesIATACode,
                       string thesCountry, int theiFoundedYear)
            : base(theiId)
        {
            if (string.IsNullOrWhiteSpace(thesAirlineName))
                throw new ArgumentException("AirlineName không được để trống.", nameof(thesAirlineName));

            if (string.IsNullOrWhiteSpace(thesIATACode) || thesIATACode.Length != 2
                || !thesIATACode.All(char.IsUpper))
                throw new ArgumentException("IATACode phải đúng 2 chữ cái HOA (ví dụ: 'VJ').", nameof(thesIATACode));

            if (string.IsNullOrWhiteSpace(thesCountry))
                throw new ArgumentException("Country không được để trống.", nameof(thesCountry));

            mysAirlineName  = thesAirlineName;
            mysIATACode     = thesIATACode;
            mysCountry      = thesCountry;
            myiFoundedYear  = theiFoundedYear;
        }

        // ─── Public Properties ───────────────────────────────────────────────

        /// <summary>Tên hãng bay (unique toàn hệ thống).</summary>
        public string AirlineName
        {
            get => mysAirlineName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("AirlineName không được để trống.");
                mysAirlineName = value;
            }
        }

        /// <summary>Mã IATA 2 chữ cái HOA (unique toàn hệ thống).</summary>
        public string IATACode => mysIATACode;

        /// <summary>Quốc gia của hãng bay.</summary>
        public string Country
        {
            get => mysCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Country không được để trống.");
                mysCountry = value;
            }
        }

        /// <summary>Năm thành lập hãng bay.</summary>
        public int FoundedYear
        {
            get => myiFoundedYear;
            set => myiFoundedYear = value;
        }

        // ─── SkyEntity Overrides ─────────────────────────────────────────────

        /// <summary>Loại thực thể — luôn trả về "Airline".</summary>
        public override string EntityType => "Airline";

        /// <summary>
        /// Trả về thông tin chi tiết của hãng bay.
        /// </summary>
        /// <returns>Chuỗi mô tả hãng bay.</returns>
        public override string GetInfo()
        {
            return $"[Airline] ID={Id} | Tên: {mysAirlineName} | IATA: {mysIATACode} " +
                   $"| Quốc gia: {mysCountry} | Thành lập: {myiFoundedYear}";
        }

        /// <summary>
        /// Tóm tắt ngắn gọn về hãng bay.
        /// </summary>
        /// <returns>Chuỗi tóm tắt hãng bay.</returns>
        public override string GetSummary()
        {
            return $"[Airline] {mysAirlineName} ({mysIATACode}) — ID={Id}";
        }
    }
}
