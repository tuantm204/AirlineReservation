namespace AirlineReservation.Models
{
    /// <summary>
    /// Trạng thái của một booking trong hệ thống SkyLink.
    /// </summary>
    public enum BookingStatus
    {
        /// <summary>Đã xác nhận — ghế được giữ chắc.</summary>
        Confirmed,

        /// <summary>Đang chờ xử lý — chưa thanh toán hoặc chưa xác nhận.</summary>
        Pending,

        /// <summary>Đã huỷ — ghế được giải phóng.</summary>
        Cancelled
    }
}
