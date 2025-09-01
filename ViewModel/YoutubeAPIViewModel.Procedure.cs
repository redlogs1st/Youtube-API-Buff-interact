using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using YoutubeAPI_CommentLike.API;
using YoutubeAPI_CommentLike.Extensions;
using YoutubeAPI_CommentLike.Models;
using static YoutubeAPI_CommentLike.Models.UserDatatype;

namespace YoutubeAPI_CommentLike.ViewModel
{
    public partial class YoutubeAPIViewModel
    {
        #region SQLite Inits
        private void InitSQLite(string orderPath)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), orderPath, "OrderIDDatabase.db");
            _sqlHelper = SqliteHelper.CreateNew(path);
        }

        #endregion SQLite Inits

        internal async void StartCheckYoutubeNewVideo()
        {
            if (_youtubeConnection == null)
            {
                return;
            }

            await _youtubeConnection.DetectNewVideoUpload();
        }

        private async Task<bool> CheckStateAPI()
        {
            return _sMMFollowsApiClient != null &&
                _youtubeConnection != null &&
                await _sMMFollowsApiClient.IsApiKeyValid() &&
               await _youtubeConnection.IsRssFeedLiveAsync();
        }

        internal async void ConnectionToAPI(string buttonName)
        {
            switch (buttonName)
            {
                case "ButtonConnect":
                   
                    VisConnectLoading = Visibility.Visible;
                    SaveSettings();
                    if (string.IsNullOrEmpty(ApiKey) || string.IsNullOrEmpty(ApiUrl))
                    {
                        _ = MessageBox.Show("Please enter API Key and API URL", "Connect Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    _sMMFollowsApiClient = new SMMFollowsApiClient(ApiKey, ApiUrl);
                    _youtubeConnection = new YoutubeConnection(YoutubeApi, ChannelId, IntervalCheck);
                    await _youtubeConnection.GetChannelD(ChannelId);

                    if (await CheckStateAPI())
                    {
                        IsAPIConnected = true;
                        _ = MessageBox.Show("Connected to API", "Connect Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        GeneralGetInfo();
                        StartCheckYoutubeNewVideo();
                    }
                    else
                    {
                        IsAPIConnected = false;
                        _ = !await _sMMFollowsApiClient.IsApiKeyValid()
                            ? MessageBox.Show("Failed to connect to BOT API", "Connect Error", MessageBoxButton.OK, MessageBoxImage.Error)
                            : MessageBox.Show("Please enter a valid Youtube channel URL", "Connect Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    VisConnectLoading = Visibility.Collapsed;
                    break;
                case "ButtonDisconnect":
                    _sMMFollowsApiClient = null;
                    _youtubeConnection = null;
                    IsAPIConnected = await CheckStateAPI();
                   
                    break;
                default:
                    break;
            }
        }

        internal async void GetServiceList()
        {
            try
            {
                VisLoading = Visibility.Visible;
                ServiceCompleteLoading = false;

                if (_sMMFollowsApiClient == null)
                {
                    return;
                }

                string? serviceJson = await _sMMFollowsApiClient.GetServiceListAsync();
                if (serviceJson != null)
                {
                    ObservableCollection<Services>? serviceList = JsonConvert.DeserializeObject<ObservableCollection<Services>>(serviceJson);

                    if (serviceList != null)
                    {
                        // Get mixed list
                        var allYoutubeServices = serviceList
                            .Where(s => s.Category != null && s.Name != null && (s.Name.Contains("YouTube Comments")))
                            .ToList();

                        // Get only comments services
                        var commentsServices = allYoutubeServices
                            .Where(s => s.Name != null &&
                                !s.Name.Contains("YouTube Comments Likes") &&
                                !s.Name.Contains("YouTube Comments Rep") &&
                                !s.Name.Contains("YouTube Comments Dis")).ToList();

                        //Get only likes services
                        var likesServices = allYoutubeServices
                            .Where(s => s.Name != null &&
                                 s.Name.Contains("YouTube Comments Likes") &&
                                !s.Name.Contains("YouTube Comments Rep") &&
                                !s.Name.Contains("YouTube Comments Dis")).ToList();

                        YoutubeCommentList = new ObservableCollection<Services>(commentsServices);
                        YoutubeLikesList = new ObservableCollection<Services>(likesServices);
                    }
                }

                VisLoading = Visibility.Collapsed;
                ServiceCompleteLoading = true;
            }
            catch (Exception)
            {
            }
        }

        internal async void GetUserBalance()
        {
            try
            {
                if (_sMMFollowsApiClient == null)
                {
                    return;
                }

                string? balance = await _sMMFollowsApiClient.GetBalanceAsync();
                if (balance != null)
                {
                    UserBalance? userBalance = JsonConvert.DeserializeObject<UserBalance>(balance);
                    if (userBalance == null)
                    {
                        return;
                    }

                    Balance = userBalance.Balance;
                }
            }
            catch (Exception)
            {
            }
        }

        internal void GeneralGetInfo()
        {
            GetServiceList();
            GetUserBalance();
        }

        private List<string> ConvertToCommentListString(string commentList)
        {
            if (commentList == null) return [];
            List<string> result = new List<string>(commentList.Split(new string[] { "\\n\\r\\n", "\\r\\n", "\\n\r\n" }, StringSplitOptions.RemoveEmptyEntries));
            return result;
        }

        internal async Task<OrderStatus> CheckOrderIDStatusAsync(string orderID)
        {
            try
            {
                ApiCommentsLikeRequest api = new(key: ApiKey, action: "status", order: orderID);
                if (_sMMFollowsApiClient == null)
                {
                    return new OrderStatus();
                }

                string? response = await _sMMFollowsApiClient.PostActionAsync(api, ActionUser.CheckOrderStatus);
                if (response != null)
                {
                    OrderStatus? statusOrder = JsonConvert.DeserializeObject<OrderStatus>(response);
                    return statusOrder ?? new OrderStatus();

                }

                return new OrderStatus();

            }
            catch (Exception)
            {
                return new OrderStatus();
            }
        }

        private string GetYoutubeVideoId(string? url)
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
