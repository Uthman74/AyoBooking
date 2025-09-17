using Core.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ViewModels
{
    public class RoomViewModel
    {
     
        public float RoomPrice { get; set; }
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
        public DateTime DateCreated { get; set; }
        public string RoomType { get; set; }
        public string RoomImage { get; set; } 
        public virtual ApplicationUser Users { get; set; }
        public List<RoomViewModel> RoomDetails { get; set; }
        public bool IsAvailable { get; set; }

    }
}
