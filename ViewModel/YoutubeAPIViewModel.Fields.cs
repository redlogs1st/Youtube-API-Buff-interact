using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using YoutubeAPI_CommentLike.API;
using YoutubeAPI_CommentLike.Extensions;
using YoutubeAPI_CommentLike.Models;

namespace YoutubeAPI_CommentLike.ViewModel
{
    public partial class YoutubeAPIViewModel
    {
        private SqliteHelper _sqlHelper;
        List<Domain.OrderIdComments> _listOrderCommentFromDatabase;
        List<Domain.OrderIdComments> _listOrderCommentFromDatabaseCompleted = [];
        ConcurrentQueue<Domain.OrderIdComments> _queueOrderCommentFromDatabase = [];
        (List<CommentInfo>, List<CommentInfo>) rankList = new([], []);


        private SMMFollowsApiClient? _sMMFollowsApiClient;
        private YoutubeConnection? _youtubeConnection;
        private YoutubeApiHelper _youtubeAPI;


        private DispatcherTimer? _timerFetchCommentsOrderIdStatus;
        private DispatcherTimer? _rankListTimer;
        private DispatcherTimer? _timerCheckBotApiAndYoutubeConnection;
        private DispatcherTimer? _timerCheckCompeletedToAddLike;

        private ConcurrentQueue<string> _queueVideoURL = new();
        private ConcurrentQueue<Orders> _queueOrders = new();

        private Task? _autoLikeTask;
        private CancellationTokenSource? _autoLikeCancellationTokenSource;
        CancellationTokenSource _ctsSequentialCommentsProcessing = new();

    }
}
