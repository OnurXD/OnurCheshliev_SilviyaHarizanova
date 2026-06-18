using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HydroMap.Data.Models;
using HydroMap.Data;

namespace HydroMap.Controllers
{
    public class DamController
    {
        private MyContext context;
        public DamController(MyContext _context)
        {
            context = _context;
        }

        public List<Dam> GetAll()
        {
            return context.Dams.ToList();
        }
        public Dam GetById(int id)
        {
            return context.Dams.Find(id);
        }
        public void Add(Dam dam)
        {
            context.Dams.Add(dam);
            context.SaveChanges();
        }
        public void Update(Dam newDam)
        {
            var currentDam = context.Dams.Find(newDam.Id);
            if (currentDam != null)
            {
                context.Entry(currentDam).CurrentValues.SetValues(newDam);
                context.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            var dam = context.Dams.Find(id);
            if (dam != null)
            {
                context.Dams.Remove(dam);
                context.SaveChanges();
            }
        }
    }
}
