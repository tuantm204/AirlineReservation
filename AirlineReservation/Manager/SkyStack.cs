// ══════════════════════════════════════════════════════════════════════════════
//  // Part C: Đề tài cấu trúc dữ liệu tự định nghĩa - Custom Generic Stack Array-Based (Q7)
// ══════════════════════════════════════════════════════════════════════════════
using System;

namespace AirlineReservation.Manager
{
    /// <summary>
    /// // Part C: Cấu trúc lưu trữ dạng ngăn xếp tự phát triển không sử dụng thư viện hệ thống.
    /// </summary>
    public class SkyStack<T>
    {
        private T[] myoData;
        private int myiCount;

        public SkyStack()
        {
            myoData = new T[8]; // Sức chứa ban đầu là 8 đơn vị dữ liệu theo yêu cầu đề bài
            myiCount = 0;
        }

        public void Push(T theoItem)
        {
            if (myiCount == myoData.Length)
            {
                // Nhân đôi kích thước mảng động khi vượt ngưỡng sức chứa
                T[] aoNewData = new T[myoData.Length * 2];
                Array.Copy(myoData, aoNewData, myoData.Length);
                myoData = aoNewData;
            }
            myoData[myiCount] = theoItem;
            myiCount++;
        }

        public T Pop()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Không thể lấy phần tử do cấu trúc Stack hiện tại đang rỗng.");

            myiCount--;
            T aoItem = myoData[myiCount];
            myoData[myiCount] = default(T)!; // Giải phóng vùng nhớ tránh lỗi rò rỉ (Memory Leak)
            return aoItem;
        }

        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Không thể đọc phần tử đỉnh do cấu trúc Stack hiện tại đang rỗng.");

            return myoData[myiCount - 1];
        }

        public bool IsEmpty()
        {
            return myiCount == 0;
        }

        public int Size()
        {
            return myiCount;
        }
    }
}