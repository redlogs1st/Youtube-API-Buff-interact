namespace YoutubeAPI_CommentLike.Models
{
    public class ChannelInfor
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CustomUrl { get; set; }
        public string PublishedAt { get; set; }
        public string ThumbnailUrl { get; set; }
        public long SubscriberCount { get; set; }
        public long VideoCount { get; set; }
        public long ViewCount { get; set; }
    }
}
