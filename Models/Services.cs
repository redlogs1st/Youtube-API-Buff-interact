using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeAPI_CommentLike.Models
{
    public class Services
    {
        public string? Service { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public decimal? Rate { get; set; }
        public int? Min { get; set; }
        public long? Max { get; set; }
        public bool? Dripfeed { get; set; }
        public bool? Refill { get; set; }
        public bool? Cancel { get; set; }
        public string? Category { get; set; }
    }

}
