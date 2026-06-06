using System.Windows.Media;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace demo.Features.Auth.ViewModels
{
    public class CaptchaCellViewModel : ObservableObject
    {
        private Brush _borderBrush = Brushes.Gray;
        private BitmapImage _image;

        public int Index { get; set; }

        public Brush BorderBrush
        {
            get => _borderBrush;
            set => SetProperty(ref _borderBrush, value);
        }

        public BitmapImage Image
        {
            get => _image;
            set => SetProperty(ref _image, value);
        }
    }
}
