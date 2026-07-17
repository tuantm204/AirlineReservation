using AirlineReservation.Manager;
using AirlineReservation.Models;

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
// Helper
// ─────────────────────────────────────────────────────────────────────────────
static void PrintHeader(string thesTitle)
{
    Console.WriteLine();
    Console.WriteLine($"  ┌─────────────────────────────────────────────────────┐");
    Console.WriteLine($"  │  {thesTitle,-51}│");
    Console.WriteLine($"  └─────────────────────────────────────────────────────┘");
}
