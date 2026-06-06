using System.Windows;
using demo.Features.Users.ViewModels;

namespace demo.Features.Users.Views
{
    public partial class UserWindow : Window
    {
        public UserWindow(UserViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
