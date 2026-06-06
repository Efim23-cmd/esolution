using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using demo.Features.Auth.Services;
using demo.Features.Auth.Models;
using demo.Features.Users.Services;
using demo.Infrastructure.Navigation;

namespace demo.Features.Auth.ViewModels
{
    public class LoginViewModel : ObservableObject
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IPuzzleCaptchaService _captchaService;
        private readonly IUserSession _userSession;
        private readonly IWindowNavigator _windowNavigator;
        private readonly BitmapImage[] _images;

        private string _login;
        private string _password;
        private string _statusText;
        private Brush _statusBrush = Brushes.Gray;
        private string _captchaStatusText;
        private Brush _captchaStatusBrush = Brushes.Gray;
        private int[] _positions;
        private int? _selectedCellIndex;
        private bool _captchaSolved;

        public LoginViewModel(
            IAuthenticationService authenticationService,
            IPuzzleCaptchaService captchaService,
            IUserSession userSession,
            IWindowNavigator windowNavigator)
        {
            _authenticationService = authenticationService;
            _captchaService = captchaService;
            _userSession = userSession;
            _windowNavigator = windowNavigator;

            _images = LoadImages();
            CaptchaCells = new ObservableCollection<CaptchaCellViewModel>();
            for (var index = 0; index < _images.Length; index++)
            {
                CaptchaCells.Add(new CaptchaCellViewModel { Index = index });
            }

            SelectCaptchaCellCommand = new RelayCommand<int>(SelectCaptchaCell);
            LoginCommand = new RelayCommand(ExecuteLogin);

            ShufflePuzzle();
        }

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public Brush StatusBrush
        {
            get => _statusBrush;
            set => SetProperty(ref _statusBrush, value);
        }

        public string CaptchaStatusText
        {
            get => _captchaStatusText;
            set => SetProperty(ref _captchaStatusText, value);
        }

        public Brush CaptchaStatusBrush
        {
            get => _captchaStatusBrush;
            set => SetProperty(ref _captchaStatusBrush, value);
        }

        public ObservableCollection<CaptchaCellViewModel> CaptchaCells { get; }

        public ICommand SelectCaptchaCellCommand { get; }

        public ICommand LoginCommand { get; }

        private void ExecuteLogin()
        {
            var login = (Login ?? string.Empty).Trim();
            var password = Password ?? string.Empty;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ShowStatus("Поля \"Логин\" и \"Пароль\" обязательны для заполнения.", Brushes.Red);
                return;
            }

            var result = _authenticationService.Authenticate(login, password, _captchaSolved);

            if (result.IsFailed)
            {
                ShowStatus(result.Errors[0].Message, Brushes.Red);

                var error = result.Errors.OfType<AuthenticationError>().FirstOrDefault();
                if (error != null && error.ShouldResetCaptcha)
                {
                    ShufflePuzzle();
                }

                return;
            }

            _userSession.SetCurrentUser(result.Value);
            _windowNavigator.ShowMainWindow();
        }

        private void SelectCaptchaCell(int cellIndex)
        {
            if (_captchaSolved)
            {
                return;
            }

            if (!_selectedCellIndex.HasValue)
            {
                _selectedCellIndex = cellIndex;
                UpdateCellBorders();
                return;
            }

            if (_selectedCellIndex.Value == cellIndex)
            {
                _selectedCellIndex = null;
                UpdateCellBorders();
                return;
            }

            var buffer = _positions[_selectedCellIndex.Value];
            _positions[_selectedCellIndex.Value] = _positions[cellIndex];
            _positions[cellIndex] = buffer;
            _selectedCellIndex = null;

            UpdateCaptchaImages();
            CheckCaptcha();
        }

        private void ShufflePuzzle()
        {
            _positions = _captchaService.CreateShuffledPositions();
            _selectedCellIndex = null;
            _captchaSolved = false;
            CaptchaStatusText = "Нажмите на два фрагмента, чтобы поменять их местами";
            CaptchaStatusBrush = Brushes.Gray;
            UpdateCaptchaImages();
            UpdateCellBorders();
        }

        private void CheckCaptcha()
        {
            if (_captchaService.IsSolved(_positions))
            {
                _captchaSolved = true;
                CaptchaStatusText = "Капча пройдена!";
                CaptchaStatusBrush = Brushes.Green;
            }

            UpdateCellBorders();
        }

        private void UpdateCaptchaImages()
        {
            for (var index = 0; index < CaptchaCells.Count; index++)
            {
                CaptchaCells[index].Image = _images[_positions[index]];
            }
        }

        private void UpdateCellBorders()
        {
            for (var index = 0; index < CaptchaCells.Count; index++)
            {
                if (_captchaSolved)
                {
                    CaptchaCells[index].BorderBrush = Brushes.Green;
                    continue;
                }

                CaptchaCells[index].BorderBrush = _selectedCellIndex == index
                    ? Brushes.DodgerBlue
                    : Brushes.Gray;
            }
        }

        private void ShowStatus(string text, Brush color)
        {
            StatusText = text;
            StatusBrush = color;
        }

        private static BitmapImage[] LoadImages()
        {
            var images = new BitmapImage[4];

            for (var index = 0; index < images.Length; index++)
            {
                images[index] = new BitmapImage(
                    new Uri($"pack://application:,,,/Images/{index + 1}.png"));
            }

            return images;
        }
    }
}
