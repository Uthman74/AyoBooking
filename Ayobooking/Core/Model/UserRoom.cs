using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Model
{
    public class UserRoom : BaseModel
    {
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser? User { get; set; }
        public int RoomsId { get; set; }
        [ForeignKey("RoomsId")]
        public virtual Room? Room { get; set; }
        public DateTime DateBooked { get; set; }
        public string RoomDurationFrom { get; set; }
        public string RoomDurationTill { get; set; }
        public bool IsAvailable { get; set; }

    }
}
