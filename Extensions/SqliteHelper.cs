using SQLite;
using System.IO;
using YoutubeAPI_CommentLike.Domain;
using YoutubeAPI_CommentLike.Models;

namespace YoutubeAPI_CommentLike.Extensions
{
    public class SqliteHelper
    {
        private readonly SQLiteAsyncConnection _database;

        private SqliteHelper(string dbPath)
        {
            if (!File.Exists(dbPath))
            {
                _database = new SQLiteAsyncConnection(dbPath);
                _database.CreateTableAsync<OrderIdComments>().Wait();
                _database.CreateTableAsync<OrderIdCommentsLikes>().Wait();
            }
            else
            {
                _database = new SQLiteAsyncConnection(dbPath);
            }

        }

        // Create new SqliteHelper instance
        public static SqliteHelper CreateNew(string dbPath)
        {
            return new SqliteHelper(dbPath);
        }

        public async Task AddOrderIDComments(OrderIdComments order)
        {
            await _database.InsertAsync(order);
        }

        public async Task AddOrderIDCommentsLikes(OrderIdCommentsLikes order)
        {
            await _database.InsertAsync(order);
        }

        // Read data from OrderIdComments table
        public async Task<List<OrderIdComments>> GetOrderIdCommentsAsync()
        {
            return await _database.Table<OrderIdComments>().ToListAsync();
        }

        public async Task<List<OrderIdCommentsLikes>> GetOrderIdCommentsLikesAsync()
        {
            return await _database.Table<OrderIdCommentsLikes>().ToListAsync();
        }


        // Update data in OrderIdComments table
        public async Task UpdateOrderIDComments(OrderIdComments order)
        {
            await _database.UpdateAsync(order);
        }

        // Update data in OrderIdCommentsLikes table
        public async Task UpdateOrderIDCommentsLikes(OrderIdCommentsLikes order)
        {
            await _database.UpdateAsync(order);
        }


    }
}





