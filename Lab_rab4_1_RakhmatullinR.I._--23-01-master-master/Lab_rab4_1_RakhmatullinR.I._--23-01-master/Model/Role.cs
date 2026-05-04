using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lab_rab4_1_RakhmatullinR.I.___23_01_master.Model
{
    public class Role : INotifyPropertyChanged
    {
        private string nameRole;

        public int Id { get; set; }

        public string NameRole
        {
            get => nameRole;
            set
            {
                nameRole = value;
                OnPropertyChanged();
            }
        }

        public Role() { }

        public Role(int id, string nameRole)
        {
            Id = id;
            NameRole = nameRole;
        }

        public Role ShallowCopy()
        {
            return (Role)MemberwiseClone();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}