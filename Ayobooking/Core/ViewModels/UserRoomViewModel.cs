using Core.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.ViewModels
{
    public class UserRoomViewModel
    {
        public DateTime DateBooked { get; set; }
        public string RoomDurationFrom { get; set; }
        public string RoomDurationTill { get; set; }
        public string UserId { get; set; }
        public int RoomsId { get; set; }
        public bool IsAvailable { get; set; }
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
        public DateTime DateCreated { get; set; }
        public List<RoomViewModel> RoomDetails { get; set; }


    }
}
