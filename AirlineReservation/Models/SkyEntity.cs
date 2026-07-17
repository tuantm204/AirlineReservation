namespace AirlineReservation.Models
{
    /// <summary>
    /// Lớp trừu tượng gốc đại diện cho mọi thực thể trong hệ thống SkyLink.
    /// Tất cả entity (Airline, Flight, Booking) đều kế thừa từ lớp này.
    /// </summary>
    public abstract class SkyEntity
    {
        // ─── Private Fields ──────────────────────────────────────────────────
        private int myiId;

        // ─── Constructor ─────────────────────────────────────────────────────

        /// <summary>
        /// Khởi tạo SkyEntity với ID được chỉ định.
        /// </summary>
        /// <param name="theiId">ID của thực thể.</param>
        protected SkyEntity(int theiId)
        {
            myiId = theiId;
        }

        // ─── Public Properties ───────────────────────────────────────────────

        /// <summary>
        /// ID định danh duy nhất của thực thể (read-only).
        /// </summary>
        public int Id => myiId;

        /// <summary>
        /// Loại thực thể (ví dụ: "Airline", "Flight", "Booking").
        /// Mỗi lớp con phải tự định nghĩa giá trị này.
        /// </summary>
        public abstract string EntityType { get; }

        // ─── Abstract & Virtual Methods ──────────────────────────────────────

        /// <summary>
        /// Trả về thông tin chi tiết của thực thể dưới dạng chuỗi.
        /// Mỗi lớp con phải override phương thức này.
        /// </summary>
        /// <returns>Chuỗi mô tả chi tiết thực thể.</returns>
        public abstract string GetInfo();

        /// <summary>
        /// Trả về tóm tắt ngắn gọn của thực thể.
        /// Mặc định hiển thị EntityType và Id, có thể được override.
        /// </summary>
        /// <returns>Chuỗi tóm tắt thực thể.</returns>
        public virtual string GetSummary()
        {
            return $"[{EntityType}] ID={myiId}";
        }
    }
}
