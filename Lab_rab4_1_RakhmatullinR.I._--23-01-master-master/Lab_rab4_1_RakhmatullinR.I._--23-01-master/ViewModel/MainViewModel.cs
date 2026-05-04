using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.Helper;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.Model;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.View;

namespace Lab_rab4_1_RakhmatullinR.I.___23_01_master.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private object _currentEntity;
        private bool _dialogResult;
        private bool _isTextBoxVisible = true;

        public object CurrentEntity
        {
            get => _currentEntity;
            set
            {
                _currentEntity = value;
                OnPropertyChanged();
            }
        }

        public bool DialogResult
        {
            get => _dialogResult;
            set
            {
                _dialogResult = value;
                OnPropertyChanged();
            }
        }

        public bool IsTextBoxVisible
        {
            get => _isTextBoxVisible;
            set
            {
                _isTextBoxVisible = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsDatePickerVisible));
            }
        }

        public bool IsDatePickerVisible => !_isTextBoxVisible;

        // Команды для сохранения/отмены
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        // Команды для открытия окон
        public ICommand OpenEmployeeWindowCommand { get; }
        public ICommand OpenRoleWindowCommand { get; }


        public ICommand ToggleDateVisibilityCommand { get; }

        public MainViewModel()
        {

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);

            OpenEmployeeWindowCommand = new RelayCommand(OpenEmployeeWindow);
            OpenRoleWindowCommand = new RelayCommand(OpenRoleWindow);


            ToggleDateVisibilityCommand = new RelayCommand(ToggleDateVisibility);
        }

        public MainViewModel(object entity) : this()
        {
            CurrentEntity = entity;
        }

        private void Save(object parameter)
        {
            if (CurrentEntity is Role role && string.IsNullOrWhiteSpace(role.NameRole))
            {
                MessageBox.Show("Введите название должности!", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CurrentEntity is PersonDPO person)
            {
                if (string.IsNullOrWhiteSpace(person.FirstName) ||
                    string.IsNullOrWhiteSpace(person.LastName))
                {
                    MessageBox.Show("Заполните все поля!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            DialogResult = true;
            CloseWindow(parameter);
        }

        private void Cancel(object parameter)
        {
            DialogResult = false;
            CloseWindow(parameter);
        }

        private void CloseWindow(object parameter)
        {
            if (parameter is Window window)
            {
                window.DialogResult = DialogResult;
                window.Close();
            }
        }

        private void OpenEmployeeWindow(object parameter)
        {
            var employeeWindow = new WindowEmployee();
            employeeWindow.Show();
        }

        private void OpenRoleWindow(object parameter)
        {
            var roleWindow = new WindowRole();
            roleWindow.Show();
        }

        private void ToggleDateVisibility(object parameter)
        {
            IsTextBoxVisible = !IsTextBoxVisible;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}