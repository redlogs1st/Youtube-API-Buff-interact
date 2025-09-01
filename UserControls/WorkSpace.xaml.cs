using AngleSharp.Dom.Events;
using EasyDotNetNotification;
using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using YoutubeAPI_CommentLike.Shared;
using YoutubeAPI_CommentLike.ViewModel;
using MessageBox = System.Windows.MessageBox;
using TextBox = System.Windows.Controls.TextBox;


namespace YoutubeAPI_CommentLike.UserControls
{
    /// <summary>
    /// Interaction logic for WorkSpace.xaml
    /// </summary>
    public partial class WorkSpace : UserControl
    {
        public WorkSpace()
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

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (sender == null) return;
            var textBox = sender as TextBox;
            if(textBox == null) return; 

          
            if (e.Key == Key.Return)
            {
                int caretIndex = textBox.CaretIndex;
                textBox.Text = textBox.Text.Insert(caretIndex, @"\n");
                textBox.CaretIndex = caretIndex + 2;
                textBox.Text = textBox.Text.Insert(caretIndex + 2, Environment.NewLine);
                textBox.CaretIndex = caretIndex + 3;
                e.Handled = true;
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            var vm = CurrentViewModel<YoutubeAPIViewModel>();
         //   vm.TestCheckStatusOrderAsync();
            vm?.SubmitAddComment(vm.VideoLink);
        }

        private void Fetch_Click(object sender, RoutedEventArgs e)
        {
            CurrentViewModel<YoutubeAPIViewModel>()?.GeneralGetInfo();
        }

        private void AutoProcess_Click(object sender, RoutedEventArgs e)
        {
            var button = (ToggleButton)sender;
            CurrentViewModel<YoutubeAPIViewModel>()?.AutoProcessAsync(button.Name);
        }


    }
}
