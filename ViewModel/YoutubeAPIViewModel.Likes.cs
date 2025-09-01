using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using YoutubeAPI_CommentLike.API;
using YoutubeAPI_CommentLike.Domain;
using YoutubeAPI_CommentLike.Models;
using YoutubeAPI_CommentLike.Shared;
using static YoutubeAPI_CommentLike.Models.UserDatatype;

namespace YoutubeAPI_CommentLike.ViewModel
{
    public partial class YoutubeAPIViewModel
    {

        /// <summary>
        /// Start Task AutoLike
        /// </summary>
        private void StartTaskAutoLike()
        {
            try
            {
                if (_autoLikeCancellationTokenSource == null)
                {
                    _autoLikeCancellationTokenSource ??= new CancellationTokenSource();
                    var token = _autoLikeCancellationTokenSource.Token;
                    _autoLikeTask ??= ScheduleAddLikeToComment(token);
                    Debug.WriteLine("Start Task AutoLike");
                }
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// Stop Task AutoLike  
        /// </summary>
        private void StopTaskAutoLike()
        {
            try
            {
                _autoLikeCancellationTokenSource?.Cancel();
                _autoLikeCancellationTokenSource?.Dispose();
                _autoLikeCancellationTokenSource = null;
                _autoLikeTask = null;
                Debug.WriteLine("Stop Task AutoLike");
            }
            catch (Exception)
            {
            }
        }


        /// <summary>
        /// Always wait to retrieve the completed comment order to process more likes
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private async Task ScheduleAddLikeToComment(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (_queueOrderCommentFromDatabase.TryDequeue(out var orderComment))
                {
                    if (orderComment.Status.Equals("Completed")) //2nd check
                    {
                        var commentList = ConvertToCommentListString(orderComment.CommentContent); //Convert string to list comment

                        //Converted to BOT's comment identification list
                        var precommentList = new List<CommentInfo>();
                        foreach (var comment in commentList)
                        {
                            precommentList.Add(new CommentInfo { TextOriginal = comment });
                        }

                        if (_youtubeAPI != null) // Get the high or low ranking of comments
                        {
                            rankList = await _youtubeAPI.GetRankList(
                                precommentList, 
                                orderComment.NumberHighestComment, 
                                orderComment.NumberLowestComment, 
                                orderComment.VideoId); 
                                                                                                                                                       // Update UI with the new rankList
                            BotCommentList = new ObservableCollection<CommentInfo>(rankList.Item1);

                            BotCommentListLow = new ObservableCollection<CommentInfo>(rankList.Item2);

                            if(BotCommentList.Count == 0)
                            {
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    Events.RaiseShowAlert(new AlertModel { Message = $"Not found video highest rank ! ", TypeAlert = TypeAlertBox.info });
                                    AppendOrderIdToFile(LogsFileType.Error, $"Not found video highest rank ! ");
                                });
                            }
                            if (BotCommentListLow.Count == 0)
                            {
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    Events.RaiseShowAlert(new AlertModel { Message = $"Not found video lowest rank ! ", TypeAlert = TypeAlertBox.info });
                                    AppendOrderIdToFile(LogsFileType.Error, $"Not found video lowest rank ! ");
                                });
                            }

                            //Add likes to comments by Rank
                            AddLikeForRankedComment(rankList, RankComment.High, orderComment);
                            AddLikeForRankedComment(rankList, RankComment.Low, orderComment);
                        }
                    }
                }
                await Task.Delay(500, token);
            }
        }


        /// <summary>
        /// Add like to Ranked Comment (High and low rank comments)
        /// </summary>
        /// <param name="rankedList"></param>
        /// <param name="rank"></param>
        /// <param name="orderComment"></param>
        internal async void AddLikeForRankedComment((List<CommentInfo>, List<CommentInfo>) rankedList, RankComment rank, OrderIdComments orderComment)
        {
            List<CommentInfo> highList = rankedList.Item1;
            List<CommentInfo> lowList = rankedList.Item2;
            switch (rank)
            {
                case RankComment.High:
                    for (int i = 0; i < highList.Count; i++)
                    {
                        await SubmitAddLikeToComment(orderComment.VideoId,highList[i].AuthorName, orderComment.NumberLikeForHighestComment);
                    }
                    break;

                case RankComment.Low:
                    for (int i = 0; i < lowList.Count; i++)
                    {
                        await SubmitAddLikeToComment(orderComment.VideoId,lowList[i].AuthorName, orderComment.NumberLikeForLowestComment);
                    }
                    break;

                default:
                    break;
            }
        }


        /// <summary>
        /// Submit Add Like to Comment  
        /// </summary>
        /// <param name="videoId"></param>
        /// <param name="authorName"></param>
        /// <param name="numberLike"></param>
        /// <returns></returns>
        internal async Task SubmitAddLikeToComment(string videoId, string authorName, int numberLike)
        {
            try
            {
                string videoUrl = $"https://www.youtube.com/watch?v={videoId}";
                if (SelectedCommentsLikesService == null || string.IsNullOrEmpty(videoUrl) || string.IsNullOrEmpty(authorName))
                {
                    return;
                }

                ApiCommentsLikeRequest api = new(key: ApiKey, 
                    action: "add", 
                    service: SelectedCommentsLikesService?.Service ?? string.Empty, 
                    link: videoUrl, 
                    quantity: numberLike, 
                    username: authorName.TrimStart('@'));

                if (_sMMFollowsApiClient == null)
                {
                    return;
                }

                string? response = await _sMMFollowsApiClient.PostActionAsync(api, ActionUser.Addlike);

                if (response != null)
                {
                    Orders? order = JsonConvert.DeserializeObject<Orders>(response);
                    if (order == null)
                    {
                        return;
                    }

                    if (order.Error != null)
                    {
                        // _ = MessageBox.Show(order.Error, "Order Information", MessageBoxButton.OK, MessageBoxImage.Warning);
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Events.RaiseShowAlert(new AlertModel { Message = "Comments Likes OID Failed: "+ order.Error, TypeAlert = TypeAlertBox.error });
                        });

                        AppendOrderIdToFile(LogsFileType.Error, "Comments Likes OID Failed: " + order.Error);

                        return;
                    }
                    // Check status 
                    OrderStatus sts = await CheckOrderIDStatusAsync(order.Order ?? string.Empty);
                    OrderIdCommentsLikes orderCommentsLikes = new()
                    {
                        OrderId = order.Order ?? string.Empty,
                        Status = sts.Status,
                        VideoId = videoId,
                        Username = authorName.TrimStart('@'),
                        LikeNumber = numberLike.ToString()
                    };
                    await _sqlHelper.AddOrderIDCommentsLikes(orderCommentsLikes); // Save order to database

                    //Logs
                    AppendOrderIdToFile(LogsFileType.OrderID, "Comments Likes " + order.Order ?? string.Empty);
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Events.RaiseShowAlert(new AlertModel { Message = $"Comments Likes OID: {order.Order} is up ! ", TypeAlert = TypeAlertBox.info });
                    });

                }
            }
            catch (Exception)
            {
            }
        }
    }
}
