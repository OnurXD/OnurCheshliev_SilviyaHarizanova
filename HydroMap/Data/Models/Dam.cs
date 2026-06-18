using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace HydroMap.Data.Models
{
    public class Dam
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Name { get; set; }

        [Required]
        public double Depth { get; set; }

        [Required]
        public double Area { get; set; }

        //[Required]
        public River River { get; set; }
    }
}
