using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeAPI_CommentLike.Models
{
    public class OrderStatus
    {
        public double Charge { get; set; }
        public string Start_count { get; set; }
        public string Status { get; set; }
        public string Remains { get; set; } 
        public string Currency { get; set; } // USD

        public bool IsProcessLike { get ; set; }    
    }
}
