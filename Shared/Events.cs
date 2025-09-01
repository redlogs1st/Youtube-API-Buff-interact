using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeAPI_CommentLike.Models;

namespace YoutubeAPI_CommentLike.Shared
{
    public static class Events
    {
      
        public static event EventHandler? ShowAlertEvent;
        public static void RaiseShowAlert(AlertModel alert)
        {
           ShowAlertEvent?.Invoke(alert, EventArgs.Empty);
        }
    }
}
