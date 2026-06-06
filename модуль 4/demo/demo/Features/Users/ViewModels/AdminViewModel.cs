using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentResults;
using demo.Features.Users.Models;
using demo.Features.Users.Services;

namespace demo.Features.Users.ViewModels
{
    public class AdminViewModel : ObservableObject
    {
        private readonly IUserManagementService _userManagementService;

        private User _selectedUser;
        private string _editLogin;
        private string _editPassword;
        private string _selectedRole = UserRoles.User;
        private string _statusText;
        private Brush _statusBrush = Brushes.Gray;

        public AdminViewModel(IUserManagementService userManagementService)
        {
            _userManagementService = userManagementService;
            Users = new ObservableCollection<User>();
            Roles = UserRoles.All;

            AddUserCommand = new RelayCommand(AddUser);
            SaveUserCommand = new RelayCommand(SaveUser);
            UnblockUserCommand = new RelayCommand(UnblockUser);

            LoadUsers();
        }

        public ObservableCollection<User> Users { get; }

        public string[] Roles { get; }

        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (SetProperty(ref _selectedUser, value) && value != null)
                {
                    EditLogin = value.Login;
                    EditPassword = value.Password;
                    SelectedRole = value.Role;
                }
            }
        }

        public string EditLogin
        {
            get => _editLogin;
            set => SetProperty(ref _editLogin, value);
        }

        public string EditPassword
        {
            get => _editPassword;
            set => SetProperty(ref _editPassword, value);
        }

        public string SelectedRole
        {
            get => _selectedRole;
            set => SetProperty(ref _selectedRole, value);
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

        public ICommand AddUserCommand { get; }

        public ICommand SaveUserCommand { get; }

        public ICommand UnblockUserCommand { get; }

        private void AddUser()
        {
            if (!ValidateForm())
            {
                return;
            }

            var result = _userManagementService.AddUser(EditLogin.Trim(), EditPassword.Trim(), SelectedRole);
            ShowResult(result);

            if (!result.IsSuccess)
            {
                return;
            }

            ClearForm();
            LoadUsers();
        }

        private void SaveUser()
        {
            if (SelectedUser == null)
            {
                ShowResult(Result.Fail("Выберите пользователя из таблицы."));
                return;
            }

            if (!ValidateForm())
            {
                return;
            }

            var result = _userManagementService.UpdateUser(
                SelectedUser.Id,
                EditLogin.Trim(),
                EditPassword.Trim(),
                SelectedRole);

            ShowResult(result);

            if (result.IsSuccess)
            {
                LoadUsers(SelectedUser.Id);
            }
        }

        private void UnblockUser()
        {
            var selectedUserId = SelectedUser?.Id;
            var result = _userManagementService.UnblockUser(SelectedUser);
            ShowResult(result);

            if (result.IsSuccess && selectedUserId.HasValue)
            {
                LoadUsers(selectedUserId.Value);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(EditLogin) || string.IsNullOrWhiteSpace(EditPassword))
            {
                ShowResult(Result.Fail("Заполните логин и пароль."));
                return false;
            }

            return true;
        }

        private void LoadUsers(int? selectedUserId = null)
        {
            var users = _userManagementService.GetUsers();

            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }

            if (selectedUserId.HasValue)
            {
                SelectedUser = Users.FirstOrDefault(user => user.Id == selectedUserId.Value);
            }
        }

        private void ClearForm()
        {
            EditLogin = string.Empty;
            EditPassword = string.Empty;
            SelectedRole = UserRoles.User;
            SelectedUser = null;
        }

        private void ShowResult(Result result)
        {
            StatusText = result.IsFailed
                ? result.Errors[0].Message
                : result.Successes.LastOrDefault()?.Message;

            if (result.IsFailed)
            {
                StatusBrush = Brushes.Red;
                return;
            }

            StatusBrush = result.Successes.OfType<InfoSuccess>().Any()
                ? Brushes.Gray
                : Brushes.Green;
        }
    }
}
