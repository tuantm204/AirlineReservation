using AirlineReservation.Manager;
using AirlineReservation.Models;
using AirlineReservation.Reports;

// ══════════════════════════════════════════════════════════════════════════════
//  SkyLink Airways — Demo Main (Câu 1–4 PART A)
// ══════════════════════════════════════════════════════════════════════════════

Console.OutputEncoding = System.Text.Encoding.UTF8;

var aoManager = new SkyLinkManager();

// ─────────────────────────────────────────────────────────────────────────────
// DEMO: Q1 + Q2 — Thêm Airlines, Flights, Bookings
// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("BƯỚC 1 — THÊM 3 HÃNG BAY");

Airline aoVietJet  = aoManager.AddAirline("VietJet Air",     "VJ", "Việt Nam", 2007);
Airline aoBamboo   = aoManager.AddAirline("Bamboo Airways",  "QH", "Việt Nam", 2017);
Airline aoVietnam  = aoManager.AddAirline("Vietnam Airlines","VN", "Việt Nam", 1956);

// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("BƯỚC 2 — THÊM 6 CHUYẾN BAY (≥2/hãng)");

DateTime adBase = DateTime.Now.AddDays(5);

// VietJet: 2 chuyến
Flight aoF1 = aoManager.AddFlight(aoVietJet.Id, "HAN", "SGN", adBase.AddHours(1),  120, 180, 1_200_000m);
Flight aoF2 = aoManager.AddFlight(aoVietJet.Id, "HAN", "DAD", adBase.AddHours(3),  75,  150,   850_000m);

// Bamboo: 2 chuyến
Flight aoF3 = aoManager.AddFlight(aoBamboo.Id,  "SGN", "HAN", adBase.AddHours(2),  120, 160, 1_100_000m);
Flight aoF4 = aoManager.AddFlight(aoBamboo.Id,  "SGN", "PQC", adBase.AddHours(5),  60,  140,   700_000m);

// Vietnam Airlines: 2 chuyến (1 thường + 1 business)
Flight aoF5 = aoManager.AddFlight(aoVietnam.Id, "HAN", "PQC", adBase.AddHours(4),  90,  200, 1_500_000m);
BusinessFlight aoF6 = aoManager.AddBusinessFlight(
    aoVietnam.Id, "SGN", "HAN", adBase.AddHours(6),
    120, 30, 3_000_000m,
    thebLoungeAccess: true, thebMealIncluded: true, thedPremiumSurcharge: 500_000m);

// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("BƯỚC 3 — THÊM 12 BOOKINGS (kết hợp nhiều trạng thái)");

aoManager.AddBooking(aoF1.Id, "Nguyễn Văn An",    "P001", "1A",  BookingStatus.Confirmed);
aoManager.AddBooking(aoF1.Id, "Trần Thị Bình",    "P002", "1B",  BookingStatus.Confirmed);
aoManager.AddBooking(aoF1.Id, "Lê Quốc Cường",    "P003", "2A",  BookingStatus.Pending);
aoManager.AddBooking(aoF2.Id, "Phạm Thị Dung",    "P004", "3A",  BookingStatus.Confirmed);
aoManager.AddBooking(aoF2.Id, "Hoàng Minh Đức",   "P005", "3B",  BookingStatus.Cancelled);
aoManager.AddBooking(aoF3.Id, "Vũ Thị Em",        "P006", "5A",  BookingStatus.Confirmed);
aoManager.AddBooking(aoF3.Id, "Đặng Văn Phúc",    "P007", "5B",  BookingStatus.Confirmed);
aoManager.AddBooking(aoF4.Id, "Bùi Thị Giang",    "P008", "7C",  BookingStatus.Pending);
aoManager.AddBooking(aoF4.Id, "Ngô Văn Hải",      "P009", "7D",  BookingStatus.Confirmed);
aoManager.AddBooking(aoF5.Id, "Đinh Thị Lan",     "P010", "10A", BookingStatus.Confirmed);
aoManager.AddBooking(aoF5.Id, "Trịnh Văn Mạnh",   "P011", "10B", BookingStatus.Confirmed);
aoManager.AddBooking(aoF6.Id, "Cao Thị Ngọc",     "P012", "1A",  BookingStatus.Confirmed);

// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("BƯỚC 4 — DEMO BẮT EXCEPTION: Trùng AirlineName");
try
{
    aoManager.AddAirline("VietJet Air", "VZ", "Việt Nam", 2020);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  ❌ Exception bắt được: {ex.Message}");
}

// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("BƯỚC 5 — DEMO BẮT EXCEPTION: Trùng IATACode");
try
{
    aoManager.AddAirline("Air Test", "VJ", "Việt Nam", 2020);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  ❌ Exception bắt được: {ex.Message}");
}

// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("BƯỚC 6 — DEMO BẮT EXCEPTION: Trùng PassportNumber");
try
{
    aoManager.AddBooking(aoF1.Id, "Người Khác", "P001", "9Z", BookingStatus.Pending);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  ❌ Exception bắt được: {ex.Message}");
}

// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("BƯỚC 7 — DEMO BẮT EXCEPTION: Hết chỗ (Full Flight)");

// Tạo chuyến bay chỉ có 2 ghế để demo hết chỗ
Flight aoSmallFlight = aoManager.AddFlight(aoVietJet.Id, "DAD", "SGN", adBase.AddHours(10), 60, 2, 500_000m);
aoManager.AddBooking(aoSmallFlight.Id, "Test Khách 1", "P100", "A1", BookingStatus.Confirmed);
aoManager.AddBooking(aoSmallFlight.Id, "Test Khách 2", "P101", "A2", BookingStatus.Confirmed);
try
{
    aoManager.AddBooking(aoSmallFlight.Id, "Test Khách 3", "P102", "A3", BookingStatus.Confirmed);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  ❌ Exception bắt được: {ex.Message}");
}

// ─────────────────────────────────────────────────────────────────────────────
// DEMO: Q3 — Polymorphism với SkyEntity
// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("BƯỚC 8 — DEMO Q3: Polymorphism — List<SkyEntity>.GetInfo()");

List<SkyEntity> aoAllEntities = new List<SkyEntity>();
aoAllEntities.AddRange(aoManager.Airlines);
aoAllEntities.AddRange(aoManager.Flights);
aoAllEntities.AddRange(aoManager.Bookings.Take(3)); // lấy 3 booking đầu

Console.WriteLine($"\n  Tổng thực thể: {aoAllEntities.Count}");
Console.WriteLine($"  {"EntityType",-16} | Info");
Console.WriteLine($"  {new string('-', 90)}");

foreach (SkyEntity aoEntity in aoAllEntities)
{
    string asInfo = aoEntity.GetInfo();
    // Rút gọn nếu quá dài
    if (asInfo.Length > 95) asInfo = asInfo[..92] + "...";
    Console.WriteLine($"  {aoEntity.EntityType,-16} | {asInfo}");
}

// ─────────────────────────────────────────────────────────────────────────────
// DEMO: Q4 — FlightCode collision
// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("BƯỚC 9 — DEMO Q4: FlightCode tự sinh — Collision Handling");

Console.WriteLine("  Thêm 2 chuyến bay cùng VietJet (VJ) từ HAN:");
Flight aoColFlight1 = aoManager.AddFlight(aoVietJet.Id, "HAN", "SGN",
    adBase.AddDays(10), 120, 100, 900_000m);
Flight aoColFlight2 = aoManager.AddFlight(aoVietJet.Id, "HAN", "SGN",
    adBase.AddDays(11), 120, 100, 950_000m);

Console.WriteLine($"\n  → Chuyến 1 FlightCode: {aoColFlight1.FlightCode}");
Console.WriteLine($"  → Chuyến 2 FlightCode: {aoColFlight2.FlightCode}  ← Hậu tố được thêm tự động!");

