using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeAPI_CommentLike.Shared
{
    internal class DraftFuntions
    {
        #region Draft
        //Application.Current.Dispatcher.Invoke(() =>
        //{
        //    var tbIcon = new TaskbarIcon();
        //    var iconUri = new Uri("pack://application:,,,/Images/icon.ico", UriKind.RelativeOrAbsolute);
        //    var sri = Application.GetResourceStream(iconUri);
        //    if (sri != null)
        //    {
        //        System.Drawing.Icon icon = new(sri.Stream);
        //    }
        //    tbIcon.ToolTipText = "";
        //    tbIcon.ShowBalloonTip($"Channel {video.ChannelName} Notify", $"New video uploaded: {video.Title}, URL {video.VideoUrl}", BalloonIcon.Info);
        //});

        // Check if VideoId exists in the list of comments like => will not fetch again
        //List<OrderIdCommentsLikes> matchingComments = listCommentsLikeFromDatabase
        //   .Where(x => x.VideoId.Equals(item.OrderId))
        //   .ToList();
        //!matchingComments.Any(mc => _listOrderCommentFromDatabaseCompleted.Any(lc => lc.VideoId == mc.VideoId)

        //if (!_listOrderCommentFromDatabaseCompleted.Exists(x => x.OrderId == item.OrderId))
        //{
        //  _listOrderCommentFromDatabaseCompleted.Add(item); // Add completed order

        // }

        #endregion
    }
}
