using Core.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ViewModels
{
    public class CarViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateHired { get; set; }
        public string CarModel { get; set; }
        public string CarColor { get; set; }

        public string CarBrand { get; set; }

        public string CarImage { get; set; }

        public string? UserId { get; set; }
        public string? PhoneNo { get; set; }

        public virtual ApplicationUser? Users { get; set; }
        public List<CarViewModel> Cardetails { get; set; }

        public string CarHireDuration { get; set; }
        public float CarHireRate { get; set; }

        public string? UserLocation { get; set; }
        public bool IsHired { get; set; }


    }
}
