using System.Collections.Generic;

namespace QLThiTracNghiem.DTO
{
    public class CauHoiThiModel
    {
        public int MaCauHoi { get; set; }
        public string NoiDung { get; set; }
        public List<DapAnModel> DanhSachDapAn { get; set; } = new List<DapAnModel>();

        // Lưu mã các phương án thí sinh chọn
        public List<int> MaDapAnDaChon { get; set; } = new List<int>();
    }
}
