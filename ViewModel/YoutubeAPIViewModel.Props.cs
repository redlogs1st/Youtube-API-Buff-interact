using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Xml;
using System.Xml.Serialization;
using YoutubeAPI_CommentLike.Domain;
using YoutubeAPI_CommentLike.Extensions;
using YoutubeAPI_CommentLike.Models;
using File = System.IO.File;

namespace YoutubeAPI_CommentLike.ViewModel
{
    public partial class YoutubeAPIViewModel
    {
        private string _apiKey = "Please enter your an api key !";
        public string ApiKey
        {
            get => _apiKey;
            set { _apiKey = value; OnPropertyChanged(); }
        }

        private string _urlAPI = "https://smmfollows.com/api/v2";
        public string ApiUrl
        {
            get => _urlAPI;
            set { _urlAPI = value; OnPropertyChanged(); }
        }

        private string _YoutubeApi = "";
        public string YoutubeApi
        {
            get => _YoutubeApi;
            set
            {
                if (_YoutubeApi != value)
                {
                    _YoutubeApi = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _NumberHighestComment;
        public int NumberHighestComment
        {
            get { return _NumberHighestComment; }
            set { _NumberHighestComment = value; OnPropertyChanged(); }
        }

        private int _NumberLowestComment;
        public int NumberLowestComment
        {
            get { return _NumberLowestComment; }
            set { _NumberLowestComment = value; OnPropertyChanged(); }
        }

        private int _NumberOfLikeForHighestComment;
        public int NumberOfLikeForHighestComment
        {
            get { return _NumberOfLikeForHighestComment; }
            set { _NumberOfLikeForHighestComment = value; OnPropertyChanged(); }
        }

        private int _NumberOfLikeForLowestComment;
        public int NumberOfLikeForLowestComment
        {
            get { return _NumberOfLikeForLowestComment; }
            set { _NumberOfLikeForLowestComment = value; OnPropertyChanged(); }
        }

        private string _ChannelId = "";
        public string ChannelId
        {
            get => _ChannelId;
            set
            {
                if (_ChannelId != value)
                {
                    _ChannelId = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _intervalCheck = 1;
        public int IntervalCheck
        {
            get => _intervalCheck;
            set
            {
                if (_intervalCheck != value)
                {
                    _intervalCheck = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isAuto;
        public bool IsAuto
        {
            get => _isAuto;
            set
            {
                if (_isAuto != value)
                {
                    _isAuto = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _ServiceCompleteLoading;
        public bool ServiceCompleteLoading
        {
            get => _ServiceCompleteLoading;
            set
            {
                if (_ServiceCompleteLoading != value)
                {
                    _ServiceCompleteLoading = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _IsConnected;
        public bool IsAPIConnected
        {
            get => _IsConnected;
            set
            {
                _IsConnected = value;
                OnPropertyChanged();
                if (value)
                {
                    ConnectionState = "Connected";
                    ColorConnection = new SolidColorBrush(Colors.Green);
                }
                else
                {
                    ConnectionState = "Disconnected";
                    ColorConnection = new SolidColorBrush(Colors.Red);
                }
            }
        }

        private string _responseJson = string.Empty;
        public string ResponseJson
        {
            get => _responseJson;
            set { _responseJson = value; OnPropertyChanged(); }
        }

        private ObservableCollection<Services>? _YoutubeCommentList;
        [XmlIgnore]
        public ObservableCollection<Services>? YoutubeCommentList
        {
            get => _YoutubeCommentList;
            set
            {
                _YoutubeCommentList = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<OrderIdComments> _OrderIDComments;
        public ObservableCollection<OrderIdComments> OrderIDComments
        {
            get { return _OrderIDComments; }
            set
            {
                if (_OrderIDComments != value)
                {
                    _OrderIDComments = value;
                    OnPropertyChanged();
                }
            }
        }

        private ObservableCollection<OrderIdCommentsLikes> _OrderIDCommentsLikes;
        public ObservableCollection<OrderIdCommentsLikes> OrderIDCommentsLikes
        {
            get { return _OrderIDCommentsLikes; }
            set { _OrderIDCommentsLikes = value; OnPropertyChanged(); }
        }


        private ObservableCollection<Services> _YoutubeLikesList;
        public ObservableCollection<Services> YoutubeLikesList
        {
            get { return _YoutubeLikesList; }
            set
            {
                if (_YoutubeLikesList != value)
                {
                    _YoutubeLikesList = value;
                    OnPropertyChanged();
                }
            }
        }

        private Services? _SelectedCommentService;
        public Services? SelectedCommentService
        {
            get => _SelectedCommentService;
            set { _SelectedCommentService = value; OnPropertyChanged(); }
        }

        private Services? _SelectedLikeService;
        public Services? SelectedCommentsLikesService
        {
            get => _SelectedLikeService;
            set { _SelectedLikeService = value; OnPropertyChanged(); }
        }

        private string? _youtubeLink;
        public string? VideoLink
        {
            get => _youtubeLink;
            set { _youtubeLink = value; OnPropertyChanged(); }
        }


        private string _CommentUser;
        public string CommentUser
        {
            get { return _CommentUser; }
            set
            {
                if (_CommentUser != value)
                {
                    _CommentUser = value;
                    OnPropertyChanged();
                }
            }
        }


        private int _NumberOfLike;

        public int NumberOfLike
        {
            get { return _NumberOfLike; }
            set
            {
                if (_NumberOfLike != value)
                {
                    _NumberOfLike = value;
                    OnPropertyChanged();
                }
            }
        }


        private int _NumberOfCommentLike;

        public int NumberOfCommentLike
        {
            get { return _NumberOfCommentLike; }
            set
            {
                if (_NumberOfCommentLike != value)
                {
                    _NumberOfCommentLike = value;
                    OnPropertyChanged();
                }
            }
        }


        private int _numberOfComment;
        public int NumberOfComment
        {
            get => _numberOfComment;
            set { _numberOfComment = value; OnPropertyChanged(); }
        }

        private string? _commentList;
        public string? CommentList
        {
            get => _commentList;
            set { _commentList = value; OnPropertyChanged(); }
        }

        private bool _rememberSettings;
        public bool RememberSettings
        {
            get => _rememberSettings;
            set { _rememberSettings = value; OnPropertyChanged(); }
        }

        private Visibility _VisConnectLoading = Visibility.Collapsed;
        public Visibility VisConnectLoading
        {
            get => _VisConnectLoading;
            set
            {
                if (_VisConnectLoading != value)
                {
                    _VisConnectLoading = value;
                    OnPropertyChanged();
                }
            }
        }

        private Visibility _VisLoading = Visibility.Collapsed;
        public Visibility VisLoading
        {
            get => _VisLoading;
            set
            {
                if (_VisLoading != value)
                {
                    _VisLoading = value;
                    OnPropertyChanged();
                }
            }
        }

        private double? _balance;
        public double? Balance
        {
            get => _balance;
            set { _balance = value; OnPropertyChanged(); }
        }

        private string _ConnectionState = "Disconnected";
        public string ConnectionState
        {
            get => _ConnectionState;
            set { _ConnectionState = value; OnPropertyChanged(); }
        }

        private SolidColorBrush? _colorConnection;
        [XmlIgnore]
        public SolidColorBrush? ColorConnection
        {
            get => _colorConnection;
            set
            {
                _colorConnection = value;
                OnPropertyChanged(nameof(ColorConnection));

            }
        }

        private string _OrderPath = PathManager.GetDataFolder();
        public string OrderPath
        {
            get => _OrderPath;
            set
            {
                if (value != _OrderPath)
                {
                    _OrderPath = value;
                    OnPropertyChanged();
                }
            }
        }


        private ObservableCollection<CommentInfo> _BotCommentList;
        public ObservableCollection<CommentInfo> BotCommentList
        {
            get { return _BotCommentList; }
            set
            {
                if (_BotCommentList != value)
                {
                    _BotCommentList = value;
                    OnPropertyChanged();
                }
            }
        }


        private ObservableCollection<CommentInfo> _BotCommentListLow;
        public ObservableCollection<CommentInfo> BotCommentListLow
        {
            get { return _BotCommentListLow; }
            set
            {
                if (_BotCommentListLow != value)
                {
                    _BotCommentListLow = value;
                    OnPropertyChanged();
                }
            }
        }

        public void SaveSettings()
        {
            string path = Path.Combine(OrderPath, "settings.txt");
            if (RememberSettings)
            {
                string rememberCheck = "true";
                string intervalCheck = _intervalCheck.ToString();
                List<string> settings = new()
                {
                    ApiKey,
                    ApiUrl,
                    _YoutubeApi,
                    _ChannelId,
                    intervalCheck,
                    rememberCheck
                };
                File.WriteAllLines(path, settings);

            }
            else
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        public void LoadRememberValues()
        {
            try
            {

                string path = Path.Combine(OrderPath, "settings.txt");
                if (File.Exists(path))
                {
                    string[] settings = File.ReadAllLines(path);
                    if (settings.Length >= 2)
                    {
                        ApiKey = settings[0];
                        ApiUrl = settings[1];
                        YoutubeApi = settings[2];
                        ChannelId = settings[3];
                        IntervalCheck = int.Parse(settings[4]);
                        RememberSettings = settings[5].Equals("true");
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        public void SaveSettingsToXml()
        {
            try
            {
                string filePath = Path.Combine(OrderPath, "settings.xml");
                if (!File.Exists(filePath)) File.Create(filePath);
                using FileStream fs = new(filePath, FileMode.OpenOrCreate);
                XmlSerializer serializer = new(typeof(YoutubeAPIViewModel));
                XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces();
                namespaces.Add(string.Empty, string.Empty); // Remove xsi and xsd namespaces
                XmlWriterSettings settings = new XmlWriterSettings
                {
                    Indent = true,
                    OmitXmlDeclaration = true // Omit the XML declaration
                };
                using XmlWriter writer = XmlWriter.Create(fs, settings);
                serializer.Serialize(writer, this, namespaces);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        public static YoutubeAPIViewModel? LoadSettingsFromXml(string path)
        {
            try
            {
                string filePath = Path.Combine(path, "settings.xml");

                if (File.Exists(filePath))
                {
                    // Ensure the file is not being used by another process
                    using FileStream fs = new(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    XmlSerializer serializer = new(typeof(YoutubeAPIViewModel));
                    return (YoutubeAPIViewModel?)serializer.Deserialize(fs);
                }
            }
            catch (IOException ioEx)
            {
                Console.WriteLine($"File access error: {ioEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading settings: {ex.Message}");
            }

            return null; // Return null if the file does not exist or an error occurs
        }
    }
}