// ─────────────────────────────────────────────────────────────────────────────
// SUMMARY
// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("TỔNG KẾT HỆ THỐNG");
Console.WriteLine($"  Hãng bay   : {aoManager.Airlines.Count}");
Console.WriteLine($"  Chuyến bay : {aoManager.Flights.Count}");
Console.WriteLine($"  Bookings   : {aoManager.Bookings.Count}");
Console.WriteLine($"    - Confirmed : {aoManager.Bookings.Count(b => b.Status == BookingStatus.Confirmed)}");
Console.WriteLine($"    - Pending   : {aoManager.Bookings.Count(b => b.Status == BookingStatus.Pending)}");
Console.WriteLine($"    - Cancelled : {aoManager.Bookings.Count(b => b.Status == BookingStatus.Cancelled)}");

Console.WriteLine("\n  ══════════════════════════════════════════");
Console.WriteLine("  ✅  PART A (Q1–Q4) hoàn thành thành công!");
Console.WriteLine("  ══════════════════════════════════════════\n");

// ─────────────────────────────────────────────────────────────────────────────
// DEMO: PHẦN B — Q5 & Q6 (LINQ)
// ─────────────────────────────────────────────────────────────────────────────

// Bổ sung dữ liệu để minh họa Q5.4 (đặt nhiều chuyến) và Q6.4 (hủy toàn bộ booking)
aoManager.AddBooking(aoF3.Id, "Nguyễn Văn An", "P001", "6C",  BookingStatus.Confirmed);
aoManager.AddBooking(aoF4.Id, "Lý Thị Oanh",   "P103", "8A",  BookingStatus.Cancelled);
aoManager.AddBooking(aoF5.Id, "Lý Thị Oanh",   "P103", "11A", BookingStatus.Cancelled);

PrintHeader("PHẦN B — Q5: 5 TRUY VẤN LINQ CƠ BẢN");

Console.WriteLine($"\n  Q5.1 — Booking Confirmed của chuyến {aoF1.FlightCode}:");
foreach (BookingSummaryDto aoRow in aoManager.GetConfirmedBookingsByFlight(aoF1.Id))
    Console.WriteLine($"    Ghế {aoRow.SeatNumber,-4} | {aoRow.PassengerName,-18} | {aoRow.PassportNumber} | Phí: {aoRow.BookingFee:C}");

try
{
    aoManager.GetConfirmedBookingsByFlight(9999);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"    ❌ Exception bắt được (FlightId không tồn tại): {ex.Message}");
}

Console.WriteLine($"\n  Q5.2 — Top 5 chuyến bay đắt nhất còn chỗ trống:");
foreach (ExpensiveFlightDto aoRow in aoManager.GetTop5MostExpensiveAvailableFlights())
    Console.WriteLine($"    {aoRow.FlightCode,-10} | {aoRow.AirlineName,-16} | {aoRow.Origin}→{aoRow.Destination} | {aoRow.PricePerSeat,12:C} | Còn {aoRow.AvailableSeats} ghế");

Console.WriteLine($"\n  Q5.3 — Báo cáo doanh thu theo hãng:");
foreach (AirlineRevenueDto aoRow in aoManager.GetAirlineRevenueReport())
    Console.WriteLine($"    {aoRow.AirlineName,-16} | Chuyến: {aoRow.TotalFlights} | Booking: {aoRow.TotalBookings} (Confirmed: {aoRow.ConfirmedBookings}) | Doanh thu: {aoRow.TotalRevenue:C}");

Console.WriteLine($"\n  Q5.4 — Hành khách đặt nhiều hơn 1 chuyến bay:");
foreach (FrequentPassengerDto aoRow in aoManager.GetPassengersWithMultipleBookings())
    Console.WriteLine($"    {aoRow.PassengerName,-18} | {aoRow.PassportNumber} | Số chuyến: {aoRow.FlightCount}");

