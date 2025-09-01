using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeAPI_CommentLike.Models
{
    public class AlertModel
    {
        public string Message { get; set; } 
        public UserDatatype.TypeAlertBox TypeAlert { get; set; }
    }
}
