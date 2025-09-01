using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using YoutubeAPI_CommentLike.ViewModel;

namespace YoutubeAPI_CommentLike.UserControls
{
    /// <summary>
    /// Interaction logic for SettingsAPI.xaml
    /// </summary>
    public partial class SettingsAPI : UserControl
    {

        public SettingsAPI()
        {
            InitializeComponent();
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

        private void Connect_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            CurrentViewModel<YoutubeAPIViewModel>()?.ConnectionToAPI(button.Name);
        }

        private void SelectFolderClick(object sender, RoutedEventArgs e)
        {
            CurrentViewModel<YoutubeAPIViewModel>()?.SelectFolderOrderID();
        }

        private void ViewFileClick(object sender, RoutedEventArgs e)
        {
            CurrentViewModel<YoutubeAPIViewModel>()?.ViewFileAppData();
        }
    }
}
