using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Newtonsoft.Json;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.Helper;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.Model;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.View;
using JsonFormatting = Newtonsoft.Json.Formatting;

namespace Lab_rab4_1_RakhmatullinR.I.___23_01_master.ViewModel
{
    public class PersonViewModel : INotifyPropertyChanged
    {
        readonly string path = @"..\..\DataModels\PersonData.json";

        public ObservableCollection<Person> ListPerson { get; set; } = new ObservableCollection<Person>();
        public ObservableCollection<PersonDPO> ListPersonDpo { get; set; } = new ObservableCollection<PersonDPO>();

        private PersonDPO _selectedPersonDpo;
        public PersonDPO SelectedPersonDpo
        {
            get => _selectedPersonDpo;
            set { _selectedPersonDpo = value; OnPropertyChanged(); }
        }

        public string Error { get; set; }

        private string _jsonPersons = string.Empty;

        public PersonViewModel()
        {
            LoadData();
        }

        private void LoadData()
        {
            ListPerson = LoadPerson() ?? new ObservableCollection<Person>();
            ListPersonDpo = GetListPersonDpo();
        }

        public ObservableCollection<Person> LoadPerson()
        {
            try
            {
                if (File.Exists(path))
                {
                    _jsonPersons = File.ReadAllText(path);
                    if (!string.IsNullOrEmpty(_jsonPersons))
                    {
                        ListPerson = JsonConvert.DeserializeObject<ObservableCollection<Person>>(_jsonPersons);
                        return ListPerson;
                    }
                }
                else
                {
                    // Создаем пустой файл, если его нет
                    var directory = Path.GetDirectoryName(path);
                    if (!Directory.Exists(directory) && !string.IsNullOrEmpty(directory))
                        Directory.CreateDirectory(directory);

                    File.WriteAllText(path, "[]");
                    ListPerson = new ObservableCollection<Person>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                ListPerson = new ObservableCollection<Person>();
            }

            return ListPerson;
        }

        private void SaveChanges(ObservableCollection<Person> listPersons)
        {
            try
            {
                var json = JsonConvert.SerializeObject(listPersons, JsonFormatting.Indented);

                var directory = Path.GetDirectoryName(path);
                if (!Directory.Exists(directory) && !string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                File.WriteAllText(path, json);
                MessageBox.Show("Успешно сохранено в\n" + path, "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения:\n" + ex.Message + "\n\nПуть:\n" + path,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public ObservableCollection<PersonDPO> GetListPersonDpo()
        {
            ListPersonDpo.Clear();
            foreach (var p in ListPerson)
            {
                ListPersonDpo.Add(new PersonDPO().CopyFromPerson(p));
            }
            return ListPersonDpo;
        }
        public int MaxId()
        {
            int max = 0;
            foreach (var p in ListPerson)
                if (max < p.Id)
                    max = p.Id;
            return max;
        }

        public RelayCommand AddPerson => new RelayCommand(obj =>
        {
            try
            {
                var wn = new WindowNewEmployee { Title = "Новый сотрудник" };
                var per = new PersonDPO
                {
                    Id = MaxId() + 1,
                    Birthday = DateTime.Now.ToString("dd.MM.yyyy")
                };


                var mainViewModel = new MainViewModel(per);
                wn.DataContext = mainViewModel;

                if (wn.ShowDialog() == true && mainViewModel.DialogResult)
                {
                    if (wn.CbRole.SelectedValue is int roleId)
                    {
                        var role = RoleViewModel.Instance.ListRole.FirstOrDefault(r => r.Id == roleId);
                        if (role != null)
                            per.Role = role.NameRole;

                        per.Birthday = PersonDPO.GetStringBirthday(per.Birthday);

                        ListPersonDpo.Add(per);

                        var p = new Person().CopyFromPersonDPO(per);
                        ListPerson.Add(p);

                        SaveChanges(ListPerson);

     
                        SelectedPersonDpo = per;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении сотрудника: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        });

        public RelayCommand EditPerson => new RelayCommand(obj =>
        {
        if (SelectedPersonDpo == null) return;

        try
        {
            var wn = new WindowNewEmployee { Title = "Редактирование данных" };
            var temp = SelectedPersonDpo.ShallowCopy();


            var mainViewModel = new MainViewModel(temp);
            wn.DataContext = mainViewModel;


            var currentRole = RoleViewModel.Instance.ListRole.FirstOrDefault(r => r.NameRole == temp.Role);
            if (currentRole != null)
                wn.CbRole.SelectedValue = currentRole.Id;

            if (wn.ShowDialog() == true && mainViewModel.DialogResult)
            {
                if (wn.CbRole.SelectedValue is int roleId)
                {
                    var role = RoleViewModel.Instance.ListRole.FirstOrDefault(r => r.Id == roleId);

                    SelectedPersonDpo.Role = role?.NameRole;
                    SelectedPersonDpo.FirstName = temp.FirstName;
                    SelectedPersonDpo.LastName = temp.LastName;
                    SelectedPersonDpo.Birthday = temp.Birthday;

                    var p = ListPerson.FirstOrDefault(x => x.Id == SelectedPersonDpo.Id);
                    if (p != null)
                    {
                        p.FirstName = SelectedPersonDpo.FirstName;
                        p.LastName = SelectedPersonDpo.LastName;
                        p.Birthday = SelectedPersonDpo.Birthday;
                        p.RoleId = roleId;
                    }

                    SaveChanges(ListPerson);


                    GetListPersonDpo();

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании сотрудника: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }, obj => SelectedPersonDpo != null);

        public RelayCommand DeletePerson => new RelayCommand(obj =>
        {
            if (SelectedPersonDpo == null) return;

            var res = MessageBox.Show($"Удалить {SelectedPersonDpo.LastName} {SelectedPersonDpo.FirstName}?",
                "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);

            if (res == MessageBoxResult.OK)
            {
                try
                {
                    var p = ListPerson.FirstOrDefault(x => x.Id == SelectedPersonDpo.Id);
                    if (p != null)
                        ListPerson.Remove(p);

                    ListPersonDpo.Remove(SelectedPersonDpo);
                    SaveChanges(ListPerson);

                    // Сбрасываем выделенный элемент
                    SelectedPersonDpo = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении сотрудника: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }, obj => SelectedPersonDpo != null);

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}