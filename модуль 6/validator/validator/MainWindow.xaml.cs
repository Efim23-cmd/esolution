using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;

namespace validator
{
    public partial class MainWindow : Window
    {
        private readonly IFioService fioService;
        private readonly IFioValidator fioValidator;
        private string currentFio = string.Empty;

        public MainWindow()
            : this(new FioService(new HttpClient()), new FioValidator())
        {
        }

        internal MainWindow(IFioService fioService, IFioValidator fioValidator)
        {
            this.fioService = fioService ?? throw new ArgumentNullException(nameof(fioService));
            this.fioValidator = fioValidator ?? throw new ArgumentNullException(nameof(fioValidator));

            InitializeComponent();
        }

        private async void btnGetData_Click(object sender, RoutedEventArgs e)
        {
            await LoadFioAsync();
        }

        private void btnValidate_Click(object sender, RoutedEventArgs e)
        {
            ValidateCurrentFio();
        }

        private async Task LoadFioAsync()
        {
            try
            {
                var fio = await fioService.GetFullNameAsync();

                currentFio = fio;
                txtFIO.Text = fio;

                ClearValidationResult();
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Не удалось подключиться к эмулятору:\n{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось получить данные:\n{ex.Message}");
            }
        }

        private void ValidateCurrentFio()
        {
            if (!HasCurrentFio())
            {
                MessageBox.Show("Сначала получите данные (кнопка «Получить данные»).");
                return;
            }

            var validationResult = fioValidator.Validate(currentFio);

            ShowValidationResult(validationResult);
            MessageBox.Show("Проверка завершена.");
        }

        private bool HasCurrentFio()
        {
            return !string.IsNullOrWhiteSpace(currentFio);
        }

        private void ClearValidationResult()
        {
            lblResult1.Content = string.Empty;
            lblResult2.Content = string.Empty;
        }

        private void ShowValidationResult(FioValidationResult validationResult)
        {
            lblResult1.Content = validationResult.ResultBySymbols;
            lblResult2.Content = validationResult.ResultByDigits;
        }
    }
}
