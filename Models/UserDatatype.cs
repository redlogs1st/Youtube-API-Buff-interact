using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeAPI_CommentLike.Models
{
    public class UserDatatype
    {
       public enum LogsFileType
        {
            OrderID,
            NotifyNewVideos,
            Error,
        }
        public enum RankComment
        {
            High,
            Low
        }

        public enum ActionUser
        {
            Addcomment,
            Addlike,
            CheckOrderStatus
        }
        public enum TypeAlertBox 
        { 
            info,
            warning,
            error
        }
    }
}