Console.WriteLine($"\n  Q5.5 — Lịch trình bay tuyến HAN→SGN:");
foreach (RouteScheduleDto aoRow in aoManager.GetFlightScheduleByRoute("HAN", "SGN"))
    Console.WriteLine($"    {aoRow.FlightCode,-10} | {aoRow.DepartureTime:dd/MM/yyyy HH:mm} | {aoRow.DurationMinutes} phút | {aoRow.PricePerSeat,12:C} | Còn {aoRow.AvailableSeats} ghế");

try
{
    aoManager.GetFlightScheduleByRoute("han", "SGN");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"    ❌ Exception bắt được (sai định dạng Origin): {ex.Message}");
}

PrintHeader("PHẦN B — Q6: 4 KỸ THUẬT TỔNG HỢP NÂNG CAO");

BusiestDayDto? aoBusiestDay = aoManager.GetBusiestDayOfWeek();
Console.WriteLine($"\n  Q6.1 — Ngày bận rộn nhất: " +
    (aoBusiestDay is null ? "không có dữ liệu" : $"{aoBusiestDay.DayName} ({aoBusiestDay.DepartureCount} chuyến khởi hành)"));

Console.WriteLine($"\n  Q6.2 — Load factor trung bình theo hãng:");
foreach (AirlineLoadFactorDto aoRow in aoManager.GetAverageLoadFactorByAirline())
    Console.WriteLine($"    {aoRow.AirlineName,-16} | {aoRow.AvgLoadFactor}%");

Console.WriteLine($"\n  Q6.3 — Thống kê theo tuyến bay:");
foreach (RouteStatsDto aoRow in aoManager.GetRouteStatistics())
    Console.WriteLine($"    {aoRow.Route,-10} | Số chuyến: {aoRow.FlightCount} | Giá: {aoRow.MinPrice:C} - {aoRow.MaxPrice:C} | TB: {aoRow.AvgPrice:C}");

Console.WriteLine($"\n  Q6.4 — Hành khách đã hủy toàn bộ booking:");
foreach (CancelledPassengerDto aoRow in aoManager.GetPassengersWhoCancelledAll())
    Console.WriteLine($"    {aoRow.PassengerName,-18} | {aoRow.PassportNumber} | Số booking đã hủy: {aoRow.CancelledCount}");

Console.WriteLine("\n  ══════════════════════════════════════════");
Console.WriteLine("  ✅  PHẦN B (Q5–Q6) hoàn thành thành công!");
Console.WriteLine("  ══════════════════════════════════════════\n");

// ─────────────────────────────────────────────────────────────────────────────
// DEMO: PHẦN C — Q7 & Q8 (CẤU TRÚC DỮ LIỆU & THUẬT TOÁN)
// ─────────────────────────────────────────────────────────────────────────────
PrintHeader("PHẦN C — Q7: TÍNH NĂNG HOÀN TÁC (UNDO) VỚI SKYSTACK");

Console.WriteLine($"\n  Số lượng booking hiện tại của hệ thống: {aoManager.Bookings.Count}");

// Demo Undo Thêm mới
Console.WriteLine("\n  👉 Thao tác 1: Thêm booking mới cho hành khách Lê Văn C...");
Booking aoB_DemoC = aoManager.AddBooking(aoF1.Id, "Lê Văn C", "P9999", "18C", BookingStatus.Confirmed);
Console.WriteLine($"  Số lượng booking sau khi thêm: {aoManager.Bookings.Count}");

Console.WriteLine("\n  👉 Thao tác 2: Thực hiện lệnh Hoàn tác (Undo) gần nhất...");
aoManager.UndoLastBookingAction();
Console.WriteLine($"  Số lượng booking sau khi Undo: {aoManager.Bookings.Count}");

// Demo Undo Huỷ bỏ (Lấy một booking đã có, vd: P001 của Nguyễn Văn An)
Booking aoTargetBooking = aoManager.Bookings.First(b => b.PassportNumber == "P001");
Console.WriteLine($"\n  👉 Thao tác 3: Tiến hành HUỶ booking mang mã số ID = {aoTargetBooking.Id} (Khách: {aoTargetBooking.PassengerName})...");
aoManager.CancelBooking(aoTargetBooking.Id);
Console.WriteLine($"  Trạng thái hiện tại của Booking ID={aoTargetBooking.Id}: {aoTargetBooking.Status}");

