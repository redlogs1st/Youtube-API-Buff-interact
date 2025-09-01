using Newtonsoft.Json;
using static YoutubeAPI_CommentLike.Models.UserDatatype;
using System.Windows;
using YoutubeAPI_CommentLike.API;
using YoutubeAPI_CommentLike.Models;
using YoutubeAPI_CommentLike.Domain;
using System.Diagnostics;
using System.Security.Cryptography.Pkcs;
using System.Text.RegularExpressions;
using YoutubeAPI_CommentLike.Shared;
using System.Windows.Controls;

namespace YoutubeAPI_CommentLike.ViewModel
{
    /// <summary>
    /// Partial class for Comments Service
    /// </summary>
    public partial class YoutubeAPIViewModel
    {

        private bool CheckParamsForProcess(bool isAuto = false)
        {
            try
            {
                if (string.IsNullOrEmpty(SelectedCommentService?.Service))
                {
                    _ = MessageBox.Show("Please select a valid youtube comments Service", "Params Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if (string.IsNullOrEmpty(SelectedCommentsLikesService?.Service))
                {
                      _ = MessageBox.Show("Please select a valid youtube likes Service", "Params Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                else if (string.IsNullOrEmpty(CommentList))
                {
                    _ = MessageBox.Show("Please fill comments", "Params Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                else if (string.IsNullOrEmpty(VideoLink) && !isAuto)
                {
                    _ = MessageBox.Show("Please enter youtube video URL", "Params Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        /// <summary>
        /// Start auto
        /// </summary>
        /// <param name="buttonName"></param>
        internal void AutoProcessAsync(string buttonName)
        {
            switch (buttonName)
            {
                case "ButtonStartAuto":
                    if (_youtubeConnection != null)
                    {
                        if (!CheckParamsForProcess(true))
                        {
                            return;
                        }

                        IsAuto = true;
                        _youtubeConnection.NewVideoUploadDetectChange += YoutubeApiV3_NewVideoUploadDetectChange;

                        // Start fetch comments order id status
                        FetchCommentsOrderIdStatus_Tick(null, EventArgs.Empty); // first start
                        _timerFetchCommentsOrderIdStatus?.Start();
                                                           //  _timerCheckCompeletedToAddLike?.Start();
                        if (IsAuto && VideoLink!=null)
                        {
                            YoutubeApiV3_NewVideoUploadDetectChange(null, new VideoInfo { VideoId = GetYoutubeVideoId(VideoLink) }); // Check for first Video if valid
                        }
                        StartTaskAutoLike();
                       

                        Debug.WriteLine("Auto process started !");
                    }
                    else
                    {
                        _ = MessageBox.Show("Please connect to Service First !", "Connect Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;

                case "ButtonStopAuto":
                    if (_youtubeConnection != null)
                    {
                        IsAuto = false;

                        _youtubeConnection.NewVideoUploadDetectChange -= YoutubeApiV3_NewVideoUploadDetectChange;
                        _timerFetchCommentsOrderIdStatus?.Stop(); // Stop fetch comments order id status
                     //   _timerCheckCompeletedToAddLike?.Stop(); // Stop check completed order id to add like();
                        StopTaskAutoLike(); 

                        Debug.WriteLine("Auto process stopped !");
                    }
                    else
                    {
                        _ = MessageBox.Show("Please Connect API First !", "Connect Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;
                default:
                    break;
            }
        }

        List<VideoInfo> saveList = new List<VideoInfo>();

        /// <summary>
        /// Event Register for new videos upload change
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void YoutubeApiV3_NewVideoUploadDetectChange(object? sender, VideoInfo? e)
        {
            try
            {
                VideoInfo? video = e;
                if (video?.VideoUrl == null || string.IsNullOrEmpty(video?.VideoId)|| !IsValidYouTubeUrl(video.VideoUrl)) { IsAuto = false; MessageBox.Show("Invalid Video URL !","Error",MessageBoxButton.OK,MessageBoxImage.Error); return; }

                if(saveList.Any(x=>x.VideoUrl == video.VideoUrl)) // Check if video already exist
                {
                    return;
                }

                saveList.Add(video);
                _queueVideoURL.Enqueue(video.VideoUrl);
                VideoLink = video.VideoUrl;   // Update youtube link

                // Log to file and show alert
                AppendOrderIdToFile(LogsFileType.NotifyNewVideos, $"{video.Title}, URL {video.VideoUrl} on {video.ChannelName}] channel");
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Events.RaiseShowAlert(new AlertModel { Message = $"Detect new video: {video.VideoId}", TypeAlert = TypeAlertBox.info });
                });
            }
            catch (Exception)
            {
            }
        }


        /// <summary>
        /// Check if youtube URL is valid
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool IsValidYouTubeUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            string pattern = @"^(https?\:\/\/)?(www\.youtube\.com|youtu\.?be)\/.+$";
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
            return regex.IsMatch(url);
        }


        /// <summary>
        /// Poll for new video URL and add comments
        /// </summary>
        private async void SequentialCommentsProcessingAsync()
        {
            try
            {
                _ctsSequentialCommentsProcessing ??= new();
                var token = _ctsSequentialCommentsProcessing.Token;
                await Task.Run(async () =>
                {
                    while (!token.IsCancellationRequested)
                    {
                        if (_queueVideoURL.TryDequeue(out var videoUrl))
                        {
                            SubmitAddComment(videoUrl);
                        }
                        else
                        {
                            Debug.WriteLine("New video Queue is empty !");
                        }
                        await Task.Delay(3000, token);
                    }
                }, token);
            }
            catch
            {
            }
        }


        /// <summary>
        /// Add comments to video Action
        /// </summary>
        /// <param name="videoURL"></param>
        internal async void SubmitAddComment(string videoURL)
        {
            try
            {
                if (!CheckParamsForProcess() ||
                    SelectedCommentService == null ||
                    string.IsNullOrEmpty(VideoLink) ||
                    string.IsNullOrEmpty(CommentList))
                {
                    return;
                }

                ApiCommentsLikeRequest api = new(key: ApiKey, action: "add", service: SelectedCommentService.Service ?? string.Empty, link: videoURL, comments: CommentList,quantity:NumberOfComment);
                if (_sMMFollowsApiClient == null)
                {
                    return;
                }

                string? response = await _sMMFollowsApiClient.PostActionAsync(api, ActionUser.Addcomment);

                if (response != null)
                {
                    Orders? order = JsonConvert.DeserializeObject<Orders>(response);
                    if (order == null)
                    {
                        return;
                    }

                    if (order.Error != null)
                    {
                        //  _ = MessageBox.Show(order.Error, "Order Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Events.RaiseShowAlert(new AlertModel { Message ="Comments OID Failed: "+ order.Error , TypeAlert = TypeAlertBox.error});
                        });
                       
                        AppendOrderIdToFile(LogsFileType.Error, "Comments OID Failed: " + order.Error);
                        return;
                    }

                    // Check status 
                    var sts = await CheckOrderIDStatusAsync(order.Order ?? string.Empty);
                    var orderComments = new OrderIdComments()
                    {
                        OrderId = order.Order ?? string.Empty,
                        Status = sts.Status,
                        VideoId = GetYoutubeVideoId(VideoLink),
                        CommentContent = CommentList,
                        NumberHighestComment = NumberHighestComment,
                        NumberLowestComment = NumberLowestComment,
                        NumberLikeForHighestComment = NumberOfLikeForHighestComment,
                        NumberLikeForLowestComment = NumberOfLikeForLowestComment   
                    };

                    // Add order to Database
                    await _sqlHelper.AddOrderIDComments(orderComments);

                    AppendOrderIdToFile(LogsFileType.OrderID, "Comments " +order.Order ?? string.Empty);
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Events.RaiseShowAlert(new AlertModel { Message = $"Comments OID: {order.Order} is up ! ", TypeAlert = TypeAlertBox.info });
                    });
                }
            }
            catch (Exception)
            {
                _ = MessageBox.Show("Please select a valid Service !", "Params Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        /// <summary>
        /// Fetch comments order id status from database
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void FetchCommentsOrderIdStatus_Tick(object? sender, EventArgs e)
        {
            try
            {
                GetUserBalance(); // Update balance
                _listOrderCommentFromDatabase = await _sqlHelper.GetOrderIdCommentsAsync(); // Get all orderid of comments
                OrderIDComments = new System.Collections.ObjectModel.ObservableCollection<OrderIdComments>( _listOrderCommentFromDatabase); 
                List<OrderIdCommentsLikes> listCommentsLikeFromDatabase = await _sqlHelper.GetOrderIdCommentsLikesAsync(); // Get all orderid of comments likes
                OrderIDCommentsLikes = new System.Collections.ObjectModel.ObservableCollection<OrderIdCommentsLikes>(listCommentsLikeFromDatabase);
#if DEBUG
                //  _listOrderCommentFromDatabase.Add(new OrderIdComments { OrderId = "125483", Status = "Completed" });
#endif

                if (_listOrderCommentFromDatabase is null || _listOrderCommentFromDatabase.Count == 0)
                {
                    Debug.WriteLine("No comments order id found !");
                    return;
                }
                foreach (OrderIdComments item in _listOrderCommentFromDatabase)
                {
                    OrderStatus currentStatus = await CheckOrderIDStatusAsync(item.OrderId); // Get status of order id
#if DEBUG
                //   currentStatus.Status = "Completed";  // simulate completed
#endif
                    if (currentStatus!= null && currentStatus.Status.Equals("Completed") && !item.IsProcessLike)
                    {
           
                        item.Status = currentStatus.Status;  //Update status of order id
                        item.IsProcessLike = true; // Mark as process like
                        _queueOrderCommentFromDatabase.Enqueue(item); // Add to queue to process
                        await _sqlHelper.UpdateOrderIDComments(item); // Database update

                    }
                }

                // Update for comments like status
                foreach (OrderIdCommentsLikes item in listCommentsLikeFromDatabase)
                {
                    OrderStatus currentStatus = await CheckOrderIDStatusAsync(item.OrderId); // Get status of order id
                    if (!currentStatus.Status.Equals(item.Status))
                    {
                        item.Status = currentStatus.Status;  //Update status of order id
                        await _sqlHelper.UpdateOrderIDCommentsLikes(item); // Database update
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Debug Exception: " + ex.Message);
            }
        }

       
    }
}
