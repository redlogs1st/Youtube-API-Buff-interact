using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeAPI_CommentLike.Models
{
    public class CommentInfo
    {
        public string AuthorChannelId { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorUrl { get; set; } = string.Empty;
        public long? LikeCount { get; set; }
        public DateTime PublishedAt { get; set; } = DateTime.MinValue;
        public string TextOriginal { get; set; } = string.Empty;
        public string VideoId { get; set; } = string.Empty; 
    }
}
