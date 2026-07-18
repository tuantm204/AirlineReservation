// ══════════════════════════════════════════════════════════════════════════════
//  // Part C: Các thuật toán sắp xếp và tìm kiếm nhị phân tự định nghĩa (Q8)
// ══════════════════════════════════════════════════════════════════════════════
using System;
using AirlineReservation.Models;

namespace AirlineReservation.Manager
{
    public static class FlightAlgorithms
    {
        /// <summary>
        /// Sắp xếp nổi bọt (Bubble Sort) danh sách chuyến bay theo Giá vé tăng dần.
        /// </summary>
        public static void BubbleSortFlightsByPrice(Flight[] aoData)
        {
            int aiN = aoData.Length;
            for (int aiI = 0; aiI < aiN - 1; aiI++)
            {
                for (int aiJ = 0; aiJ < aiN - aiI - 1; aiJ++)
                {
                    if (aoData[aiJ].PricePerSeat > aoData[aiJ + 1].PricePerSeat)
                    {
                        // Hoán vị thực thể
                        Flight aoTemp = aoData[aiJ];
                        aoData[aiJ] = aoData[aiJ + 1];
                        aoData[aiJ + 1] = aoTemp;
                    }
                }
            }
        }

        /// <summary>
        /// Sắp xếp trộn (Merge Sort) danh sách chuyến bay theo Mã chuyến bay (FlightCode) từ điển alpha-beta.
        /// </summary>
        public static void MergeSortFlightsByCode(Flight[] aoData, int theiLeft, int theiRight)
        {
            if (theiLeft < theiRight)
            {
                int aiMid = theiLeft + (theiRight - theiLeft) / 2;

                // Chia để trị
                MergeSortFlightsByCode(aoData, theiLeft, aiMid);
                MergeSortFlightsByCode(aoData, aiMid + 1, theiRight);

                // Trộn kết quả
                Merge(aoData, theiLeft, aiMid, theiRight);
            }
        }

        private static void Merge(Flight[] aoData, int theiLeft, int theiMid, int theiRight)
        {
            int aiN1 = theiMid - theiLeft + 1;
            int aiN2 = theiRight - theiMid;

            Flight[] aoL = new Flight[aiN1];
            Flight[] aoR = new Flight[aiN2];

            for (int aiI = 0; aiI < aiN1; ++aiI)
                aoL[aiI] = aoData[theiLeft + aiI];
            for (int aiJ = 0; aiJ < aiN2; ++aiJ)
                aoR[aiJ] = aoData[theiMid + 1 + aiJ];

            int aiIdxI = 0, aiIdxJ = 0;
            int aiK = theiLeft;

            while (aiIdxI < aiN1 && aiIdxJ < aiN2)
            {
                if (string.Compare(aoL[aiIdxI].FlightCode, aoR[aiIdxJ].FlightCode, StringComparison.OrdinalIgnoreCase) <= 0)
                {
                    aoData[aiK] = aoL[aiIdxI];
                    aiIdxI++;
                }
                else
                {
                    aoData[aiK] = aoR[aiIdxJ];
                    aiIdxJ++;
                }
                aiK++;
            }

            while (aiIdxI < aiN1)
            {
                aoData[aiK] = aoL[aiIdxI];
                aiIdxI++;
                aiK++;
            }

            while (aiIdxJ < aiN2)
            {
                aoData[aiK] = aoR[aiIdxJ];
                aiIdxJ++;
                aiK++;
            }
        }

        /// <summary>
        /// Tìm kiếm nhị phân (Binary Search) tìm chuyến bay theo Mã FlightCode (Yêu cầu mảng đã được sort trước).
        /// </summary>
        /// <returns>Chỉ mục index trong mảng nếu tìm thấy; ngược lại trả về -1</returns>
        public static int BinarySearchFlightByCode(Flight[] aoData, string thesTargetCode)
        {
            int theiLeft = 0;
            int theiRight = aoData.Length - 1;

            while (theiLeft <= theiRight)
            {
                int aiMid = theiLeft + (theiRight - theiLeft) / 2;
                int aiRes = string.Compare(aoData[aiMid].FlightCode, thesTargetCode, StringComparison.OrdinalIgnoreCase);

                if (aiRes == 0)
                    return aiMid; // Tìm thấy mục tiêu

                if (aiRes < 0)
                    theiLeft = aiMid + 1;
                else
                    theiRight = aiMid - 1;
            }

            return -1; // Không tìm thấy
        }
    }
}