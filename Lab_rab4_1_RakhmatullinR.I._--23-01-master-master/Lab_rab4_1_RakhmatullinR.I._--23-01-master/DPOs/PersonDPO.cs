using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.ViewModel;

namespace Lab_rab4_1_RakhmatullinR.I.___23_01_master.Model
{
    public class PersonDPO : INotifyPropertyChanged
    {

        private string role;
        private string firstName;
        private string lastName;
        private string birthday;

        public int Id { get; set; }
        public string Role
        {
            get => role;
            set { role = value; OnPropertyChanged(); }
        }
        public string FirstName
        {
            get => firstName;
            set { firstName = value; OnPropertyChanged(); }
        }
        public string LastName
        {
            get => lastName;
            set { lastName = value; OnPropertyChanged(); }
        }
        public string Birthday
        {
            get => birthday;
            set { birthday = value; OnPropertyChanged(); }
        }

        public PersonDPO() { }

        public PersonDPO ShallowCopy()
        {
            return (PersonDPO)MemberwiseClone();
        }

        public PersonDPO CopyFromPerson(Person person)
        {
            var perDpo = new PersonDPO();
            var vmRole = RoleViewModel.Instance;
            string roleName = "Не задано";
            foreach (var r in vmRole.ListRole)
            {
                if (r.Id == person.RoleId)
                {
                    roleName = r.NameRole;
                    break;
                }
            }
            perDpo.Id = person.Id;
            perDpo.Role = roleName;
            perDpo.FirstName = person.FirstName;
            perDpo.LastName = person.LastName;
            perDpo.Birthday = person.Birthday;   
            return perDpo;
        }

        public static string GetStringBirthday(string date)
        {
            if (DateTime.TryParse(date, out DateTime dt))
                return dt.ToString("dd.MM.yyyy");
            return date;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private DateTime? _birthdayDate;
        public DateTime? BirthdayDate
        {
            get => _birthdayDate;
            set
            {
                _birthdayDate = value;
                Birthday = value?.ToString("dd.MM.yyyy") ?? "";
                OnPropertyChanged();
                OnPropertyChanged(nameof(Birthday));
            }
        }

    }
}