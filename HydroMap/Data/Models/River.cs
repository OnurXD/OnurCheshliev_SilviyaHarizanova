using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace HydroMap.Data.Models
{
    public class River
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Name { get; set; }

        [Required]
        public double RiverLength { get; set; }

        [Required]
        public double Flow { get; set; }

        [Required, StringLength(20)]
        public string HighWaterSeason { get; set; }

        public List<Dam> Dams { get; set; }
        public List<Lake> Lakes { get; set; }
    }
}
