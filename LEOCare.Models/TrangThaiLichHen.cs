using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public static class TrangThaiLichHen
    {
        public const string ChoXacNhan = "Chờ xác nhận";
        public const string DaXacNhan = "Đã xác nhận";
        public const string HoanThanh = "Hoàn thành";
        public const string DaHuy = "Đã hủy";

        public static IReadOnlyList<string> TapHieuLuc { get; } = Array.AsReadOnly(new[] { ChoXacNhan, DaXacNhan });
        public static IReadOnlyList<string> TapKetThuc { get; } = Array.AsReadOnly(new[] { HoanThanh, DaHuy });
        public static IReadOnlyList<string> TatCa { get; } = Array.AsReadOnly(new[]
        {
            ChoXacNhan, DaXacNhan, HoanThanh, DaHuy
        });
    }
}
