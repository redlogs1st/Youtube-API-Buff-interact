using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;
using System.Runtime;
using System.Text.RegularExpressions;
using YoutubeAPI_CommentLike.Models;

namespace YoutubeAPI_CommentLike.API
{

    public class YoutubeApiHelper
    {
        private readonly YouTubeService _youtubeService;

        public YoutubeApiHelper(string apiKey = "AIzaSyBY-y_CQspFOF74jME88FdAtWbGzYtv8bo")
        {
            _youtubeService = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = apiKey,
                ApplicationName = this.GetType().ToString()
            });
        }

        /// <summary>
        /// Get Channel Details using Channel ID
        /// </summary>
        /// <param name="channelId"></param>
        /// <returns></returns>
        public async Task<ChannelInfor> GetChannelDetailsAsync(string channelId = "UCmaSJN04czyKBuyWLr8jPRg")
        {
            var request = _youtubeService.Channels.List("snippet,contentDetails,statistics");
            request.Id = channelId;

            var response = await request.ExecuteAsync();
            var channel = response.Items.FirstOrDefault();

            if (channel == null) return null;

            return new ChannelInfor
            {
                Id = channel.Id,
                Title = channel.Snippet.Title,
                Description = channel.Snippet.Description,
                CustomUrl = channel.Snippet.CustomUrl,
                PublishedAt = channel.Snippet.PublishedAt.ToString(),
                ThumbnailUrl = channel.Snippet.Thumbnails.Default__.Url,
                SubscriberCount = (long)channel.Statistics.SubscriberCount,
                VideoCount = (long)channel.Statistics.VideoCount,
                ViewCount = (long)channel.Statistics.ViewCount
            };
        }

        /// <summary>
        /// Get Video Comments using Video ID
        /// </summary>
        /// <param name="videoId"></param>
        /// <returns></returns>
        public async Task<List<CommentThread>> GetVideoCommentsAsync(string videoId)
        {
            var comments = new List<CommentThread>();
            var request = _youtubeService.CommentThreads.List("snippet");
            request.VideoId = videoId;
            request.MaxResults = 100;
            request.Order = CommentThreadsResource.ListRequest.OrderEnum.Time;
            CommentThreadListResponse response = null;
            do
            {
                if (response != null)
                {
                    request.PageToken = response.NextPageToken;
                }

                response = await request.ExecuteAsync();
                comments.AddRange(response.Items);

            } while (response.NextPageToken != null);

            return comments;
        }

        /// <summary>
        /// Get top comments by relevance and additional factors
        /// </summary>
        /// <param name="comments"></param>
        /// <returns></returns>
        public List<CommentInfo> GetTopListComments(List<CommentThread> comments)
        {
            try
            {
                var sortedList = comments.OrderByDescending(c =>
            c.Snippet.TopLevelComment.Snippet.LikeCount * 0.7 +
            c.Snippet.TotalReplyCount * 0.2 +
            (DateTime.UtcNow - c.Snippet.TopLevelComment.Snippet.PublishedAtDateTimeOffset.Value).TotalDays * 0.1);

                var cmtInfo = sortedList.Select(cmt => new CommentInfo
                {
                    AuthorChannelId = cmt.Snippet.TopLevelComment.Snippet.AuthorChannelId.Value,
                    AuthorName = cmt.Snippet.TopLevelComment.Snippet.AuthorDisplayName,
                    AuthorUrl = cmt.Snippet.TopLevelComment.Snippet.AuthorChannelUrl,
                    LikeCount = cmt.Snippet.TopLevelComment.Snippet.LikeCount,
                    PublishedAt = cmt.Snippet.TopLevelComment.Snippet.PublishedAt.Value,
                    TextOriginal = cmt.Snippet.TopLevelComment.Snippet.TextOriginal,
                    VideoId = cmt.Snippet.VideoId
                }).ToList();

                return cmtInfo;
            }
            catch (Exception)
            {
                return new List<CommentInfo>();
            }

        }

        /// <summary>
        /// Get bot comment with specific keywords
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public List<CommentInfo> GetBotCommentsKeyword(List<CommentInfo> list, List<string> keywordList)
        {
            var botKeywords = keywordList;
            var botComments = list.Where(comment => botKeywords.Any(keyword => comment.TextOriginal.ToLower().Contains(keyword))).ToList();
            return botComments;
        }

        /// <summary>
        /// Get bot comments with the same pre-content as original comments.
        /// </summary>
        /// <param name="originList"></param>
        /// <param name="botList"></param>
        /// <returns></returns>
        public List<CommentInfo> GetBotCommentsbyPrecontent(List<CommentInfo> originList, List<CommentInfo> botList)
        {
            try
            {
                var botCommentsByPrecontent = new List<CommentInfo>();
                foreach (var botComment in botList)
                {
                    var preContent = GetPreContent(botComment.TextOriginal);
                    var originComment = originList.FirstOrDefault(c => GetPreContent(c.TextOriginal).Contains(preContent));
                    if (originComment != null)
                    {
                        botCommentsByPrecontent.Add(originComment);
                    }
                }
                return botCommentsByPrecontent;
            }
            catch (Exception)
            {
                return [];
            }

        }

        private string GetPreContent(string commentText)
        {
            // Define the pre-content based on your requirements.
            // For example, you can remove timestamps, usernames, or any other specific patterns.
            // Here's a simple implementation that removes timestamps in the format [HH:MM:SS]:

            var timestampRegex = @"\[\d{2}:\d{2}:\d{2}\]";
            var preContent = Regex.Replace(commentText, timestampRegex, string.Empty);
            return preContent.Trim();
        }

        public (List<CommentInfo>, List<CommentInfo>) GetTopAndEndComments(List<CommentInfo> comments, int topCount, int endCount)
        {
            try
            {
                if (comments.Count == 0)
                {
                    return ([], []); // Return empty lists if the comments list is empty
                }

                if (comments.Count < topCount + endCount)
                {
                    return (comments, []); // Return the entire list as top comments if the total count of top and end comments is greater than or equal to the list count
                }

                var topComments = comments.Take(topCount).ToList();
                var endComments = comments.Skip(comments.Count - endCount).ToList();

                if (topComments.Count == 0 && endComments.Count == 0)
                {
                    return ([comments.First()], []); // Return the first item as top comment if both topCount and endCount are 0
                }

                if (topComments.Count == 0)
                {
                    return ([], endComments); // Return the end comments if topCount is 0
                }

                if (endComments.Count == 0)
                {
                    return (topComments, []); // Return the top comments if endCount is 0
                }
                return (topComments, endComments);
            }
            catch (Exception)
            {
                return ([], []); // Return empty lists in case of any exceptions
            }
        }

        /// <summary>
        /// Return (top comments, end comments) from ranked list.
        /// </summary>
        /// <param name="existCommentList"></param>
        /// <param name="topCount"></param>
        /// <param name="endCount"></param>
        /// <param name="videoId"></param>
        /// <param name="keywordList"></param>
        /// <returns></returns>
        public async Task<(List<CommentInfo>, List<CommentInfo>)> GetRankList(List<CommentInfo> existCommentList, int topCount, int endCount, string videoId = "https://www.youtube.com/watch?v=4Ka_j1VWQO8", List<string>? keywordList = null)
        {
            try
            {
              //  string vid = GetYoutubeVideoId(videoUrl);
                List<CommentThread> commentList = await GetVideoCommentsAsync(videoId); // get all comments of a video
                List<CommentInfo> sortedComments = GetTopListComments(commentList); // sort comments by relevance
                List<CommentInfo> botCommentList;

                if (keywordList != null)
                {
                    botCommentList = GetBotCommentsKeyword(sortedComments, keywordList);
                }
                else
                {
                    botCommentList = GetBotCommentsbyPrecontent(sortedComments, existCommentList);
                }

                (List<CommentInfo>, List<CommentInfo>) aggregateList = GetTopAndEndComments(botCommentList, topCount, endCount);
                return aggregateList;
            }
            catch (Exception)
            {
                return ([], []); // Return empty lists in case of any exceptions
            }
        }


        private string GetYoutubeVideoId(string url)
        {
            try
            {
                if (Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
                {
                    if (uri.Host.Contains("youtube.com") || uri.Host.Contains("youtu.be"))
                    {
                        if (uri.Host.Contains("youtube.com"))
                        {
                            var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
                            return query["v"] ?? string.Empty;
                        }
                        else // youtu.be
                        {
                            return uri.Segments.LastOrDefault() ?? string.Empty;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Log or handle the exception as needed
            }

            return string.Empty; // Return empty string if unable to extract ID
        }

    }
}
