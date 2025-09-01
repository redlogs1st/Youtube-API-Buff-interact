using YoutubeAPI_CommentLike.Models;

namespace YoutubeAPI_CommentLike.ViewModel
{
    /// <summary>
    /// Events
    /// </summary>
    public partial class YoutubeAPIViewModel
    {
      
        private async void AutoCheckConnection(object? sender, EventArgs e)
        {
            IsAPIConnected = await CheckStateAPI();
        }
        private void RankListTimer_Tick(object? sender, EventArgs e)
        {
          //  LoadRankedListByInterval(_youtubeAPI);
        }
    }
}
