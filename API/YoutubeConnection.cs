namespace YoutubeAPI_CommentLike.API
{
    using Google.Apis.Services;
    using Google.Apis.YouTube.v3;
    using HtmlAgilityPack;
    using System.Diagnostics;
    using System.IO;
    using System.IO.Compression;
    using System.Net.Http;
    using System.ServiceModel.Syndication;
    using System.Text;
    using System.Xml;
    using YoutubeAPI_CommentLike.Models;

    public class YoutubeConnection
    {

        private string? channelId;

        private readonly int intervalCheck;

        private static List<string> previousVideoIds = [];

        public event EventHandler<VideoInfo>? NewVideoUploadDetectChange;

        private static CancellationTokenSource cts = new();

        public YoutubeConnection(string apiKey, string channelUrl, int intervalCheck = 1)
        {
            this.intervalCheck = intervalCheck;
            cts.Cancel();
            cts = new CancellationTokenSource();
        }

        public async Task GetChannelD(string channelUrl)
        {
            channelId = await GetYouTubeChannelIDFromHtmlAsync(channelUrl);
        }

        private static async Task<string> GetYouTubeChannelIDFromHtmlAsync(string url)
        {
            using HttpClient client = new();
            try
            {

                HttpResponseMessage response = await client.GetAsync(url);
                _ = response.EnsureSuccessStatusCode(); // Đảm bảo phản hồi thành công

                ICollection<string> contentEncoding = response.Content.Headers.ContentEncoding;
                byte[] contentBytes = await response.Content.ReadAsByteArrayAsync();

                if (contentEncoding.Contains("gzip"))
                {
                    contentBytes = DecompressGZip(contentBytes);
                }
                else if (contentEncoding.Contains("deflate"))
                {
                    contentBytes = DecompressDeflate(contentBytes);
                }

                string htmlContent = Encoding.UTF8.GetString(contentBytes);

                HtmlDocument doc = new();
                doc.LoadHtml(htmlContent);

                HtmlNode metaTag = doc.DocumentNode.SelectSingleNode("//meta[@property='og:url']");

                if (metaTag != null)
                {
                    string content = metaTag.GetAttributeValue("content", string.Empty);
                    string channelId = ExtractChannelIDFromUrl(content);
                    return channelId;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching HTML: " + ex.Message);
            }

            return "Channel ID not found";
        }

        private static byte[] DecompressGZip(byte[] data)
        {
            using MemoryStream compressedStream = new(data);
            using MemoryStream decompressedStream = new();
            using GZipStream gzipStream = new(compressedStream, CompressionMode.Decompress);
            gzipStream.CopyTo(decompressedStream);
            return decompressedStream.ToArray();
        }

        private static byte[] DecompressDeflate(byte[] data)
        {
            using MemoryStream compressedStream = new(data);
            using MemoryStream decompressedStream = new();
            using DeflateStream deflateStream = new(compressedStream, CompressionMode.Decompress);
            deflateStream.CopyTo(decompressedStream);
            return decompressedStream.ToArray();
        }

        private static string ExtractChannelIDFromUrl(string url)
        {

            string pattern = @"youtube\.com\/channel\/([a-zA-Z0-9_-]+)";
            System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(url, pattern);

            return match.Success ? match.Groups[1].Value : "Channel ID not found";
        }

        private void OnNewVideoUploadDetectChange(VideoInfo video)
        {
            NewVideoUploadDetectChange?.Invoke(this, video);
        }


        public async Task DetectNewVideoUpload()
        {
            try
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    List<VideoInfo>? videosInfos = await GetLatestVideoIdsFromRssAsync();
                    if(videosInfos==null) return;
                    List<string>? currentVideoIds = videosInfos.Select(video => video.VideoId ?? string.Empty).ToList();

                    if (currentVideoIds != null && currentVideoIds.Any())
                    {
                        List<string> newVideoIds = currentVideoIds.Except(previousVideoIds).ToList();
                        if (newVideoIds.Any())
                        {
                            string? newVideoId = newVideoIds.FirstOrDefault();
                            if (newVideoId != null)
                            {
                                VideoInfo? newVideo = videosInfos.FirstOrDefault(v => v.VideoId == newVideoId);

                                if (newVideo != null && previousVideoIds.Count != 0)
                                {
                                    OnNewVideoUploadDetectChange(newVideo);
                                    Debug.WriteLine($"New video uploaded! Title: {newVideo.Title}, Video URL: {newVideo.VideoUrl}");
                                }
                                previousVideoIds = currentVideoIds;
                            }
                        }
                    }
                    await Task.Delay(TimeSpan.FromMinutes(intervalCheck), cts.Token);
                }
            }
            catch (TaskCanceledException)
            {
                Debug.WriteLine("Video upload detection task was canceled.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"An error occurred in DetectNewVideoUpload: {ex.Message}");
            }
        }

        public async Task<bool> IsRssFeedLiveAsync()
        {
            try
            {
                string rssUrl = $"https://www.youtube.com/feeds/videos.xml?channel_id={channelId}";
                using HttpClient httpClient = new();
                HttpResponseMessage response = await httpClient.GetAsync(rssUrl);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while checking the RSS feed: {ex.Message}");
                return false;
            }
        }

        private async Task<List<VideoInfo>?> GetLatestVideoIdsFromRssAsync()
        {
            try
            {
                string rssUrl = $"https://www.youtube.com/feeds/videos.xml?channel_id={channelId}";
                using HttpClient httpClient = new();
                //  var response = await httpClient.GetStringAsync(rssUrl);

                ///////////////////////////
                HttpResponseMessage response = await httpClient.GetAsync(rssUrl);
                _ = response.EnsureSuccessStatusCode(); //Ensure a successful response
                ICollection<string> contentEncoding = response.Content.Headers.ContentEncoding;
                byte[] contentBytes = await response.Content.ReadAsByteArrayAsync();
                if (contentEncoding.Contains("gzip"))
                {
                    contentBytes = DecompressGZip(contentBytes);
                }
                else if (contentEncoding.Contains("deflate"))
                {
                    contentBytes = DecompressDeflate(contentBytes);
                }

                string htmlContent = Encoding.UTF8.GetString(contentBytes);
                ////////////////

                using StringReader stringReader = new(htmlContent);
                using XmlReader xmlReader = XmlReader.Create(stringReader);
                SyndicationFeed feed = SyndicationFeed.Load(xmlReader);

                if (feed != null)
                {
                    return feed.Items.Take(5).Select(item => new VideoInfo
                    {
                        VideoId = item.Id.Replace("yt:video:", ""),
                        Title = item.Title.Text,
                        ChannelName = item.Authors.FirstOrDefault()?.Name
                    }).ToList();
                }
                else
                {
                    Console.WriteLine("No videos found for this channel.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return null;
            }
        }
    }
}
