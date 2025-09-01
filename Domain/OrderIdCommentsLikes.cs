using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeAPI_CommentLike.Domain
{
  
    [Table("OrderIdCommentsLikes")]
    public class OrderIdCommentsLikes
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string OrderId { get; set; }
        public string Status { get; set; }
        public string VideoId { get; set; }
        public string Username { get; set; }
        public string LikeNumber { get; set; }
    }
}
