using EasyDotNetNotification;
using System.Windows;
using YoutubeAPI_CommentLike.Models;
using YoutubeAPI_CommentLike.Shared;
using YoutubeAPI_CommentLike.ViewModel;

namespace YoutubeAPI_CommentLike
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private YoutubeAPIViewModel _viewModel;
        public static YoutubeAPIViewModel? SettingsValue;
        public MainWindow()
        {
            InitializeComponent();
            _viewModel = SetDataContext(new YoutubeAPIViewModel(isViewModel: true));
            SettingsValue = YoutubeAPIViewModel.LoadSettingsFromXml(_viewModel.OrderPath);
            _viewModel.LoadFirstSettings(SettingsValue);
            Events.ShowAlertEvent += ShowAlert;
        }
        private void ShowAlert(object? sender, EventArgs e)
        {
            var alert = sender as AlertModel;
            var img = NotificationImage.info;
            switch (alert?.TypeAlert)
            {
                case UserDatatype.TypeAlertBox.info:
                    img = NotificationImage.info;
                    break;
                case UserDatatype.TypeAlertBox.warning:
                    img = NotificationImage.warning;
                    break;
                case UserDatatype.TypeAlertBox.error:
                    img = NotificationImage.error;
                    break;
                default:
                    break;
            }
            NotificationArea.CreateNotificationAlert(5, "Message Box", alert?.Message, img, true);
        }
        private T SetDataContext<T>(T viewModel) where T : class
        {
            DataContext = viewModel;
            return viewModel;
        } 
        
        private T? CurrentViewModel<T>() where T : class
        {
            if (DataContext is T viewModel)
            {
                return viewModel;
            }
            else
            {
                return null;
            }
        }

    }

}