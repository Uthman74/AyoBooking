using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Model
{
    public class Room : BaseModel
    {
        public string RoomImage { get; set; }
        public string RoomType { get; set; }
        public float RoomPrice { get; set; }
        public bool IsAvailable { get; set; }
    }
}
