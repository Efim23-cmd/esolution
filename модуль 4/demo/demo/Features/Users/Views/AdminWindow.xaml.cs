using System.Windows;
using demo.Features.Users.ViewModels;

namespace demo.Features.Users.Views
{
    public partial class AdminWindow : Window
    {
        public AdminWindow(AdminViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
