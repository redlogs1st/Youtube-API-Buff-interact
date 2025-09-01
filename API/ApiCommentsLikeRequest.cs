using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeAPI_CommentLike.API
{

    public class ApiCommentsLikeRequest
    {
        public string Key { get; set; }
        public string Action { get; set; }
        public string Service { get; set; }
        public string Link { get; set; }
        public int Quantity { get; set; }
        public string Username { get; set; }
        public string Comment { get; set; }
        public string OrderID { get; set; } 

        // Constructor
        public ApiCommentsLikeRequest(string key, string action, string? service = null,string? order = null, string? link =null, string? comments=null, int quantity=0, string? username=null)
        {
            Key = key;
            Action = action;
            Service = service;
            Link = link;
            Quantity = quantity;
            Username = username;
            Comment = comments;
            OrderID = order;
        }

        public string RU_CustomComment()
        {
            return $"https://smmfollows.com/api/v2?key={Key}&action={Action}&service={Service}&link={Link}&comments={Comment}&quantity={Quantity}";
        }
        // Method to build the full URL
        public string RU_CommentLikes()
        {
            return $"https://smmfollows.com/api/v2?key={Key}&action={Action}&service={Service}&link={Link}&quantity={Quantity}&username={Username}";
        }

        public  string RU_CheckOrderStatus()
        {
            return $"https://smmfollows.com/api/v2?key={Key}&action={Action}&order={OrderID}";
        }
    }
}