Console.WriteLine("\n  👉 Thao tác 4: Thực hiện lệnh Hoàn tác (Undo) gần nhất...");
aoManager.UndoLastBookingAction();
Console.WriteLine($"  Trạng thái sau khi phục hồi của Booking ID={aoTargetBooking.Id}: {aoTargetBooking.Status}");

PrintHeader("PHẦN C — Q8: THUẬT TOÁN SẮP XẾP & TÌM KIẾM");

// Sao chép danh sách Flights nội bộ ra mảng để xử lý thuật toán độc lập
Flight[] aoFlightArray = new Flight[aoManager.Flights.Count];
for (int aiI = 0; aiI < aoManager.Flights.Count; aiI++)
{
    aoFlightArray[aiI] = aoManager.Flights[aiI];
}

// Q8.1 Bubble Sort
Console.WriteLine("\n  👉 Thực thi thuật toán Bubble Sort (Sắp xếp chuyến bay theo Giá vé tăng dần):");
FlightAlgorithms.BubbleSortFlightsByPrice(aoFlightArray);
foreach (var aoF in aoFlightArray)
{
    Console.WriteLine($"    Mã: {aoF.FlightCode,-8} | Từ: {aoF.Origin} -> Đến: {aoF.Destination} | Giá: {aoF.PricePerSeat:C}");
}

// Q8.2 Merge Sort
Console.WriteLine("\n  👉 Thực thi thuật toán Merge Sort (Sắp xếp chuyến bay theo Mã FlightCode Alpha-beta):");
FlightAlgorithms.MergeSortFlightsByCode(aoFlightArray, 0, aoFlightArray.Length - 1);
foreach (var aoF in aoFlightArray)
{
    Console.WriteLine($"    Mã: {aoF.FlightCode,-8} | Từ: {aoF.Origin} -> Đến: {aoF.Destination} | Giá: {aoF.PricePerSeat:C}");
}

// Q8.3 Binary Search
string asSearchTarget = aoF4.FlightCode; // Dùng chuyến aoF4 làm mục tiêu
Console.WriteLine($"\n  👉 Thực thi thuật toán Binary Search (Tìm kiếm mã chuyến bay '{asSearchTarget}'):");
int aiFoundIndex = FlightAlgorithms.BinarySearchFlightByCode(aoFlightArray, asSearchTarget);
if (aiFoundIndex != -1)
{
    Console.WriteLine($"    🎉 Đã tìm thấy! Chuyến bay nằm tại Index = {aiFoundIndex} trong mảng.");
    Console.WriteLine($"    Chi tiết: {aoFlightArray[aiFoundIndex].GetSummary()}");
}
else
{
    Console.WriteLine($"    ❌ Không tồn tại mã chuyến bay {asSearchTarget} trong hệ thống.");
}

Console.WriteLine("\n  ══════════════════════════════════════════");
Console.WriteLine("  ✅  PART C (Q7–Q8) hoàn thành thành công!");
Console.WriteLine("  ══════════════════════════════════════════\n");

Console.WriteLine("🔹 Hệ thống chạy thử nghiệm hoàn tất toàn bộ.");
Console.WriteLine("🔹 Nhấn phím bất kỳ để thoát chương trình...");
Console.ReadKey();

// ─────────────────────────────────────────────────────────────────────────────
// Helper
// ─────────────────────────────────────────────────────────────────────────────
static void PrintHeader(string thesTitle)
{
    Console.WriteLine();
    Console.WriteLine($"  ┌─────────────────────────────────────────────────────┐");
    Console.WriteLine($"  │  {thesTitle,-51}│");
    Console.WriteLine($"  └─────────────────────────────────────────────────────┘");
}