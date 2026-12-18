using System.Threading.Tasks;
using LEOCare.DAL;

namespace LEOCare.BLL
{
    public static class KetNoiBLL
    {
        public static Task<bool> KiemTraKetNoiAsync()
        {
            return KetNoi.KiemTraKetNoiAsync();
        }
    }
}
