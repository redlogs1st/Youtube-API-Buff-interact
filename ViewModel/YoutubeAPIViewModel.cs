using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using System.Xml.Serialization;
using YoutubeAPI_CommentLike.Extensions;
using YoutubeAPI_CommentLike.Models;
using Application = System.Windows.Application;
using MessageBox = System.Windows.MessageBox;

namespace YoutubeAPI_CommentLike.ViewModel
{
    /// <summary>
    /// Defines the <see cref="YoutubeAPIViewModel" />
    /// </summary>

    [XmlInclude(typeof(MatrixTransform))]
    public partial class YoutubeAPIViewModel : ViewModelBase
    {
        public YoutubeAPIViewModel()
        {
          
        }
        public YoutubeAPIViewModel(bool isViewModel)
        {
            Inits();
        }

        private void Inits()
        {
            LoadRememberValues();
            _youtubeAPI = new();
            LoadOrderIds();
            TimerInit();
           // InitParameters();
            SequentialCommentsProcessingAsync();
        }

        private async void LoadOrderIdsFromDatabaseAsync()
        {
            var orderIdComments = await _sqlHelper.GetOrderIdCommentsAsync();
            OrderIDComments = new System.Collections.ObjectModel.ObservableCollection<Domain.OrderIdComments>(orderIdComments);

            var orderIdCommentsLikes = await _sqlHelper.GetOrderIdCommentsLikesAsync();
            OrderIDCommentsLikes = new System.Collections.ObjectModel.ObservableCollection<Domain.OrderIdCommentsLikes>(orderIdCommentsLikes);
        }

        private void InitParameters()
        {
            VideoLink = ""; //https://youtu.be/UYzkKugMpIg
            ApiKey = "1725d4857375b21d61a952f3ad01d3de";
            ChannelId = ""; //https://www.youtube.com/@minhchau.archive
            CommentList = @"Thank you!\n
Thanks for share!\n
I'm impressed!\n
Nice tips \n
Thank bro\n
Nice video\n
look good\n
I found it\n
I'm done\n
Yes \n"; 
        }

        private void TimerInit()
        {
            // Timer to check bot api and youtube connection
            _timerCheckBotApiAndYoutubeConnection = new DispatcherTimer { Interval = TimeSpan.FromMinutes(10) };
            _timerCheckBotApiAndYoutubeConnection.Tick += AutoCheckConnection;
            _timerCheckBotApiAndYoutubeConnection.Start();

            // Timer to fetch comments order id status
            _timerFetchCommentsOrderIdStatus = new() { Interval = TimeSpan.FromSeconds(20) };
            _timerFetchCommentsOrderIdStatus.Tick += FetchCommentsOrderIdStatus_Tick;

            //Timer to fetch rank list
            _rankListTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
            _rankListTimer.Tick += RankListTimer_Tick;


        }

        private void AppendOrderIdToFile(UserDatatype.LogsFileType logsFileType, string content)
        {
            try
            {
                string filePath = Path.Combine(OrderPath, "OrderIds.txt");
                string newEntry = "";
                switch (logsFileType)
                {
                    case UserDatatype.LogsFileType.OrderID:
                        newEntry = $"{DateTime.Now},Order ID:  {content}\n---\n";
                        break;
                    case UserDatatype.LogsFileType.NotifyNewVideos:
                        newEntry = $"{DateTime.Now},New Video: {content}\n---\n";
                        break;
                    case UserDatatype.LogsFileType.Error:
                        newEntry = $"{DateTime.Now}, Error: {content}\n---\n";
                        break;
                    default:
                        break;
                }

                // Read existing content
                string existingContent = File.Exists(filePath) ? File.ReadAllText(filePath) : string.Empty;

                // Prepend the new entry
                string updatedContent = newEntry + existingContent;

                // Write the updated content back to the file
                File.WriteAllText(filePath, updatedContent);
                LoadOrderIds();
            }
            catch (Exception ex)
            {
                _ = MessageBox.Show($"Failed to save order ID: {ex.Message}", "File Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        internal void LoadOrderIds()
        {
            try
            {
                string filePath = Path.Combine(OrderPath, "OrderIds.txt");
                if (File.Exists(filePath))
                {
                    string fileContent = File.ReadAllText(filePath);
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        if (Application.Current.MainWindow is MainWindow mainWindow)
                        {
                            ResponseJson = fileContent;
                        }
                    });
                }
                else
                {
                    //  MessageBox.Show("OrderIds.txt file not found.", "File Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                _ = MessageBox.Show($"Failed to load order IDs: {ex.Message}", "File Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        internal void SelectFolderOrderID()
        {
            string? fd = PathManager.SelectFolder(OrderPath);
            if (string.IsNullOrEmpty(fd))
            {
                return;
            }
            OrderPath = fd;
            SaveSettingsToXml();
        }

        internal void ViewFileAppData()
        {
            string? fd = PathManager.GetFileName(OrderPath);

            if (string.IsNullOrEmpty(fd))
            {
                return;
            }
            try
            {
                ProcessStartInfo psi = new()
                {
                    FileName = fd,
                    UseShellExecute = true,
                    Verb = "open"
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open the file: {ex.Message}", "File Open Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        internal void LoadFirstSettings(YoutubeAPIViewModel settings)
        {
            InitSQLite(OrderPath);
            LoadOrderIdsFromDatabaseAsync();
            if (settings == null){ return;}
            OrderPath = settings.OrderPath;
        }
    }
}
