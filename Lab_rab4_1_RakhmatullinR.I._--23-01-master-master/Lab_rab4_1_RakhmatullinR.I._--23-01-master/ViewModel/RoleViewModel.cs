using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using Newtonsoft.Json;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.Helper;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.Model;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.View;
using JsonFormatting = Newtonsoft.Json.Formatting;

namespace Lab_rab4_1_RakhmatullinR.I.___23_01_master.ViewModel
{
    public class RoleViewModel : INotifyPropertyChanged
    {
        private static RoleViewModel _instance;
        readonly string path = @"..\..\DataModels\RoleData.json";

        public static RoleViewModel Instance => _instance ?? (_instance = new RoleViewModel());

        public ObservableCollection<Role> ListRole { get; set; } = new ObservableCollection<Role>();

        private Role _selectedRole;
        public Role SelectedRole
        {
            get => _selectedRole;
            set { _selectedRole = value; OnPropertyChanged(); }
        }

        public string Error { get; set; }
        private string _jsonRoles = string.Empty;

        private RoleViewModel()
        {
            ListRole = LoadRole() ?? new ObservableCollection<Role>();
        }

        public ObservableCollection<Role> LoadRole()
        {
            if (File.Exists(path))
            {
                _jsonRoles = File.ReadAllText(path);
                if (!string.IsNullOrEmpty(_jsonRoles))
                {
                    ListRole = JsonConvert.DeserializeObject<ObservableCollection<Role>>(_jsonRoles);
                    return ListRole;
                }
            }
            return null;
        }

        private void SaveChanges(ObservableCollection<Role> listRole)
        {
            var json = JsonConvert.SerializeObject(listRole, JsonFormatting.Indented);
            try
            {
                // Создаем директорию, если её нет
                var directory = Path.GetDirectoryName(path);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                File.WriteAllText(path, json);
            }
            catch (Exception e)
            {
                Error = "Ошибка записи RoleData.json\n" + e.Message;
                MessageBox.Show(Error);
            }
        }

        public RelayCommand AddRole => new RelayCommand(obj =>
        {
            var wnRole = new WindowNewRole { Title = "Новая должность" };
            int maxId = MaxId() + 1;
            var role = new Role { Id = maxId };

            // Создаем MainViewModel и передаем в него роль
            var mainViewModel = new MainViewModel(role);
            wnRole.DataContext = mainViewModel;



            if (wnRole.ShowDialog() == true && mainViewModel.DialogResult)
            {
                ListRole.Add(role);
                SaveChanges(ListRole);
                SelectedRole = role;
            }
        });

        public RelayCommand EditRole => new RelayCommand(obj =>
        {
            if (SelectedRole == null) return;

            var wnRole = new WindowNewRole { Title = "Редактирование должности" };
            var temp = SelectedRole.ShallowCopy();

            // Создаем MainViewModel и передаем в него копию роли
            var mainViewModel = new MainViewModel(temp);
            wnRole.DataContext = mainViewModel;

            if (wnRole.ShowDialog() == true && mainViewModel.DialogResult)
            {
                SelectedRole.NameRole = temp.NameRole;
                SaveChanges(ListRole);
            }
        }, obj => SelectedRole != null && ListRole.Count > 0);

        public RelayCommand DeleteRole => new RelayCommand(obj =>
        {
            if (SelectedRole == null) return;

            var res = MessageBox.Show($"Удалить должность: {SelectedRole.NameRole}?", "Предупреждение",
                MessageBoxButton.OKCancel, MessageBoxImage.Warning);

            if (res == MessageBoxResult.OK)
            {
                ListRole.Remove(SelectedRole);
                SaveChanges(ListRole);
            }
        }, obj => SelectedRole != null && ListRole.Count > 0);

        public int MaxId()
        {
            int max = 0;
            foreach (var r in ListRole)
                if (max < r.Id)
                    max = r.Id;
            return max;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}