using QLTH_DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLTH_BUS
{
    public class TTService
    {
        public List<TrangThai> GetAll()
        {
            Model1 context = new Model1();
            return context.TrangThais.ToList();
        }
        public string GetTenTTByMaTT(string maTT)
        {
            if (string.IsNullOrEmpty(maTT) || !int.TryParse(maTT, out int maTTInt))
            {
                return "Không xác định";
            }

            using (Model1 context = new Model1())
            {
                var trangThai = context.TrangThais.FirstOrDefault(tt => tt.MaTT == maTTInt);

                if (trangThai != null)
                {
                    return trangThai.TenTT;
                }
                return "Trạng thái cũ"; 
            }
        }
    }
}
