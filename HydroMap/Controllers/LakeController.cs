using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HydroMap.Data.Models;
using HydroMap.Data;

namespace HydroMap.Controllers
{
    public class LakeController
    {
        private MyContext context;
        public LakeController(MyContext _context)
        {
            context = _context;
        }

        public List<Lake> GetAll()
        {
            return context.Lakes.ToList();
        }
        public Lake GetById(int id)
        {
            return context.Lakes.Find(id);
        }
        public void Add(Lake lake)
        {
            context.Lakes.Add(lake);
            context.SaveChanges();
        }
        public void Update(Lake newLake)
        {
            var currentLake = context.Rivers.Find(newLake.Id);
            if (currentLake != null)
            {
                context.Entry(currentLake).CurrentValues.SetValues(newLake);
                context.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            var lake = context.Lakes.Find(id);
            if (lake != null)
            {
                context.Lakes.Remove(lake);
                context.SaveChanges();
            }
        }
    }
}
