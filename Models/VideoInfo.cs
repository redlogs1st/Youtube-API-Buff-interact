namespace YoutubeAPI_CommentLike.Models
{
    public class VideoInfo
    {
        public string? ChannelName { get; set; }
        public string? VideoId { get; set; }
        public string? Title { get; set; }
        public string? VideoUrl => $"https://www.youtube.com/watch?v={VideoId}";
    }
}
