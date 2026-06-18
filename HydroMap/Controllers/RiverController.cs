using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HydroMap.Data.Models;
using HydroMap.Data;

namespace HydroMap.Controllers
{
    public class RiverController
    {
        private MyContext context;
        public RiverController(MyContext _context)
        {
            context = _context;
        }

        public List<River> GetAll()
        {
            return context.Rivers.ToList();
        }
        public River GetById(int id)
        {
            return context.Rivers.Find(id);
        }
        public void Add(River river)
        {
            context.Rivers.Add(river);
            context.SaveChanges();
        }
        public void Update(River newRiver)
        {
            var currentRiver = context.Rivers.Find(newRiver.Id);
            if (currentRiver != null) 
            {
                context.Entry(currentRiver).CurrentValues.SetValues(newRiver);
                context.SaveChanges();
            }
        }
        public void Delete(int id) 
        {
            var river=context.Rivers.Find(id);
            if (river != null)
            {
                context.Rivers.Remove(river);
                context.SaveChanges();
            }
        }
    }
}
