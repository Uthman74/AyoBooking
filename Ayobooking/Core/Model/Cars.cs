using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Model
{
    public class Cars : BaseModel
    {
        public string CarModel { get; set; }

        public string CarColor { get; set; }

        public string CarBrand { get; set; }

        public string CarImage { get; set; }

        public string? UserId { get; set; }
        [ForeignKey("UserId")]

        public virtual ApplicationUser? Users { get; set; }

        public string? CarHireDuration { get; set; }
        public float CarHireRate { get; set; }

        public string? UserLocation { get; set; }

        public bool IsHired { get; set; }
        public DateTime DateHired { get; set; }
      
    }
}
