using QLTH_DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLTH_BUS
{
    public class DPService
    {
        public List<DiaPhuong> GetAll()
        {
            Model1 context = new Model1();
            return context.DiaPhuongs.ToList();
        }
        public DiaPhuong FindById(string studentId)
        {
            Model1 context = new Model1();
            return context.DiaPhuongs.FirstOrDefault(p => p.MaDP == studentId);
        }
        public void InsertUpdate(DiaPhuong d)
        {
            Model1 context = new Model1();
            context.DiaPhuongs.Add(d);
            context.SaveChanges();
        }
        public DiaPhuong GetDiaPhuongById(string maDP)
        {
            using (Model1 context = new Model1())
            {
                return context.DiaPhuongs.FirstOrDefault(d => d.MaDP == maDP);
            }
        }
        public void Add(DiaPhuong diaPhuong) 
        {
            using (Model1 context = new Model1())
            {

                context.DiaPhuongs.Add(diaPhuong);
                context.SaveChanges();
            }
        }
        public void Update(DiaPhuong diaPhuong)
        {
            using (Model1 context = new Model1())
            {
                context.DiaPhuongs.Attach(diaPhuong);

                context.Entry(diaPhuong).State = EntityState.Modified;

                context.SaveChanges();
            }
        }
    }
}
