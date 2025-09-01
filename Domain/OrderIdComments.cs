using SQLite;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NotNullAttribute = SQLite.NotNullAttribute;

namespace YoutubeAPI_CommentLike.Domain
{

    [Table("OrderIdComments")]
    public class OrderIdComments
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string OrderId { get; set; }
        public string Status { get; set; }
        public string VideoId { get; set; }
        public string CommentContent { get; set; }
        public bool IsProcessLike { get; set; } = false;

        public int NumberHighestComment { get; set; } = 0;
        public int NumberLowestComment { get; set; } = 0;
        public int NumberLikeForHighestComment { get; set; } = 0;
        public int NumberLikeForLowestComment { get; set; } = 0;

    }
}
